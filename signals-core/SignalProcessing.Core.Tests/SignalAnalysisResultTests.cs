using System;
using System.Collections.Generic;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SignalAnalysisResultTests
    {
        [Fact]
        public void Constructor_WithNullSignal_ThrowsArgumentNullException()
        {
            var exception = Assert.Throws<ArgumentNullException>(
                () => new SignalAnalysisResult(
                    null,
                    new List<SignalMarker>()));

            Assert.Equal("signal", exception.ParamName);
        }

        [Fact]
        public void Constructor_WithNullMarkers_ThrowsArgumentNullException()
        {
            var signal = new SingleChannelSignal(
                new float[] { 1, 2, 3 }, 10);

            var exception = Assert.Throws<ArgumentNullException>(
                () => new SignalAnalysisResult(signal, null));

            Assert.Equal("markers", exception.ParamName);
        }

        [Fact]
        public void Constructor_WithNullMarker_ThrowsArgumentNullException()
        {
            var signal = new SingleChannelSignal(
                new float[] { 1, 2, 3 }, 10);

            var markers = new List<SignalMarker> { null };

            var exception = Assert.Throws<ArgumentNullException>(
                () => new SignalAnalysisResult(signal, markers));

            Assert.Equal("markers", exception.ParamName);
        }

        [Fact]
        public void Constructor_WithMarkerOutsideSignal_ThrowsArgumentOutOfRangeException()
        {
            var signal = new SingleChannelSignal(
                new float[] { 1, 2, 3 }, 10);

            var markers = new List<SignalMarker>
            {
                new SignalMarker(3, CrossingDirection.Up)
            };

            var exception = Assert.Throws<ArgumentOutOfRangeException>(
                () => new SignalAnalysisResult(signal, markers));

            Assert.Equal("markers", exception.ParamName);
        }

        [Fact]
        public void Constructor_CopiesMarkersAndReturnsReadOnlyCollection()
        {
            var signal = new SingleChannelSignal(
                new float[] { 1, 2, 3 }, 10);

            var originalMarkers = new List<SignalMarker>
            {
                new SignalMarker(1, CrossingDirection.Up)
            };

            var result = new SignalAnalysisResult(signal, originalMarkers);

            originalMarkers.Add(
                new SignalMarker(2, CrossingDirection.Down));

            Assert.Single(result.Markers);
            Assert.IsNotType<List<SignalMarker>>(result.Markers);
            Assert.Same(signal, result.Signal);
        }
    }
}
