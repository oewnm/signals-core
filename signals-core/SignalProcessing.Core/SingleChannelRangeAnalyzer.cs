
using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Анализирует выход сигнала за допустимый диапазон.
    /// </summary>
    public class SingleChannelRangeAnalyzer
    {
        private readonly double _minValue;
        private readonly double _maxValue;
        private readonly int _minDurationSamples;

        public event EventHandler<OutOfRangeEventArgs> OutOfRangeDetected;

        public SingleChannelRangeAnalyzer(
            double minValue,
            double maxValue,
            double minDurationSeconds,
            int sampleRate)
        {
            if (double.IsNaN(minValue) || double.IsInfinity(minValue) ||
                double.IsNaN(maxValue) || double.IsInfinity(maxValue) ||
                minValue >= maxValue)
                throw new ArgumentException("Некорректные границы диапазона.");

            if (double.IsNaN(minDurationSeconds) ||
                double.IsInfinity(minDurationSeconds) ||
                minDurationSeconds < 0)
                throw new ArgumentOutOfRangeException(nameof(minDurationSeconds));

            if (sampleRate <= 0)
                throw new ArgumentOutOfRangeException(nameof(sampleRate));

            double samples = Math.Ceiling(minDurationSeconds * sampleRate);

            if (double.IsInfinity(samples) || samples > int.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(minDurationSeconds));

            _minValue = minValue;
            _maxValue = maxValue;
            _minDurationSamples = Math.Max(1, (int)samples);
        }

        public void Analyze(float[] data, double sampleRate)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (double.IsNaN(sampleRate) ||
                double.IsInfinity(sampleRate) ||
                sampleRate <= 0)
                throw new ArgumentOutOfRangeException(nameof(sampleRate));

            int startIndex = -1;

            for (int i = 0; i <= data.Length; i++)
            {
                if (i < data.Length &&
                    (float.IsNaN(data[i]) || float.IsInfinity(data[i])))
                {
                    throw new ArgumentException(
                        "Сигнал содержит некорректные значения.");
                }

                bool outside = i < data.Length &&
                    (data[i] < _minValue || data[i] > _maxValue);

                if (outside && startIndex < 0)
                {
                    startIndex = i;
                }
                else if (!outside && startIndex >= 0)
                {
                    int endIndex = i - 1;
                    int length = endIndex - startIndex + 1;

                    if (length >= _minDurationSamples)
                    {
                        OutOfRangeDetected?.Invoke(
                            this,
                            new OutOfRangeEventArgs(
                                startIndex,
                                endIndex,
                                startIndex / sampleRate,
                                (endIndex + 1) / sampleRate));
                    }

                    startIndex = -1;
                }
            }
        }
    }
}
