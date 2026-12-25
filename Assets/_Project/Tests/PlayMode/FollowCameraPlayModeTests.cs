using System.Collections;
using NUnit.Framework;
using ShiftRun.CameraSystem;
using UnityEngine;
using UnityEngine.TestTools;

namespace ShiftRun.Tests.PlayMode
{
    /// <summary>
    /// Camera audit: portrait composition (runner in lower frame, obstacles ahead visible),
    /// bounded motion during jumps/lane changes and smooth tracking onto parkour heights.
    /// </summary>
    public sealed class FollowCameraPlayModeTests
    {
        private const float PortraitAspect = 1080f / 2340f;
        private static readonly Vector3 GameplayOffset = new Vector3(0f, 4.9f, -7.6f);
        private static readonly Vector3 GameplayLookAt = new Vector3(0f, 1.1f, 8f);

        private PlayModeHarness _h;

        [SetUp]
        public void SetUp()
        {
            _h = new PlayModeHarness();
            Time.timeScale = 1f;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            _h.Dispose();
            yield return null;
        }

        [UnityTest]
        public IEnumerator Snap_PortraitFraming_ShowsRunnerAndTrackAhead()
        {
            CreateRig(out Camera camera, out FollowCamera follow, out Transform target);
            yield return null;

            Assert.AreEqual(Vector3.zero, target.position);
            Assert.AreEqual(GameplayOffset, camera.transform.position, "Snap must place the camera at the authored offset.");
            Assert.Less(camera.transform.position.z, target.position.z, "Camera must sit behind the runner.");
            Assert.Greater(camera.transform.position.y, 1.5f, "Camera must look down from above the runner.");
            Assert.Greater(Vector3.Dot(camera.transform.forward, Vector3.forward), 0.9f, "Camera must look down the track.");

            camera.aspect = PortraitAspect;
            Vector3 feet = camera.WorldToViewportPoint(target.position);
            Vector3 torso = camera.WorldToViewportPoint(target.position + Vector3.up * 1.0f);
            Vector3 aheadLow = camera.WorldToViewportPoint(new Vector3(0f, 0f, 25f));
            Vector3 aheadObstacle = camera.WorldToViewportPoint(new Vector3(0f, 1.2f, 28f));
            Vector3 leftLane = camera.WorldToViewportPoint(new Vector3(-2f, 0f, 0f));
            Vector3 rightLane = camera.WorldToViewportPoint(new Vector3(2f, 0f, 0f));

            Assert.Greater(feet.z, 0f);
            Assert.IsTrue(feet.x > 0.35f && feet.x < 0.65f, $"Runner feet should be horizontally centred: {feet}");
            Assert.IsTrue(feet.y > 0.05f && feet.y < 0.45f, $"Runner should sit in the lower portrait frame: {feet}");
            Assert.IsTrue(torso.y > feet.y && torso.y < 0.6f, $"Runner torso should stay visible above the feet: {torso}");

            Assert.Greater(aheadLow.z, 0f);
            Assert.IsTrue(aheadLow.y > 0.45f && aheadLow.y < 0.95f, $"Track ahead should occupy the upper-middle frame: {aheadLow}");
            Assert.Greater(aheadObstacle.z, 0f);
            Assert.IsTrue(aheadObstacle.y > 0.35f && aheadObstacle.y < 0.95f, $"Obstacles ahead must be clearly visible: {aheadObstacle}");

            Assert.IsTrue(leftLane.z > 0f && leftLane.x > 0f && leftLane.x < 1f, $"Left lane should be visible: {leftLane}");
            Assert.IsTrue(rightLane.z > 0f && rightLane.x > 0f && rightLane.x < 1f, $"Right lane should be visible: {rightLane}");
        }

