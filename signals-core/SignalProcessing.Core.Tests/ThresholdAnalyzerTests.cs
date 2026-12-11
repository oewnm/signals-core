using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class ThresholdAnalyzerTests
    {
        [Fact]
        public void Analyze_WithoutSubscribers_ReturnsCorrectMarkers()
        {
            var data = new float[] { -1, 1, 2, -1, -2, 1 };
            var original = (float[])data.Clone();
            var signal = new SingleChannelSignal(data, 10);

            var analyzer = new ThresholdAnalyzer();

            var result = analyzer.Analyze(signal, 0);

            Assert.Same(signal, result.Signal);
            Assert.Equal(original, signal.Data);

            Assert.Equal(3, result.Markers.Count);

            Assert.Equal(1, result.Markers[0].SampleIndex);
            Assert.Equal(CrossingDirection.Up, result.Markers[0].Direction);

            Assert.Equal(3, result.Markers[1].SampleIndex);
            Assert.Equal(CrossingDirection.Down, result.Markers[1].Direction);

            Assert.Equal(5, result.Markers[2].SampleIndex);
            Assert.Equal(CrossingDirection.Up, result.Markers[2].Direction);
        }

        [Fact]
        public void Analyze_ThresholdPlateau_ReturnsTwoMarkers()
        {
            var signal = new SingleChannelSignal(
                new float[] { -1, 0, 0, -1 }, 10);

            var analyzer = new ThresholdAnalyzer();

            var result = analyzer.Analyze(signal, 0);

            Assert.Equal(2, result.Markers.Count);

            Assert.Equal(1, result.Markers[0].SampleIndex);
            Assert.Equal(CrossingDirection.Up, result.Markers[0].Direction);

            Assert.Equal(3, result.Markers[1].SampleIndex);
            Assert.Equal(CrossingDirection.Down, result.Markers[1].Direction);
        }

        [Fact]
        public void Analyze_WithoutCrossings_ReturnsEmptyResultAndNoEvents()
        {
            var analyzer = new ThresholdAnalyzer();
            int eventCount = 0;

            analyzer.MarkerDetected += (sender, e) => eventCount++;

            var signals = new[]
            {
                new SingleChannelSignal(new float[0], 10),
                new SingleChannelSignal(new float[] { 1 }, 10),
                new SingleChannelSignal(new float[] { 1, 2, 3 }, 10)
            };

            foreach (var signal in signals)
            {
                var result = analyzer.Analyze(signal, 0);

                Assert.Empty(result.Markers);
                Assert.Same(signal, result.Signal);
            }

            Assert.Equal(0, eventCount);
        }

        [Fact]
        public void Analyze_TwoSubscribersAndUnsubscribe_NotifyCorrectHandlers()
        {
            var analyzer = new ThresholdAnalyzer();
            var signal = new SingleChannelSignal(
                new float[] { -1, 1 }, 10);

            int firstCount = 0;
            int secondCount = 0;

            object receivedSender = null;
            MarkerDetectedEventArgs receivedArgs = null;

            EventHandler<MarkerDetectedEventArgs> firstHandler =
                (sender, e) =>
                {
                    firstCount++;
                    receivedSender = sender;
                    receivedArgs = e;
                };

            EventHandler<MarkerDetectedEventArgs> secondHandler =
                (sender, e) => secondCount++;

            analyzer.MarkerDetected += firstHandler;
            analyzer.MarkerDetected += secondHandler;

            var firstResult = analyzer.Analyze(signal, 0);

            Assert.Equal(1, firstCount);
            Assert.Equal(1, secondCount);

            Assert.Same(analyzer, receivedSender);
            Assert.Same(signal, receivedArgs.Signal);
            Assert.Same(firstResult.Markers[0], receivedArgs.Marker);

            analyzer.MarkerDetected -= secondHandler;

            var secondResult = analyzer.Analyze(signal, 0);

            Assert.Equal(2, firstCount);
            Assert.Equal(1, secondCount);
            Assert.Single(firstResult.Markers);
            Assert.Single(secondResult.Markers);
        }

        [Fact]
        public void Analyze_WithNullSignal_ThrowsArgumentNullException()
        {
            var analyzer = new ThresholdAnalyzer();

            var exception = Assert.Throws<ArgumentNullException>(
                () => analyzer.Analyze(null, 0));

            Assert.Equal("signal", exception.ParamName);
        }

        [Theory]
        [InlineData(float.NaN)]
        [InlineData(float.PositiveInfinity)]
        [InlineData(float.NegativeInfinity)]
        public void Analyze_WithInvalidThreshold_ThrowsArgumentOutOfRangeException(
            float threshold)
        {
            var analyzer = new ThresholdAnalyzer();
            var signal = new SingleChannelSignal(
                new float[] { -1, 1 }, 10);

            int eventCount = 0;
            analyzer.MarkerDetected += (sender, e) => eventCount++;

            var exception = Assert.Throws<ArgumentOutOfRangeException>(
                () => analyzer.Analyze(signal, threshold));

            Assert.Equal("threshold", exception.ParamName);
            Assert.Equal(0, eventCount);
        }

        [Fact]
        public void Analyze_WithNonFiniteSignalValues_ThrowsArgumentExceptionWithoutEvents()
        {
            var invalidValues = new[]
            {
                new float[] { -1, 1, float.NaN },
                new float[] { -1, 1, float.PositiveInfinity },
                new float[] { -1, 1, float.NegativeInfinity }
            };

            foreach (var data in invalidValues)
            {
                var analyzer = new ThresholdAnalyzer();
                var signal = new SingleChannelSignal(data, 10);

                int eventCount = 0;
                analyzer.MarkerDetected += (sender, e) => eventCount++;

                var exception = Assert.Throws<ArgumentException>(
                    () => analyzer.Analyze(signal, 0));

                Assert.Equal("signal", exception.ParamName);
                Assert.Equal(0, eventCount);
            }
        }
    }
}
