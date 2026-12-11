
using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SignalMarkerTests
    {
        [Fact]
        public void Constructor_WithValidParameters_SetsProperties()
        {
            var marker = new SignalMarker(3, CrossingDirection.Up);

            Assert.Equal(3, marker.SampleIndex);
            Assert.Equal(CrossingDirection.Up, marker.Direction);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(-5)]
        public void Constructor_WithNegativeIndex_ThrowsArgumentOutOfRangeException(
            int sampleIndex)
        {
            var exception = Assert.Throws<ArgumentOutOfRangeException>(
                () => new SignalMarker(sampleIndex, CrossingDirection.Up));

            Assert.Equal("sampleIndex", exception.ParamName);
        }

        [Fact]
        public void Constructor_WithInvalidDirection_ThrowsArgumentOutOfRangeException()
        {
            var exception = Assert.Throws<ArgumentOutOfRangeException>(
                () => new SignalMarker(3, (CrossingDirection)42));

            Assert.Equal("direction", exception.ParamName);
        }
    }
}
