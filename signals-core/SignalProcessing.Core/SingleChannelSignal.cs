using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Представляет одноканальный сигнал с заданной частотой дискретизации.
    /// </summary>
    public class SingleChannelSignal
    {
        /// <summary>
        /// Значения сигнала.
        /// </summary>
        public float[] Data { get; }

        /// <summary>
        /// Частота квантования сигнала в герцах.
        /// </summary>
        public float Frequency { get; }

        /// <summary>
        /// Создаёт одноканальный сигнал.
        /// </summary>
        /// <param name="data">Массив отсчётов сигнала.</param>
        /// <param name="frequency">Частота квантования в герцах.</param>
        /// <exception cref="ArgumentNullException">
        /// Возникает, если массив отсчётов равен null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Возникает, если частота не является положительным конечным числом.
        /// </exception>
        public SingleChannelSignal(float[] data, float frequency)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (frequency <= 0 ||
                float.IsNaN(frequency) ||
                float.IsInfinity(frequency))
            {
                throw new ArgumentOutOfRangeException(nameof(frequency));
            }

            Data = (float[])data.Clone();
            Frequency = frequency;
        }
    }
}
