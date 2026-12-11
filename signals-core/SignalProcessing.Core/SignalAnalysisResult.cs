using System;
using System.Collections.Generic;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Результат анализа сигнала, содержащий исходный сигнал и найденные маркеры.
    /// </summary>
    public sealed class SignalAnalysisResult
    {
        /// <summary>
        /// Сигнал, по которому выполнен анализ.
        /// </summary>
        public SingleChannelSignal Signal { get; }

        /// <summary>
        /// Неизменяемый список найденных маркеров.
        /// </summary>
        public IReadOnlyList<SignalMarker> Markers { get; }

        /// <summary>
        /// Создаёт результат анализа сигнала.
        /// </summary>
        /// <param name="signal">Исходный сигнал.</param>
        /// <param name="markers">Коллекция найденных маркеров.</param>
        /// <exception cref="ArgumentNullException">
        /// Если сигнал, коллекция или один из маркеров равен null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Если индекс маркера выходит за границы данных сигнала.
        /// </exception>
        public SignalAnalysisResult(
            SingleChannelSignal signal,
            IEnumerable<SignalMarker> markers)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));

            if (markers == null)
                throw new ArgumentNullException(nameof(markers));

            var markerList = new List<SignalMarker>(markers);

            foreach (var marker in markerList)
            {
                if (marker == null)
                    throw new ArgumentNullException(nameof(markers));

                if (marker.SampleIndex >= signal.Data.Length)
                    throw new ArgumentOutOfRangeException(nameof(markers));
            }

            Signal = signal;
            Markers = markerList.AsReadOnly();
        }
    }
}
