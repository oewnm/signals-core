
using System;
using System.Collections.Generic;
using Xunit;
using SignalProcessing.Core;

namespace SignalProcessing.Core.Tests
{
    public class SingleChannelRangeAnalyzerTests
    {
        [Fact]
        public void Analyze_DetectsOutOfRangeSignal()
        {
            var analyzer = new SingleChannelRangeAnalyzer(
                -1, 1, 0.2, 10);

            var events = new List<OutOfRangeEventArgs>();

            analyzer.OutOfRangeDetected +=
                (s, e) => events.Add(e);

            analyzer.Analyze(
                new float[] { 0, 0, 2, 2, 2, 0 }, 10);

            Assert.Single(events);
            Assert.Equal(2, events[0].StartIndex);
            Assert.Equal(4, events[0].EndIndex);
        }

        [Fact]
        public void Analyze_DetectsCorrectTimeInterval()
        {
            var analyzer = new SingleChannelRangeAnalyzer(
                -1, 1, 0.2, 10);

            OutOfRangeEventArgs detected = null;

            analyzer.OutOfRangeDetected +=
                (s, e) => detected = e;

            analyzer.Analyze(
                new float[] { 0, 2, 2, 0 }, 10);

            Assert.NotNull(detected);
            Assert.Equal(0.1, detected.StartTime, 5);
            Assert.Equal(0.3, detected.EndTime, 5);
        }

        [Fact]
        public void Analyze_DoesNotDetectShortInterval()
        {
            var analyzer = new SingleChannelRangeAnalyzer(
                -1, 1, 0.3, 10);

            int count = 0;

            analyzer.OutOfRangeDetected +=
                (s, e) => count++;

            analyzer.Analyze(
                new float[] { 0, 2, 2, 0 }, 10);

            Assert.Equal(0, count);
        }

        [Fact]
        public void Analyze_DetectsMultipleIntervals()
        {
            var analyzer = new SingleChannelRangeAnalyzer(
                -1, 1, 0.1, 10);

            int count = 0;

            analyzer.OutOfRangeDetected +=
                (s, e) => count++;

            analyzer.Analyze(
                new float[] { 2, 2, 0, 0, 3, 3 }, 10);

            Assert.Equal(2, count);
        }

        [Fact]
        public void Analyze_ValuesOnBoundaryAreNotOutOfRange()
        {
            var analyzer = new SingleChannelRangeAnalyzer(
                -1, 1, 0.1, 10);

            int count = 0;

            analyzer.OutOfRangeDetected +=
                (s, e) => count++;

            analyzer.Analyze(
                new float[] { -1, 0, 1 }, 10);

            Assert.Equal(0, count);
        }

        [Fact]
        public void Analyze_WithNullData_ThrowsException()
        {
            var analyzer = new SingleChannelRangeAnalyzer(
                -1, 1, 0.1, 10);

            Assert.Throws<ArgumentNullException>(
                () => analyzer.Analyze(null, 10));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        public void Analyze_WithInvalidSampleRate_ThrowsException(
            double sampleRate)
        {
            var analyzer = new SingleChannelRangeAnalyzer(
                -1, 1, 0.1, 10);

            Assert.Throws<ArgumentOutOfRangeException>(
                () => analyzer.Analyze(
                    new float[] { 0, 2 }, sampleRate));
        }

        [Theory]
        [InlineData(float.NaN)]
        [InlineData(float.PositiveInfinity)]
        [InlineData(float.NegativeInfinity)]
        public void Analyze_WithInvalidData_ThrowsException(
            float value)
        {
            var analyzer = new SingleChannelRangeAnalyzer(
                -1, 1, 0.1, 10);

            Assert.Throws<ArgumentException>(
                () => analyzer.Analyze(
                    new float[] { 0, value }, 10));
        }

        [Fact]
        public void Constructor_WithInvalidRange_ThrowsException()
        {
            Assert.Throws<ArgumentException>(
                () => new SingleChannelRangeAnalyzer(
                    1, -1, 0.1, 10));
        }

        [Fact]
        public void Constructor_WithInvalidSampleRate_ThrowsException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new SingleChannelRangeAnalyzer(
                    -1, 1, 0.1, 0));
        }

        [Fact]
        public void Analyze_WithEmptyArray_DoesNotDetectEvents()
        {
            var analyzer = new SingleChannelRangeAnalyzer(
                -1, 1, 0.1, 10);

            int count = 0;

            analyzer.OutOfRangeDetected +=
                (s, e) => count++;

            analyzer.Analyze(new float[0], 10);

            Assert.Equal(0, count);
        }
    }
}
