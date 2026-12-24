using NUnit.Framework;
using ShiftRun.Core;

namespace ShiftRun.Tests.EditMode
{
    public sealed class QualityServiceTests
    {
        [Test]
        public void ResolveAutoTier_DesktopOrEditor_AlwaysHigh()
        {
            Assert.AreEqual(QualityTier.High, QualityService.ResolveAutoTier(false, 2, 1024));
            Assert.AreEqual(QualityTier.High, QualityService.ResolveAutoTier(false, 16, 32768));
        }

        [TestCase(4, 2048, QualityTier.Low)]
        [TestCase(6, 3000, QualityTier.Low)]
        [TestCase(5, 8192, QualityTier.Low)]
        [TestCase(6, 4096, QualityTier.Medium)]
        [TestCase(7, 5000, QualityTier.Medium)]
        [TestCase(8, 6000, QualityTier.Medium)]
        [TestCase(8, 6144, QualityTier.High)]
        [TestCase(12, 8192, QualityTier.High)]
        public void ResolveAutoTier_MobileScalesByCoresAndMemory(int cores, int memoryMb, QualityTier expected)
        {
            Assert.AreEqual(expected, QualityService.ResolveAutoTier(true, cores, memoryMb));
        }
    }
}
