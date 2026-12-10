
using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class ResamplerTests
    {
        // Тест 34. Новая частота равна исходной.
        [Fact]
        public void Resample_SameFrequency_PreservesValues()
        {
            float[] data = { 1, 2, 3, 4, 5 };

            var signal = new SingleChannelSignal(data, 100);

            SingleChannelSignal result =
                Resampler.Resample(signal, 100);

            Assert.Equal(100, result.Frequency);
            Assert.Equal(data, result.Data);
        }

        // Тест 35. Увеличение частоты в два раза.
        [Fact]
        public void Resample_DoublesFrequency_InterpolatesValues()
        {
            var signal = new SingleChannelSignal(
                new float[] { 0, 2, 4, 8 },
                1);

            SingleChannelSignal result =
                Resampler.Resample(signal, 2);

            float[] expected = { 0, 1, 2, 3, 4, 6, 8 };

            Assert.Equal(2, result.Frequency);
            Assert.Equal(expected, result.Data);
        }

        // Тест 36. Уменьшение частоты в два раза.
        [Fact]
        public void Resample_HalvesFrequency_SelectsCorrectValues()
        {
            var signal = new SingleChannelSignal(
                new float[] { 0, 1, 2, 3, 4 },
                2);

            SingleChannelSignal result =
                Resampler.Resample(signal, 1);

            float[] expected = { 0, 2, 4 };

            Assert.Equal(1, result.Frequency);
            Assert.Equal(expected, result.Data);
        }

        // Тест 37. Не целое отношение частот.
        [Fact]
        public void Resample_NonIntegerFrequencyRatio_InterpolatesCorrectly()
        {
            var signal = new SingleChannelSignal(
                new float[] { 0, 3, 6, 9 },
                3);

            SingleChannelSignal result =
                Resampler.Resample(signal, 2);

            float[] expected = { 0, 4.5f, 9 };

            Assert.Equal(2, result.Frequency);
            Assert.Equal(expected, result.Data);
        }

        // Тест 38. Линейная функция сохраняется после интерполяции.
        [Fact]
        public void Resample_LinearSignal_PreservesLinearFunction()
        {
            const int sourceRate = 100;
            const int targetRate = 37;
            const int sourceLength = 100;

            float[] data = new float[sourceLength];

            for (int i = 0; i < sourceLength; i++)
            {
                double time = i / (double)sourceRate;
                data[i] = (float)(2 * time + 1);
            }

            var signal = new SingleChannelSignal(
                data,
                sourceRate);

            SingleChannelSignal result =
                Resampler.Resample(signal, targetRate);

            for (int j = 0; j < result.Data.Length; j++)
            {
                double time = j / (double)targetRate;
                double expected = 2 * time + 1;

                Assert.InRange(
                    Math.Abs(result.Data[j] - expected),
                    0,
                    1e-4);
            }
        }

        // Тест 39. Сигнал из одного отсчёта.
        [Fact]
        public void Resample_SingleSample_PreservesValue()
        {
            var signal = new SingleChannelSignal(
                new float[] { 42 },
                100);

            SingleChannelSignal result =
                Resampler.Resample(signal, 200);

            Assert.Equal(200, result.Frequency);
            Assert.Equal(new float[] { 42 }, result.Data);
        }

        // Тест 39. Пустой сигнал.
        [Fact]
        public void Resample_EmptySignal_ReturnsEmptySignal()
        {
            var signal = new SingleChannelSignal(
                new float[0],
                100);

            SingleChannelSignal result =
                Resampler.Resample(signal, 200);

            Assert.Equal(200, result.Frequency);
            Assert.Empty(result.Data);
        }

        // Тест 40. Нулевая и отрицательная частоты.
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Resample_InvalidFrequency_ThrowsArgumentOutOfRangeException(
            float newFrequency)
        {
            var signal = new SingleChannelSignal(
                new float[] { 1, 2, 3 },
                100);

            Assert.Throws<ArgumentOutOfRangeException>(
                "newFrequency",
                () => Resampler.Resample(signal, newFrequency));
        }

        // Тест 40. Отсутствие исходного сигнала.
        [Fact]
        public void Resample_NullSignal_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(
                "signal",
                () => Resampler.Resample(null, 100));
        }
    }
}
