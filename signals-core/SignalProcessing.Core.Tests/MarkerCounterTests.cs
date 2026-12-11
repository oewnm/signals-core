using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class MarkerCounterTests
    {
        [Fact]
        public void OnMarkerDetected_IncrementsCount()
        {
            var counter = new MarkerCounter();

            var signal = new SingleChannelSignal(
                new float[] { -1f, 0f, 1f },
                10f);

            var marker = new SignalMarker(
                1,
                CrossingDirection.Up);

            var args = new MarkerDetectedEventArgs(signal, marker);

            counter.OnMarkerDetected(this, args);

            Assert.Equal(1, counter.Count);
        }

        [Fact]
        public void Reset_SetsCountToZero()
        {
            var counter = new MarkerCounter();

            var signal = new SingleChannelSignal(
                new float[] { -1f, 0f, 1f },
                10f);

            var marker = new SignalMarker(
                1,
                CrossingDirection.Up);

            var args = new MarkerDetectedEventArgs(signal, marker);

            counter.OnMarkerDetected(this, args);
            counter.Reset();

            Assert.Equal(0, counter.Count);
        }

        [Fact]
        public void OnMarkerDetected_NullArgs_ThrowsException()
        {
            var counter = new MarkerCounter();

            Assert.Throws<ArgumentNullException>(
                () => counter.OnMarkerDetected(this, null));
        }
    }
}
