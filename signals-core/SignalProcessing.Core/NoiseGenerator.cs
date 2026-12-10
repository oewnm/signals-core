
using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Генерирует сигнал белого шума.
    /// </summary>
    public sealed class NoiseGenerator : ISignalGenerator
    {
        private readonly float _range;
        private readonly Func<Random> _randomFactory;

        /// <summary>
        /// Создаёт генератор белого шума.
        /// </summary>
        /// <param name="range">Размах шума.</param>
        /// <param name="randomFactory">
        /// Функция создания генератора случайных чисел.
        /// Если null, используется Random по умолчанию.
        /// </param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Если размах отрицательный или некорректный.
        /// </exception>
        public NoiseGenerator(
            float range,
            Func<Random> randomFactory = null)
        {
            if (range < 0 ||
                float.IsNaN(range) ||
                float.IsInfinity(range))
            {
                throw new ArgumentOutOfRangeException(nameof(range));
            }

            _range = range;
            _randomFactory = randomFactory ?? (() => new Random());
        }

        /// <summary>
        /// Генерирует белый шум со значениями от -range до range.
        /// </summary>
        /// <param name="sampling">Параметры дискретизации.</param>
        /// <returns>Сгенерированный сигнал.</returns>
        public SingleChannelSignal Generate(SamplingParameters sampling)
        {
            if (sampling == null)
                throw new ArgumentNullException(nameof(sampling));

            Random random = _randomFactory();

            if (random == null)
                throw new InvalidOperationException(
                    "Фабрика случайных чисел вернула null.");

            float[] data = new float[sampling.SampleCount];

            for (int i = 0; i < data.Length; i++)
            {
                data[i] = (float)(
                    (random.NextDouble() * 2.0 - 1.0) * _range);
            }

            return new SingleChannelSignal(
                data,
                sampling.SamplingRate);
        }
    }
}
