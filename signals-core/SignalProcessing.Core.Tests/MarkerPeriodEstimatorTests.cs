using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class MarkerPeriodEstimatorTests
    {
        [Fact]
        public void OnMarkerDetected_CalculatesAveragePeriod()
        {
            var estimator = new MarkerPeriodEstimator();

            var signal = new SingleChannelSignal(
                new float[] { -1, 1, -1, -1, -1, 1 },
                10);

            estimator.OnMarkerDetected(
                this,
                new MarkerDetectedEventArgs(
                    signal,
                    new SignalMarker(1, CrossingDirection.Up)));

            estimator.OnMarkerDetected(
                this,
                new MarkerDetectedEventArgs(
                    signal,
                    new SignalMarker(3, CrossingDirection.Down)));

            estimator.OnMarkerDetected(
                this,
                new MarkerDetectedEventArgs(
                    signal,
                    new SignalMarker(5, CrossingDirection.Up)));

            Assert.Equal(0.4f, estimator.AveragePeriod.Value, 5);
        }

        [Fact]
        public void AveragePeriod_IsNull_WhenFewerThanTwoUpMarkers()
        {
            var estimator = new MarkerPeriodEstimator();

            Assert.Null(estimator.AveragePeriod);

            var signal = new SingleChannelSignal(
                new float[] { -1, 1 },
                10);

            estimator.OnMarkerDetected(
                this,
                new MarkerDetectedEventArgs(
                    signal,
                    new SignalMarker(1, CrossingDirection.Up)));

            Assert.Null(estimator.AveragePeriod);
        }

        [Fact]
        public void Reset_ClearsAccumulatedData()
        {
            var estimator = new MarkerPeriodEstimator();

            var signal = new SingleChannelSignal(
                new float[] { -1, 1, -1, 1 },
                10);

            estimator.OnMarkerDetected(
                this,
                new MarkerDetectedEventArgs(
                    signal,
                    new SignalMarker(1, CrossingDirection.Up)));

            estimator.OnMarkerDetected(
                this,
                new MarkerDetectedEventArgs(
                    signal,
                    new SignalMarker(3, CrossingDirection.Up)));

            estimator.Reset();

            Assert.Null(estimator.AveragePeriod);
        }

        [Fact]
        public void OnMarkerDetected_NullArgs_ThrowsException()
        {
            var estimator = new MarkerPeriodEstimator();

            Assert.Throws<ArgumentNullException>(
                () => estimator.OnMarkerDetected(this, null));
        }
    }
}
