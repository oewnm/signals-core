
namespace SignalProcessing.Core
{
    /// <summary>
    /// Генерирует линейный сигнал.
    /// </summary>
    public sealed class LineGenerator : ISignalGenerator
    {
        private readonly float _k;
        private readonly float _b;

        /// <summary>
        /// Создаёт генератор линейного сигнала.
        /// </summary>
        /// <param name="k">Угловой коэффициент прямой.</param>
        /// <param name="b">Свободный член.</param>
        public LineGenerator(float k, float b)
        {
            _k = k;
            _b = b;
        }

        /// <summary>
        /// Генерирует линейный сигнал по формуле y = k * t + b.
        /// </summary>
        /// <param name="sampling">Параметры дискретизации.</param>
        /// <returns>Сгенерированный сигнал.</returns>
        public SingleChannelSignal Generate(SamplingParameters sampling)
        {
            if (sampling == null)
                throw new System.ArgumentNullException(nameof(sampling));

            float[] data = new float[sampling.SampleCount];

            for (int i = 0; i < data.Length; i++)
            {
                float t = sampling.TimeAt(i);
                data[i] = _k * t + _b;
            }

            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
