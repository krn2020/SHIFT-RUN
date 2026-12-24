using ShiftRun.Core;
using ShiftRun.Input;
using ShiftRun.Obstacles;
using UnityEngine;

namespace ShiftRun.Player
{
    /// <summary>
    /// Runner state machine and movement: automatic forward run, lane switching, jump, slide,
    /// rail grinding and collision/fall death. Applies commands from <see cref="InputManager"/>.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    [DisallowMultipleComponent]
    public sealed class RunnerController : MonoBehaviour
    {
        public enum RunnerState
        {
            Idle = 0,
            Running = 1,
            Jumping = 2,
            Sliding = 3,
            Grinding = 4,
            Dead = 5,
            Balancing = 6
        }

        public static RunnerController Instance { get; private set; }

        [SerializeField] private RunnerConfig config;

        private readonly Collider[] _overlapHits = new Collider[32];
        private CharacterController _controller;
        private RunnerState _state = RunnerState.Idle;
        private int _laneIndex;
        private int _targetLaneIndex;
        private float _verticalVelocity;
        private float _slideRemaining;
        private float _distance;
        private float _runTime;
        private float _speed;
        private float _standingCenterY;
        private float _slideCenterY;
        private float _grindX;
        private float _grindY;
        private float _grindEndZ;
        private bool _subscribedToInput;
        private float _balanceCenterX;
        private float _balanceMaxOffset;
        private float _balanceEndZ;
        private float _balanceDriftSpeed;
        private float _balanceDriftFrequency;
        private float _balanceDriftPhase;
        private float _balanceCorrectionSpeed;
        private float _balanceElapsed;
        private float _balanceInputApplied;

        public RunnerConfig Config => config;
        public RunnerState State => _state;
        public bool IsAlive => _state != RunnerState.Dead;
        public float Distance => _distance;
        public float CurrentSpeed => _speed;
        public int CurrentLane => _laneIndex;
        public int TargetLane => _targetLaneIndex;
        public float TargetLaneX => config != null ? config.GetLaneX(_targetLaneIndex) : transform.position.x;
        public float CurrentX => transform.position.x;
        public float BalanceInputApplied => _balanceInputApplied;

        /// <summary>Lateral balance offset normalised to [-1, 1] while balancing, otherwise 0.</summary>
        public float BalanceOffsetNormalized
        {
            get
            {
                if (_state != RunnerState.Balancing || _balanceMaxOffset <= 0.001f)
                {
                    return 0f;
                }

                return Mathf.Clamp((transform.position.x - _balanceCenterX) / _balanceMaxOffset, -1f, 1f);
            }
        }

        public Bounds BodyBounds
        {
            get
            {
                if (_controller != null && _controller.enabled)
                {
                    return _controller.bounds;
                }

                Vector3 center = transform.position + Vector3.up * (_standingCenterY > 0f ? _standingCenterY : 1f);
                return new Bounds(center, new Vector3(0.7f, 2f, 0.7f));
            }
        }

        private void Awake()
        {
            Instance = this;
            _controller = GetComponent<CharacterController>();
            if (config == null)
            {
                Debug.LogError($"[RunnerController] '{name}' has no RunnerConfig assigned.", this);
                enabled = false;
                return;
            }

            _standingCenterY = config.StandingHeight * 0.5f;
            _slideCenterY = config.SlideHeight * 0.5f;
            _controller.radius = config.BodyRadius;
            _controller.height = config.StandingHeight;
            _controller.center = new Vector3(0f, _standingCenterY, 0f);
            _controller.stepOffset = 0.25f;
            _controller.skinWidth = 0.03f;
            _controller.slopeLimit = 45f;

            _speed = config.ForwardSpeed;
            _laneIndex = _targetLaneIndex = Mathf.Clamp(config.StartingLane, 0, config.LaneCount - 1);
            Vector3 position = transform.position;
            position.x = config.GetLaneX(_laneIndex);
            position.y = 0f;
            transform.position = position;
        }

