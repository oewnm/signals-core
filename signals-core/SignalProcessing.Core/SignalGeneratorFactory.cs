using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Фабрика для создания генераторов сигналов.
    /// </summary>
    public static class SignalGeneratorFactory
    {
        /// <summary>
        /// Создаёт генератор в зависимости от типа параметров.
        /// </summary>
        /// <param name="parameters">Параметры генератора сигнала.</param>
        /// <returns>Объект соответствующего генератора.</returns>
        /// <exception cref="ArgumentNullException">
        /// Если параметры не переданы.
        /// </exception>
        /// <exception cref="NotSupportedException">
        /// Если тип параметров не поддерживается.
        /// </exception>
        public static ISignalGenerator Create(
            GeneratorParameters parameters)
        {
            if (parameters == null)
                throw new ArgumentNullException(nameof(parameters));

            switch (parameters)
            {
                case SineParameters sine:
                    return new SineGenerator(
                        sine.Period,
                        sine.Phase,
                        sine.Amplitude);

                case LineParameters line:
                    return new LineGenerator(
                        line.K,
                        line.B);

                case NoiseParameters noise:
                    return new NoiseGenerator(
                        noise.Range,
                        () => new Random());

                default:
                    throw new NotSupportedException(
                        $"Тип параметров {parameters.GetType().Name} не поддерживается.");
            }
        }
    }
}
