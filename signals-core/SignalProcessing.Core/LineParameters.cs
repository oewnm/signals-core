
namespace SignalProcessing.Core
{
    /// <summary>
    /// Параметры генерации линейного сигнала.
    /// </summary>
    public sealed class LineParameters : GeneratorParameters
    {
        /// <summary>
        /// Угловой коэффициент прямой.
        /// </summary>
        public float K { get; set; }

        /// <summary>
        /// Свободный член прямой.
        /// </summary>
        public float B { get; set; }
    }
}