        private void Start()
        {
            if (config == null)
            {
                return;
            }

            if (InputManager.Instance != null)
            {
                InputManager.Instance.CommandIssued += ApplyCommand;
                _subscribedToInput = true;
            }
        }

        private void OnDestroy()
        {
            if (_state == RunnerState.Balancing && InputManager.Instance != null)
            {
                InputManager.Instance.RequestGyro(false);
            }

            if (_subscribedToInput && InputManager.Instance != null)
            {
                InputManager.Instance.CommandIssued -= ApplyCommand;
            }

            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            if (_state == RunnerState.Dead || config == null)
            {
                return;
            }

            GameFlow flow = GameFlow.Instance;
            if (flow != null && flow.State != GameState.Running)
            {
                return;
            }

            if (_state == RunnerState.Idle)
            {
                _state = RunnerState.Running;
            }

            float dt = Time.deltaTime;
            if (dt <= 0f)
            {
                return;
            }

            _runTime += dt;
            _speed = Mathf.Min(config.MaxForwardSpeed, config.ForwardSpeed + config.SpeedIncreasePerSecond * _runTime);
            float forward = _speed * dt;

            if (_state == RunnerState.Grinding)
            {
                UpdateGrinding(dt, forward);
                if (_state == RunnerState.Dead)
                {
                    return;
                }

                CheckObstacleOverlap();
                return;
            }

            if (_state == RunnerState.Balancing)
            {
                UpdateBalancing(dt, forward);
                if (_state == RunnerState.Dead)
                {
                    return;
                }

                CheckObstacleOverlap();
                return;
            }

            UpdateGroundedMovement(dt, forward);
            if (_state == RunnerState.Dead)
            {
                return;
            }

            if (transform.position.y < config.FallDeathY)
            {
                Kill(DeathCause.Fell);
                return;
            }

            CheckObstacleOverlap();
        }

        /// <summary>Applies a gameplay command. Public so tests can drive the runner without physical input.</summary>
        public void ApplyCommand(RunnerCommand command)
        {
            if (config == null || _state == RunnerState.Dead)
            {
                return;
            }

            GameFlow flow = GameFlow.Instance;
            if (flow != null && flow.State != GameState.Running)
            {
                return;
            }

            if (_state == RunnerState.Idle)
            {
                _state = RunnerState.Running;
            }

            if (_state == RunnerState.Grinding || _state == RunnerState.Balancing)
            {
                return;
            }

            switch (command)
            {
                case RunnerCommand.MoveLaneLeft:
                    if (_state != RunnerState.Grinding)
                    {
                        ChangeLane(-1);
                    }

                    break;
                case RunnerCommand.MoveLaneRight:
                    if (_state != RunnerState.Grinding)
                    {
                        ChangeLane(1);
                    }

                    break;
                case RunnerCommand.Jump:
                    if (_state == RunnerState.Running && _controller.isGrounded)
                    {
                        BeginJump();
                    }

                    break;
                case RunnerCommand.Slide:
                    if (_state == RunnerState.Running && _controller.isGrounded)
                    {
                        BeginSlide();
                    }

                    break;
            }
        }

        /// <summary>Attaches the runner to a rail. Only grounded runners on the rail entry can attach.</summary>
        public bool BeginGrind(float railX, float railY, float railEndZ)
        {
            if (config == null || _state == RunnerState.Dead || _state == RunnerState.Grinding)
            {
                return false;
            }

            if (_state != RunnerState.Running || !_controller.isGrounded)
            {
                return false;
            }

            _state = RunnerState.Grinding;
            _grindX = railX;
            _grindY = railY;
            _grindEndZ = railEndZ;
            _verticalVelocity = 0f;
            _targetLaneIndex = FindClosestLane(railX);
            _laneIndex = _targetLaneIndex;
            return true;
        }

