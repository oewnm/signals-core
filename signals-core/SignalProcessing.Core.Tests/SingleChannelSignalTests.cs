
using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SingleChannelSignalTests
    {
        [Fact]
        public void Constructor_NullData_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(
                () => new SingleChannelSignal(null, 100f));
        }

        [Theory]
        [InlineData(0f)]
        [InlineData(-1f)]
        public void Constructor_InvalidFrequency_ThrowsArgumentOutOfRangeException(
            float frequency)
        {
            float[] data = { 1f, 2f, 3f };

            Assert.Throws<ArgumentOutOfRangeException>(
                () => new SingleChannelSignal(data, frequency));
        }

        [Fact]
        public void Constructor_ValidData_CopiesData()
        {
            float[] data = { 1f, 2f, 3f };

            SingleChannelSignal signal =
                new SingleChannelSignal(data, 100f);

            Assert.Equal(100f, signal.Frequency);
            Assert.Equal(data, signal.Data);
            Assert.NotSame(data, signal.Data);
        }
    }
}