        [UnityTest]
        public IEnumerator Follow_LaneChangeAndJump_IsSmooth_KeepsRunnerVisible_AndDampsVerticalBob()
        {
            CreateRig(out Camera camera, out FollowCamera follow, out Transform target);
            yield return null;

            camera.aspect = PortraitAspect;
            Vector3 startCameraPos = camera.transform.position;
            Vector3 previousCameraPos = camera.transform.position;
            Quaternion previousCameraRot = camera.transform.rotation;
            float previousTargetY = target.position.y;
            float maxSpeed = 0f;
            float maxAngularSpeed = 0f;
            float maxCameraY = startCameraPos.y;
            float maxTargetY = 0f;
            bool runnerAlwaysVisible = true;
            float elapsed = 0f;

            const float duration = 0.95f;
            const float jumpHeight = 1.9f;
            const float jumpDuration = 0.63f;
            const float laneChangeDuration = 0.3f;

            while (elapsed < duration)
            {
                float t = Mathf.Min(elapsed, jumpDuration);
                float normalizedJump = t / jumpDuration;
                float jumpY = normalizedJump <= 1f ? jumpHeight * 4f * normalizedJump * (1f - normalizedJump) : 0f;
                float laneT = Mathf.Clamp01(elapsed / laneChangeDuration);
                float laneX = 2f * (laneT * laneT * (3f - 2f * laneT));
                target.position = new Vector3(laneX, jumpY, elapsed * 10f);
                maxTargetY = Mathf.Max(maxTargetY, jumpY);

                yield return null;

                float dt = Time.deltaTime;
                elapsed += dt > 0f ? dt : 0.016f;
                camera.aspect = PortraitAspect;

                Vector3 cameraPos = camera.transform.position;
                Quaternion cameraRot = camera.transform.rotation;
                if (dt > 0f)
                {
                    maxSpeed = Mathf.Max(maxSpeed, Vector3.Distance(previousCameraPos, cameraPos) / dt);
                    maxAngularSpeed = Mathf.Max(maxAngularSpeed, Quaternion.Angle(previousCameraRot, cameraRot) / dt);
                }

                maxCameraY = Mathf.Max(maxCameraY, cameraPos.y);
                Vector3 viewport = camera.WorldToViewportPoint(target.position + Vector3.up * 1f);
                if (viewport.z <= 0f || viewport.x < 0.02f || viewport.x > 0.98f || viewport.y < 0.03f || viewport.y > 0.97f)
                {
                    runnerAlwaysVisible = false;
                }

                previousCameraPos = cameraPos;
                previousCameraRot = cameraRot;
                previousTargetY = target.position.y;
            }

            // Sanity check that the scripted jump actually happened.
            Assert.Greater(maxTargetY, 1.8f, "Jump test setup must reach the full jump height.");
            Assert.IsTrue(runnerAlwaysVisible, "Runner must remain inside the portrait viewport during lane change and jump.");
            Assert.Less(maxSpeed, 16f, $"Camera speed spiked during jump/lane change: {maxSpeed:0.00} m/s");
            Assert.Less(maxAngularSpeed, 150f, $"Camera rotation spiked during jump/lane change: {maxAngularSpeed:0.0} deg/s");

            float cameraVerticalTravel = maxCameraY - startCameraPos.y;
            Assert.Greater(cameraVerticalTravel, 0.01f, "Camera should follow the jump vertically to some degree.");
            Assert.Less(cameraVerticalTravel, maxTargetY * 0.8f,
                $"Vertical camera bob should be damped relative to the {maxTargetY:0.00} m jump (camera rose {cameraVerticalTravel:0.00} m).");
            Assert.Greater(previousTargetY, -0.01f);
        }

        [UnityTest]
        public IEnumerator Follow_RailHeightStep_SmoothlyTracksParkourHeight()
        {
            CreateRig(out Camera camera, out FollowCamera follow, out Transform target);
            yield return null;

            camera.aspect = PortraitAspect;
            Vector3 previousPos = camera.transform.position;
            Quaternion previousRot = camera.transform.rotation;
            Vector3 startPos = previousPos;
            float maxSpeed = 0f;
            float maxAngularSpeed = 0f;
            bool runnerVisible = true;
            target.position = new Vector3(0f, 1.1f, 0f);

            float elapsed = 0f;
            while (elapsed < 0.7f)
            {
                yield return null;
                float dt = Time.deltaTime;
                elapsed += dt > 0f ? dt : 0.016f;
                camera.aspect = PortraitAspect;

                Vector3 pos = camera.transform.position;
                if (dt > 0f)
                {
                    maxSpeed = Mathf.Max(maxSpeed, Vector3.Distance(previousPos, pos) / dt);
                    maxAngularSpeed = Mathf.Max(maxAngularSpeed, Quaternion.Angle(previousRot, camera.transform.rotation) / dt);
                }

                Vector3 viewport = camera.WorldToViewportPoint(target.position + Vector3.up);
                if (viewport.z <= 0f || viewport.x < 0.02f || viewport.x > 0.98f || viewport.y < 0.03f || viewport.y > 0.97f)
                {
                    runnerVisible = false;
                }

                previousPos = pos;
                previousRot = camera.transform.rotation;
            }

            Assert.IsTrue(runnerVisible, "Runner must stay in view while climbing to rail height.");
            Assert.Greater(camera.transform.position.y, startPos.y + 0.4f, "Camera should smoothly rise to follow the runner onto the rail.");
            Assert.Greater(camera.transform.position.y, 3.5f);
            Assert.Less(camera.transform.position.y, 4.9f + 1.1f + 0.05f, "Vertical smoothing must not overshoot the rail height offset.");
            Assert.Less(maxSpeed, 12f, $"Camera speed spiked when stepping onto rail height: {maxSpeed:0.00} m/s");
            Assert.Less(maxAngularSpeed, 100f, $"Camera rotation spiked when stepping onto rail height: {maxAngularSpeed:0.0} deg/s");
        }

        private void CreateRig(out Camera camera, out FollowCamera follow, out Transform target)
        {
            GameObject targetGo = _h.Root("[CameraTarget]");
            targetGo.transform.position = Vector3.zero;
            GameObject cameraGo = _h.Root("[FollowCamera]");
            camera = cameraGo.AddComponent<Camera>();
            camera.fieldOfView = 64f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 150f;
            camera.aspect = PortraitAspect;
            follow = cameraGo.AddComponent<FollowCamera>();
            PlayModeHarness.SetField(follow, "target", targetGo.transform);
            PlayModeHarness.SetField(follow, "offset", GameplayOffset);
            PlayModeHarness.SetField(follow, "lookAtOffset", GameplayLookAt);
            PlayModeHarness.SetField(follow, "smoothTime", 0.12f);
            PlayModeHarness.SetField(follow, "verticalSmoothTime", 0.38f);
            PlayModeHarness.SetField(follow, "snapOnStart", true);
            follow.Snap();
            target = targetGo.transform;
        }
    }
}
