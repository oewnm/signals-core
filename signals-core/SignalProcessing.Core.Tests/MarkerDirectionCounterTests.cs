using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class MarkerDirectionCounterTests
    {
        [Fact]
        public void OnMarkerDetected_CountsDirectionsSeparately()
        {
            var counter = new MarkerDirectionCounter();

            var signal = new SingleChannelSignal(
                new float[] { -1f, 1f, -1f },
                10f);

            var upMarker = new SignalMarker(
                1,
                CrossingDirection.Up);

            var downMarker = new SignalMarker(
                2,
                CrossingDirection.Down);

            counter.OnMarkerDetected(
                this,
                new MarkerDetectedEventArgs(signal, upMarker));

            counter.OnMarkerDetected(
                this,
                new MarkerDetectedEventArgs(signal, downMarker));

            counter.OnMarkerDetected(
                this,
                new MarkerDetectedEventArgs(signal, upMarker));

            Assert.Equal(2, counter.UpCount);
            Assert.Equal(1, counter.DownCount);
        }

        [Fact]
        public void Reset_SetsBothCountsToZero()
        {
            var counter = new MarkerDirectionCounter();

            var signal = new SingleChannelSignal(
                new float[] { -1f, 1f, -1f },
                10f);

            counter.OnMarkerDetected(
                this,
                new MarkerDetectedEventArgs(
                    signal,
                    new SignalMarker(1, CrossingDirection.Up)));

            counter.OnMarkerDetected(
                this,
                new MarkerDetectedEventArgs(
                    signal,
                    new SignalMarker(2, CrossingDirection.Down)));

            counter.Reset();

            Assert.Equal(0, counter.UpCount);
            Assert.Equal(0, counter.DownCount);
        }

        [Fact]
        public void OnMarkerDetected_NullArgs_ThrowsException()
        {
            var counter = new MarkerDirectionCounter();

            Assert.Throws<ArgumentNullException>(
                () => counter.OnMarkerDetected(this, null));
        }
    }
}
