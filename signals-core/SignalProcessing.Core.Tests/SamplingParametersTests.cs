
using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SamplingParametersTests
    {
        [Fact]
        public void Constructor_WithValidParameters_ReturnsCorrectSampleCount()
        {
            var sampling = new SamplingParameters(100, 2);

            Assert.Equal(200, sampling.SampleCount);
            Assert.Equal(100f, sampling.SamplingRate);
            Assert.Equal(2f, sampling.Duration);
        }

        [Theory]
        [InlineData(0, 2)]
        [InlineData(-100, 2)]
        [InlineData(100, 0)]
        [InlineData(100, -2)]
        public void Constructor_WithInvalidParameters_ThrowsException(
            float samplingRate,
            float duration)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new SamplingParameters(samplingRate, duration));
        }

        [Fact]
        public void TimeAt_ReturnsCorrectTime()
        {
            var sampling = new SamplingParameters(100, 2);

            Assert.Equal(0.5f, sampling.TimeAt(50));
        }
    }
}
