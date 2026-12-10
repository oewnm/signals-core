
using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SineGeneratorTests
    {
        [Fact]
        public void Generate_WithPeriodOne_ReturnsCorrectValues()
        {
            var generator = new SineGenerator(
                period: 1,
                phase: 0,
                amplitude: 1);

            var sampling = new SamplingParameters(4, 1);

            var signal = generator.Generate(sampling);

            Assert.Equal(0f, signal.Data[0], 1e-6f);
            Assert.Equal(1f, signal.Data[1], 1e-6f);
            Assert.Equal(0f, signal.Data[2], 1e-6f);
        }

        [Fact]
        public void Generate_WithNullSampling_ThrowsArgumentNullException()
        {
            var generator = new SineGenerator(
                period: 1,
                phase: 0,
                amplitude: 1);

            Assert.Throws<ArgumentNullException>(
                () => generator.Generate(null));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_WithInvalidPeriod_ThrowsException(
            float period)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new SineGenerator(period, 0, 1));
        }
    }
}
