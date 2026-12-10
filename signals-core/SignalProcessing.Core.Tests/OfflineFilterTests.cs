
using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class OfflineFilterTests
    {
        [Fact]
        public void Filter_ConstantSignal_ReturnsSameValues()
        {
            float[] data = { 5f, 5f, 5f, 5f, 5f };

            float[] result = OfflineFilter.Filter(data, 3);

            Assert.Equal(data, result);
        }

        [Fact]
        public void Filter_NormalSignal_ReturnsCorrectMovingAverage()
        {
            float[] data = { 1f, 2f, 3f, 4f, 5f };

            float[] expected =
            {
                4f / 3f,
                2f,
                3f,
                4f,
                14f / 3f
            };

            float[] result = OfflineFilter.Filter(data, 3);

            Assert.Equal(expected, result);
        }

        [Fact]
        public void Filter_ImpulseSignal_ReturnsCorrectValues()
        {
            float[] data = { 0f, 0f, 0f, 1f, 0f, 0f, 0f };

            float[] expected =
            {
                0f,
                0f,
                1f / 3f,
                1f / 3f,
                1f / 3f,
                0f,
                0f
            };

            float[] result = OfflineFilter.Filter(data, 3);

            Assert.Equal(expected, result);
        }

        [Fact]
        public void Filter_WindowSizeOne_ReturnsCopyOfInput()
        {
            float[] data = { 1f, 2f, 3f, 4f };

            float[] result = OfflineFilter.Filter(data, 1);

            Assert.Equal(data, result);
            Assert.NotSame(data, result);
        }

        [Fact]
        public void Filter_EmptyData_ReturnsEmptyArray()
        {
            float[] data = new float[0];

            float[] result = OfflineFilter.Filter(data, 3);

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public void Filter_NullData_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(
                () => OfflineFilter.Filter(null, 3));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-3)]
        [InlineData(2)]
        [InlineData(4)]
        public void Filter_InvalidWindow_ThrowsArgumentOutOfRangeException(
            int windowSize)
        {
            float[] data = { 1f, 2f, 3f, 4f, 5f };

            Assert.Throws<ArgumentOutOfRangeException>(
                "windowSize",
                () => OfflineFilter.Filter(data, windowSize));
        }

        [Fact]
        public void Filter_ResultHasSameLength()
        {
            float[] data = { 1f, 2f, 3f, 4f, 5f };

            float[] result = OfflineFilter.Filter(data, 3);

            Assert.Equal(data.Length, result.Length);
        }

        [Fact]
        public void Filter_UsesEdgeExtension()
        {
            float[] data = { 3f, 6f, 9f };

            float[] expected = { 4f, 6f, 8f };

            float[] result = OfflineFilter.Filter(data, 3);

            Assert.Equal(expected, result);
        }

        [Fact]
        public void Filter_DoesNotModifySourceArray()
        {
            float[] data = { 1f, 2f, 3f, 4f, 5f };
            float[] original = (float[])data.Clone();

            OfflineFilter.Filter(data, 3);

            Assert.Equal(original, data);
        }

        [Fact]
        public void Filter_NaNValue_ThrowsArgumentException()
        {
            float[] data = { 1f, float.NaN, 3f };

            Assert.Throws<ArgumentException>(
                () => OfflineFilter.Filter(data, 3));
        }

        [Fact]
        public void Filter_PositiveInfinity_ThrowsArgumentException()
        {
            float[] data = { 1f, float.PositiveInfinity, 3f };

            Assert.Throws<ArgumentException>(
                () => OfflineFilter.Filter(data, 3));
        }

        [Fact]
        public void Filter_NegativeInfinity_ThrowsArgumentException()
        {
            float[] data = { 1f, float.NegativeInfinity, 3f };

            Assert.Throws<ArgumentException>(
                () => OfflineFilter.Filter(data, 3));
        }
    }
}
