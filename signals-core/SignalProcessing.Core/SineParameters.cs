
namespace SignalProcessing.Core
{
    /// <summary>
    /// Параметры синусоидального сигнала.
    /// </summary>
    public sealed class SineParameters : GeneratorParameters
    {
        /// <summary>
        /// Период синусоиды в секундах.
        /// </summary>
        public float Period { get; set; }

        /// <summary>
        /// Фазовый сдвиг в секундах.
        /// </summary>
        public float Phase { get; set; }

        /// <summary>
        /// Амплитуда сигнала.
        /// </summary>
        public float Amplitude { get; set; }
    }
}
