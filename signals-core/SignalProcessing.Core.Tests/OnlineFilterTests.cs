
using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class OnlineFilterTests
    {
        // Тест 10. Проверка фильтрации одного фрагмента
        [Fact]
        public void Filter_CalculatesMovingAverage()
        {
            var filter = new OnlineFilter(3);
            float[] data = { 1, 2, 3, 4, 5 };

            float[] expected =
            {
                1f,
                4f / 3f,
                2f,
                3f,
                4f
            };

            float[] actual = filter.Filter(data);

            Assert.Equal(expected, actual);
        }

        // Тест 11. Проверка сохранения состояния между вызовами
        [Fact]
        public void Filter_PreservesStateBetweenCalls()
        {
            var filter = new OnlineFilter(3);

            float[] firstPart = { 1, 2 };
            float[] secondPart = { 3, 4, 5 };

            float[] firstResult = filter.Filter(firstPart);
            float[] secondResult = filter.Filter(secondPart);

            float[] actual = new float[firstResult.Length + secondResult.Length];

            Array.Copy(firstResult, 0, actual, 0, firstResult.Length);
            Array.Copy(secondResult, 0, actual, firstResult.Length, secondResult.Length);

            float[] expected =
            {
                1f,
                4f / 3f,
                2f,
                3f,
                4f
            };

            Assert.Equal(expected, actual);
        }

        // Тест 12. Результат не зависит от размера фрагментов
        [Theory]
        [InlineData(1)]
        [InlineData(7)]
        [InlineData(100)]
        public void Filter_ResultDoesNotDependOnFragmentSize(int fragmentSize)
        {
            const int signalLength = 1000;

            Random random = new Random(42);
            float[] data = new float[signalLength];

            for (int i = 0; i < data.Length; i++)
                data[i] = (float)(random.NextDouble() * 20 - 10);

            var wholeFilter = new OnlineFilter(7);
            float[] expected = wholeFilter.Filter(data);

            var fragmentFilter = new OnlineFilter(7);
            float[] actual = new float[data.Length];

            int position = 0;

            while (position < data.Length)
            {
                int count = Math.Min(fragmentSize, data.Length - position);

                float[] fragment = new float[count];
                Array.Copy(data, position, fragment, 0, count);

                float[] filteredFragment = fragmentFilter.Filter(fragment);

                Array.Copy(
                    filteredFragment,
                    0,
                    actual,
                    position,
                    count);

                position += count;
            }

            Assert.Equal(expected, actual);
        }

        // Тест 13. Связь онлайн- и офлайн-фильтров
        [Fact]
        public void Filter_MatchesOfflineFilterWithDelay()
        {
            Random random = new Random(42);
            float[] data = new float[1000];

            for (int i = 0; i < data.Length; i++)
                data[i] = (float)(random.NextDouble() * 20 - 10);

            float[] online = new OnlineFilter(7).Filter(data);
            float[] offline = OfflineFilter.Filter(data, 7);

            for (int i = 3; i < data.Length; i++)
            {
                Assert.Equal(offline[i - 3], online[i], 5);
            }
        }

        // Тест 14. Проверка неправильного размера окна
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_InvalidWindow_ThrowsArgumentOutOfRangeException(
            int windowSize)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                "windowSize",
                () => new OnlineFilter(windowSize));
        }

        // Дополнительная проверка положительного размера окна
        [Fact]
        public void Constructor_WithPositiveWindow_CreatesFilter()
        {
            var filter = new OnlineFilter(3);

            Assert.NotNull(filter);
        }

        // Проверка окна размером 1
        [Fact]
        public void Filter_WindowSizeOne_ReturnsOriginalValues()
        {
            var filter = new OnlineFilter(1);
            float[] data = { 1, 2, 3, 4, 5 };

            float[] result = filter.Filter(data);

            Assert.Equal(data, result);
        }

        // Проверка пустого массива
        [Fact]
        public void Filter_WithEmptyArray_ReturnsEmptyArray()
        {
            var filter = new OnlineFilter(3);

            float[] result = filter.Filter(new float[0]);

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        // Проверка null
        [Fact]
        public void Filter_WithNullData_ThrowsException()
        {
            var filter = new OnlineFilter(3);

            Assert.Throws<ArgumentNullException>(
                () => filter.Filter(null));
        }

        // Проверка некорректных значений
        [Fact]
        public void Filter_WithInvalidValues_ThrowsException()
        {
            var filter = new OnlineFilter(3);

            float[] data = { 1, float.NaN, 3 };

            Assert.Throws<ArgumentException>(
                () => filter.Filter(data));
        }

        // Проверка сброса состояния
        [Fact]
        public void Reset_ClearsFilterBuffer()
        {
            var filter = new OnlineFilter(3);

            filter.Filter(new float[] { 10, 20, 30 });

            filter.Reset();

            float[] result = filter.Filter(
                new float[] { 1, 2, 3 });

            float[] expected =
            {
                1f,
                4f / 3f,
                2f
            };

            Assert.Equal(expected, result);
        }
    }
}
