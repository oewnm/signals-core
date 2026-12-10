
using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class NoiseGeneratorTests
    {
        [Fact]
        public void Generate_WithFixedSeed_ReturnsValuesWithinRange()
        {
            const float range = 2f;

            var generator = new NoiseGenerator(
                range,
                () => new Random(42));

            var sampling = new SamplingParameters(100, 2);

            var signal = generator.Generate(sampling);

            Assert.Equal(200, signal.Data.Length);

            foreach (float value in signal.Data)
            {
                Assert.InRange(value, -range, range);
            }
        }

        [Fact]
        public void Generate_WithSameSeed_ReturnsSameValues()
        {
            var sampling = new SamplingParameters(100, 2);

            var generator1 = new NoiseGenerator(
                1,
                () => new Random(42));

            var generator2 = new NoiseGenerator(
                1,
                () => new Random(42));

            var signal1 = generator1.Generate(sampling);
            var signal2 = generator2.Generate(sampling);

            Assert.Equal(signal1.Data, signal2.Data);
        }

        [Fact]
        public void Generate_WithNullSampling_ThrowsArgumentNullException()
        {
            var generator = new NoiseGenerator(
                range: 1,
                randomFactory: () => new Random(42));

            Assert.Throws<ArgumentNullException>(
                () => generator.Generate(null));
        }

        [Theory]
        [InlineData(-1)]
        public void Constructor_WithNegativeRange_ThrowsException(
            float range)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new NoiseGenerator(range));
        }
    }
}
