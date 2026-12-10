
using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SignalGeneratorFactoryTests
    {
        [Fact]
        public void Create_WithSineParameters_ReturnsSineGenerator()
        {
            var parameters = new SineParameters
            {
                Period = 1,
                Phase = 0,
                Amplitude = 1
            };

            var generator = SignalGeneratorFactory.Create(parameters);

            Assert.IsType<SineGenerator>(generator);
        }

        [Fact]
        public void Create_WithLineParameters_ReturnsLineGenerator()
        {
            var parameters = new LineParameters
            {
                K = 2,
                B = 1
            };

            var generator = SignalGeneratorFactory.Create(parameters);

            Assert.IsType<LineGenerator>(generator);
        }

        [Fact]
        public void Create_WithNoiseParameters_ReturnsNoiseGenerator()
        {
            var parameters = new NoiseParameters
            {
                Range = 1
            };

            var generator = SignalGeneratorFactory.Create(parameters);

            Assert.IsType<NoiseGenerator>(generator);
        }

        [Fact]
        public void Create_WithNull_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(
                () => SignalGeneratorFactory.Create(null));
        }

        [Fact]
        public void Create_WithUnsupportedParameters_ThrowsNotSupportedException()
        {
            var parameters = new FakeParameters();

            var exception = Assert.Throws<NotSupportedException>(
                () => SignalGeneratorFactory.Create(parameters));

            Assert.Contains(
                nameof(FakeParameters),
                exception.Message);
        }

        private sealed class FakeParameters : GeneratorParameters
        {
        }
    }
}
