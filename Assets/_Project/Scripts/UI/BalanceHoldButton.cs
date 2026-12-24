using ShiftRun.Input;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ShiftRun.UI
{
    /// <summary>
    /// Hold-to-balance touch fallback button. Works without a gyroscope or when gyro is disabled.
    /// Keeps all game logic in the input layer by forwarding a normalised balance value.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public sealed class BalanceHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private float value = 1f;

        private bool _held;

        public void OnPointerDown(PointerEventData eventData)
        {
            _held = true;
            if (InputManager.Instance != null)
            {
                InputManager.Instance.SetTouchBalance(value);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Release();
        }

        private void OnDisable()
        {
            Release();
        }

        private void Release()
        {
            if (!_held)
            {
                return;
            }

            _held = false;
            if (InputManager.Instance != null)
            {
                InputManager.Instance.ClearTouchBalance();
            }
        }
    }
}
