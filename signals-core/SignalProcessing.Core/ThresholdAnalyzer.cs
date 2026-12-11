using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Выполняет поиск пересечений сигнала с заданным порогом.
    /// </summary>
    public sealed class ThresholdAnalyzer
    {
        /// <summary>
        /// Возникает при обнаружении пересечения порога.
        /// </summary>
        public event EventHandler<MarkerDetectedEventArgs> MarkerDetected;

        /// <summary>
        /// Находит пересечения сигнала с заданным порогом.
        /// </summary>
        /// <param name="signal">Анализируемый сигнал.</param>
        /// <param name="threshold">Значение порога.</param>
        /// <returns>Результат анализа с найденными маркерами.</returns>
        /// <exception cref="ArgumentNullException">
        /// Если сигнал равен null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Если порог не является конечным числом.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Если сигнал содержит NaN или бесконечность.
        /// </exception>
        public SignalAnalysisResult Analyze(
            SingleChannelSignal signal,
            float threshold)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));

            if (float.IsNaN(threshold) || float.IsInfinity(threshold))
                throw new ArgumentOutOfRangeException(nameof(threshold));

            for (int i = 0; i < signal.Data.Length; i++)
            {
                if (float.IsNaN(signal.Data[i]) ||
                    float.IsInfinity(signal.Data[i]))
                {
                    throw new ArgumentException(
                        "Сигнал содержит NaN или бесконечность.",
                        nameof(signal));
                }
            }

            var markers = new System.Collections.Generic.List<SignalMarker>();

            for (int i = 1; i < signal.Data.Length; i++)
            {
                CrossingDirection? direction = null;

                if (signal.Data[i - 1] < threshold &&
                    signal.Data[i] >= threshold)
                {
                    direction = CrossingDirection.Up;
                }
                else if (signal.Data[i - 1] >= threshold &&
                         signal.Data[i] < threshold)
                {
                    direction = CrossingDirection.Down;
                }

                if (direction.HasValue)
                {
                    var marker = new SignalMarker(i, direction.Value);
                    markers.Add(marker);

                    MarkerDetected?.Invoke(
                        this,
                        new MarkerDetectedEventArgs(signal, marker));
                }
            }

            return new SignalAnalysisResult(signal, markers);
        }
    }
}
