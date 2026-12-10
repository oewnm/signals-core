using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class LineGeneratorTests
    {
        [Fact]
        public void Generate_WithK2AndB1_ReturnsCorrectValues()
        {
            var generator = new LineGenerator(k: 2, b: 1);
            var sampling = new SamplingParameters(4, 1);

            var signal = generator.Generate(sampling);

            Assert.Equal(1f, signal.Data[0], 1e-6f);
            Assert.Equal(1.5f, signal.Data[1], 1e-6f);
            Assert.Equal(2f, signal.Data[2], 1e-6f);
            Assert.Equal(2.5f, signal.Data[3], 1e-6f);
        }

        [Fact]
        public void Generate_WithNullSampling_ThrowsArgumentNullException()
        {
            var generator = new LineGenerator(k: 2, b: 1);

            Assert.Throws<ArgumentNullException>(
                () => generator.Generate(null));
        }
    }
}