        /// <summary>
        /// Starts the narrow-beam balance section. Gyro (or the touch fallback) shifts the runner
        /// sideways against a sinusoidal drift; leaving the beam kills the runner.
        /// </summary>
        public bool BeginBalance(float centerX, float maxOffset, float endZ, float driftSpeed, float driftFrequency, float driftPhase, float correctionSpeed)
        {
            if (config == null || _state == RunnerState.Dead || _state == RunnerState.Balancing)
            {
                return false;
            }

            if (_state == RunnerState.Sliding)
            {
                EndSlide();
            }

            _state = RunnerState.Balancing;
            _balanceCenterX = centerX;
            _balanceMaxOffset = Mathf.Max(0.2f, maxOffset);
            _balanceEndZ = endZ;
            _balanceDriftSpeed = driftSpeed;
            _balanceDriftFrequency = driftFrequency;
            _balanceDriftPhase = driftPhase;
            _balanceCorrectionSpeed = correctionSpeed;
            _balanceElapsed = 0f;
            _balanceInputApplied = 0f;
            _verticalVelocity = 0f;
            _targetLaneIndex = FindClosestLane(centerX);
            _laneIndex = _targetLaneIndex;

            // Step onto the beam: snap to its centre so entering from a side lane is always fair.
            Vector3 position = transform.position;
            position.x = centerX;
            _controller.enabled = false;
            transform.position = position;
            _controller.enabled = true;

            if (InputManager.Instance != null)
            {
                InputManager.Instance.RequestGyro(true);
            }

            return true;
        }

        /// <summary>Kills the runner once; later calls are ignored.</summary>
        public void Kill(DeathCause cause)
        {
            if (_state == RunnerState.Dead)
            {
                return;
            }

            if (_state == RunnerState.Balancing && InputManager.Instance != null)
            {
                InputManager.Instance.RequestGyro(false);
            }

            _state = RunnerState.Dead;
            GameEvents.RaiseRunnerKilled(cause);

            var settings = GameServices.Instance != null ? GameServices.Instance.Settings.Current : null;
            Haptics.Pulse(settings == null || settings.VibrationEnabled);
            if (GameServices.Instance != null)
            {
                GameServices.Instance.Audio.PlaySfx(SfxId.Hit);
            }
        }

        private void UpdateGroundedMovement(float dt, float forward)
        {
            float targetX = config.GetLaneX(_targetLaneIndex);
            float currentX = transform.position.x;
            float nextX = Mathf.MoveTowards(currentX, targetX, config.LaneChangeSpeed * dt);

            if (_state == RunnerState.Sliding)
            {
                _slideRemaining -= dt;
                if (_slideRemaining <= 0f)
                {
                    EndSlide();
                }
            }

            if (_controller.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }

            _verticalVelocity += config.Gravity * dt;
            float verticalStep = _verticalVelocity * dt;

            _controller.Move(new Vector3(nextX - currentX, verticalStep, forward));
            _distance += forward;

            if (_state == RunnerState.Jumping && _controller.isGrounded && _verticalVelocity <= 0f)
            {
                _state = RunnerState.Running;
            }
        }

        private void UpdateBalancing(float dt, float forward)
        {
            _balanceElapsed += dt;
            float input = InputManager.Instance != null ? InputManager.Instance.BalanceInput : 0f;
            _balanceInputApplied = Mathf.Clamp(input, -1f, 1f);
            float drift = _balanceDriftSpeed * Mathf.Sin(_balanceElapsed * _balanceDriftFrequency + _balanceDriftPhase);
            float lateral = (_balanceInputApplied * _balanceCorrectionSpeed + drift) * dt;

            Vector3 position = transform.position;
            float nextX = position.x + lateral;
            float nextY = Mathf.MoveTowards(position.y, 0f, config.GrindSnapSpeed * dt);
            _controller.Move(new Vector3(nextX - position.x, nextY - position.y, forward));
            _distance += forward;

            if (Mathf.Abs(transform.position.x - _balanceCenterX) > _balanceMaxOffset)
            {
                Kill(DeathCause.Fell);
                return;
            }

            if (transform.position.z >= _balanceEndZ)
            {
                EndBalance();
            }
        }

