using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class MarkerDetectedEventArgsTests
    {
        [Fact]
        public void Constructor_WithValidParameters_CalculatesTimeAndValue()
        {
            var signal = new SingleChannelSignal(
                new float[] { 0, 2, -3 }, 10);

            var marker = new SignalMarker(
                2, CrossingDirection.Down);

            var args = new MarkerDetectedEventArgs(signal, marker);

            Assert.Same(signal, args.Signal);
            Assert.Same(marker, args.Marker);
            Assert.Equal(0.2f, args.Time, 0.000001f);
            Assert.Equal(-3f, args.Value, 0.000001f);
        }

        [Fact]
        public void Constructor_WithNullSignal_ThrowsArgumentNullException()
        {
            var marker = new SignalMarker(
                0, CrossingDirection.Up);

            var exception = Assert.Throws<ArgumentNullException>(
                () => new MarkerDetectedEventArgs(null, marker));

            Assert.Equal("signal", exception.ParamName);
        }

        [Fact]
        public void Constructor_WithNullMarker_ThrowsArgumentNullException()
        {
            var signal = new SingleChannelSignal(
                new float[] { 0, 2, -3 }, 10);

            var exception = Assert.Throws<ArgumentNullException>(
                () => new MarkerDetectedEventArgs(signal, null));

            Assert.Equal("marker", exception.ParamName);
        }

        [Fact]
        public void Constructor_WithMarkerOutsideSignal_ThrowsArgumentOutOfRangeException()
        {
            var signal = new SingleChannelSignal(
                new float[] { 0, 2, -3 }, 10);

            var marker = new SignalMarker(
                3, CrossingDirection.Down);

            var exception = Assert.Throws<ArgumentOutOfRangeException>(
                () => new MarkerDetectedEventArgs(signal, marker));

            Assert.Equal("marker", exception.ParamName);
        }
    }
}
