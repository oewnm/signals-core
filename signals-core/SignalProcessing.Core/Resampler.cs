
using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Выполняет изменение частоты дискретизации сигнала
    /// методом линейной интерполяции.
    /// </summary>
    public static class Resampler
    {
        /// <summary>
        /// Пересчитывает сигнал на новую частоту дискретизации.
        /// </summary>
        /// <param name="signal">Исходный сигнал.</param>
        /// <param name="newFrequency">Новая частота дискретизации.</param>
        /// <returns>Новый сигнал с изменённой частотой.</returns>
        /// <exception cref="ArgumentNullException">
        /// Если исходный сигнал равен null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Если новая частота неположительная или некорректная.
        /// </exception>
        public static SingleChannelSignal Resample(
            SingleChannelSignal signal,
            float newFrequency)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));

            if (newFrequency <= 0 ||
                float.IsNaN(newFrequency) ||
                float.IsInfinity(newFrequency))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(newFrequency));
            }

            float[] source = signal.Data;
            int sourceLength = source.Length;

            // Пустой сигнал остаётся пустым.
            if (sourceLength == 0)
            {
                return new SingleChannelSignal(
                    new float[0],
                    newFrequency);
            }

            // Сигнал из одного отсчёта не изменяет количество отсчётов.
            if (sourceLength == 1)
            {
                return new SingleChannelSignal(
                    new float[] { source[0] },
                    newFrequency);
            }

            double sourceFrequency = signal.Frequency;

            // Вычисляем количество отсчётов результата.
            double calculatedLength =
                Math.Floor(
                    (sourceLength - 1) *
                    (double)newFrequency /
                    sourceFrequency + 1e-6) + 1;

            if (calculatedLength > int.MaxValue)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(newFrequency),
                    "Слишком большое количество отсчётов.");
            }

            int resultLength = (int)calculatedLength;

            float[] result = new float[resultLength];

            // Линейная интерполяция.
            for (int j = 0; j < resultLength; j++)
            {
                // Позиция нового отсчёта в исходном сигнале.
                double position =
                    j * sourceFrequency / newFrequency;

                int k = (int)Math.Floor(position);

                // Последний отсчёт не требует интерполяции.
                if (k >= sourceLength - 1)
                {
                    result[j] = source[sourceLength - 1];
                    continue;
                }

                // Дробная часть позиции.
                double alpha = position - k;

                // Интерполяция между соседними отсчётами.
                double value =
                    source[k] +
                    alpha * (source[k + 1] - source[k]);

                result[j] = (float)value;
            }

            return new SingleChannelSignal(
                result,
                newFrequency);
        }
    }
}