        private void EndBalance()
        {
            if (_state != RunnerState.Balancing)
            {
                return;
            }

            _state = RunnerState.Running;
            _balanceInputApplied = 0f;
            if (InputManager.Instance != null)
            {
                InputManager.Instance.RequestGyro(false);
            }
        }

        private void UpdateGrinding(float dt, float forward)
        {
            float snap = config.GrindSnapSpeed * dt;
            Vector3 position = transform.position;
            float nextX = Mathf.MoveTowards(position.x, _grindX, snap);
            float nextY = Mathf.MoveTowards(position.y, _grindY, snap);
            _controller.Move(new Vector3(nextX - position.x, nextY - position.y, forward));
            _distance += forward;

            if (transform.position.z >= _grindEndZ)
            {
                _state = RunnerState.Running;
                _verticalVelocity = 0f;
            }
        }

        private void ChangeLane(int delta)
        {
            int next = Mathf.Clamp(_targetLaneIndex + delta, 0, config.LaneCount - 1);
            if (next == _targetLaneIndex)
            {
                return;
            }

            _targetLaneIndex = next;
            _laneIndex = next;
            PlaySfx(SfxId.Lane);
        }

        private void BeginJump()
        {
            _state = RunnerState.Jumping;
            _verticalVelocity = Mathf.Sqrt(2f * Mathf.Abs(config.Gravity) * Mathf.Max(0.1f, config.JumpHeight));
            PlaySfx(SfxId.Jump);
        }

        private void BeginSlide()
        {
            _state = RunnerState.Sliding;
            _slideRemaining = Mathf.Max(0.05f, config.SlideDuration);
            _controller.height = config.SlideHeight;
            _controller.center = new Vector3(0f, _slideCenterY, 0f);
            PlaySfx(SfxId.Slide);
        }

        private void EndSlide()
        {
            _controller.height = config.StandingHeight;
            _controller.center = new Vector3(0f, _standingCenterY, 0f);
            _slideRemaining = 0f;
            if (_state == RunnerState.Sliding)
            {
                _state = RunnerState.Running;
            }
        }

        private int FindClosestLane(float worldX)
        {
            int best = 0;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < config.LaneCount; i++)
            {
                float d = Mathf.Abs(config.GetLaneX(i) - worldX);
                if (d < bestDistance)
                {
                    bestDistance = d;
                    best = i;
                }
            }

            return best;
        }

        private void CheckObstacleOverlap()
        {
            if (!IsAlive)
            {
                return;
            }

            Bounds bounds = _controller.bounds;
            float radius = Mathf.Max(0.05f, _controller.radius - 0.04f);
            float halfHeight = Mathf.Max(0f, bounds.extents.y - _controller.radius);
            Vector3 p1 = bounds.center + Vector3.down * halfHeight;
            Vector3 p2 = bounds.center + Vector3.up * halfHeight;

            int hitCount = Physics.OverlapCapsuleNonAlloc(p1, p2, radius, _overlapHits, ~0, QueryTriggerInteraction.Collide);
            for (int i = 0; i < hitCount; i++)
            {
                Collider hit = _overlapHits[i];
                _overlapHits[i] = null;
                if (hit == null || hit.transform.IsChildOf(transform))
                {
                    continue;
                }

                Obstacle obstacle = hit.GetComponentInParent<Obstacle>();
                if (obstacle != null && obstacle.IsLethal)
                {
                    Kill(DeathCause.Collision);
                    return;
                }
            }
        }

        private static void PlaySfx(SfxId id)
        {
            if (GameServices.Instance != null)
            {
                GameServices.Instance.Audio.PlaySfx(id);
            }
        }
    }
}
