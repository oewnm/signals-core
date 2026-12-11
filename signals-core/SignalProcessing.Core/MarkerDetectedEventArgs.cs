using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Содержит данные о найденном пересечении порога сигналом.
    /// </summary>
    public sealed class MarkerDetectedEventArgs : EventArgs
    {
        /// <summary>Исходный сигнал.</summary>
        public SingleChannelSignal Signal { get; }

        /// <summary>Маркер пересечения.</summary>
        public SignalMarker Marker { get; }

        /// <summary>Время отсчёта от начала сигнала, в секундах.</summary>
        public float Time { get; }

        /// <summary>Значение сигнала в точке пересечения.</summary>
        public float Value { get; }

        /// <summary>
        /// Создаёт данные события обнаружения маркера.
        /// </summary>
        /// <param name="signal">Исходный сигнал.</param>
        /// <param name="marker">Маркер пересечения.</param>
        /// <exception cref="ArgumentNullException">
        /// Если сигнал или маркер равен null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Если индекс маркера выходит за границы данных сигнала.
        /// </exception>
        public MarkerDetectedEventArgs(
            SingleChannelSignal signal,
            SignalMarker marker)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));

            if (marker == null)
                throw new ArgumentNullException(nameof(marker));

            if (marker.SampleIndex >= signal.Data.Length)
                throw new ArgumentOutOfRangeException(nameof(marker));

            Signal = signal;
            Marker = marker;
            Time = (float)marker.SampleIndex / signal.Frequency;
            Value = signal.Data[marker.SampleIndex];
        }
    }
}
