
using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Генерирует синусоидальный сигнал.
    /// </summary>
    public sealed class SineGenerator : ISignalGenerator
    {
        private readonly float _period;
        private readonly float _phase;
        private readonly float _amplitude;

        /// <summary>
        /// Создаёт генератор синусоидального сигнала.
        /// </summary>
        /// <param name="period">Период синусоиды в секундах.</param>
        /// <param name="phase">Фазовый сдвиг в секундах.</param>
        /// <param name="amplitude">Амплитуда сигнала.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Если период не является положительным конечным числом.
        /// </exception>
        public SineGenerator(float period, float phase, float amplitude)
        {
            if (period <= 0 ||
                float.IsNaN(period) ||
                float.IsInfinity(period))
            {
                throw new ArgumentOutOfRangeException(nameof(period));
            }

            _period = period;
            _phase = phase;
            _amplitude = amplitude;
        }

        /// <summary>
        /// Генерирует синусоидальный сигнал.
        /// </summary>
        /// <param name="sampling">Параметры дискретизации.</param>
        /// <returns>Сгенерированный сигнал.</returns>
        public SingleChannelSignal Generate(SamplingParameters sampling)
        {
            if (sampling == null)
                throw new ArgumentNullException(nameof(sampling));

            float[] data = new float[sampling.SampleCount];

            for (int i = 0; i < data.Length; i++)
            {
                float t = sampling.TimeAt(i);

                data[i] = _amplitude *
                    (float)Math.Sin(2.0 * Math.PI / _period * (t - _phase));
            }

            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
