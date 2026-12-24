using NUnit.Framework;
using ShiftRun.Input;
using UnityEngine;

namespace ShiftRun.Tests.EditMode
{
    public sealed class SwipeGestureDetectorTests
    {
        [TestCase(-120f, 10f, RunnerCommand.MoveLaneLeft)]
        [TestCase(120f, 10f, RunnerCommand.MoveLaneRight)]
        [TestCase(15f, 120f, RunnerCommand.Jump)]
        [TestCase(15f, -120f, RunnerCommand.Slide)]
        public void Classify_MapsDirectionsToCommands(float dx, float dy, RunnerCommand expected)
        {
            RunnerCommand? command = SwipeGestureDetector.Classify(new Vector2(dx, dy), 0.2f, 60f, 0.7f);
            Assert.AreEqual(expected, command);
        }

        [Test]
        public void Classify_IgnoresShortMovement()
        {
            Assert.IsNull(SwipeGestureDetector.Classify(new Vector2(30f, 10f), 0.2f, 60f, 0.7f));
        }

        [Test]
        public void Classify_IgnoresSlowSwipes()
        {
            Assert.IsNull(SwipeGestureDetector.Classify(new Vector2(200f, 0f), 0.9f, 60f, 0.7f));
        }

        [Test]
        public void PointerMove_EmitsAtMostOneCommandPerGesture()
        {
            var detector = new SwipeGestureDetector(60f, 0.7f);
            detector.PointerDown(new Vector2(100f, 100f), 0f);

            Assert.IsNull(detector.PointerMove(new Vector2(110f, 100f), 0.05f));
            Assert.AreEqual(RunnerCommand.MoveLaneRight, detector.PointerMove(new Vector2(190f, 100f), 0.1f));
            Assert.IsNull(detector.PointerMove(new Vector2(300f, 100f), 0.12f));

            detector.PointerUp();

            detector.PointerDown(new Vector2(100f, 100f), 1f);
            Assert.AreEqual(RunnerCommand.Jump, detector.PointerMove(new Vector2(100f, 170f), 1.1f));
        }

        [Test]
        public void PointerMove_StopsTrackingAfterMaxDuration()
        {
            var detector = new SwipeGestureDetector(60f, 0.5f);
            detector.PointerDown(new Vector2(0f, 0f), 0f);

            Assert.IsNull(detector.PointerMove(new Vector2(200f, 0f), 0.6f));
            Assert.IsNull(detector.PointerMove(new Vector2(200f, 0f), 0.65f));
        }

        [Test]
        public void Cancel_DropsActiveGesture()
        {
            var detector = new SwipeGestureDetector(60f, 0.7f);
            detector.PointerDown(new Vector2(0f, 0f), 0f);
            detector.Cancel();

            Assert.IsNull(detector.PointerMove(new Vector2(200f, 0f), 0.1f));
        }
    }
}
