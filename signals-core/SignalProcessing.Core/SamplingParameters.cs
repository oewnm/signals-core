
using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Содержит общие параметры дискретизации сигнала.
    /// </summary>
    public sealed class SamplingParameters
    {
        /// <summary>
        /// Частота квантования сигнала в герцах.
        /// </summary>
        public float SamplingRate { get; }

        /// <summary>
        /// Длительность сигнала в секундах.
        /// </summary>
        public float Duration { get; }

        /// <summary>
        /// Количество отсчётов сигнала.
        /// </summary>
        public int SampleCount { get; }

        /// <summary>
        /// Создаёт параметры дискретизации.
        /// </summary>
        /// <param name="samplingRate">Частота квантования, Гц.</param>
        /// <param name="duration">Длительность сигнала, с.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Если частота или длительность неположительны
        /// либо не являются конечными числами.
        /// </exception>
        public SamplingParameters(float samplingRate, float duration)
        {
            if (samplingRate <= 0 ||
                float.IsNaN(samplingRate) ||
                float.IsInfinity(samplingRate))
            {
                throw new ArgumentOutOfRangeException(nameof(samplingRate));
            }

            if (duration <= 0 ||
                float.IsNaN(duration) ||
                float.IsInfinity(duration))
            {
                throw new ArgumentOutOfRangeException(nameof(duration));
            }

            double count = (double)samplingRate * duration;

            if (count > int.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(duration));

            SamplingRate = samplingRate;
            Duration = duration;
            SampleCount = (int)count;
        }

        /// <summary>
        /// Возвращает время отсчёта по его индексу.
        /// </summary>
        /// <param name="index">Индекс отсчёта, начиная с нуля.</param>
        /// <returns>Время отсчёта в секундах.</returns>
        public float TimeAt(int index)
        {
            if (index < 0 || index >= SampleCount)
                throw new ArgumentOutOfRangeException(nameof(index));

            return index / SamplingRate;
        }
    }
}
