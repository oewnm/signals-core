
namespace SignalProcessing.Core
{
    /// <summary>
    /// Параметры генерации белого шума.
    /// </summary>
    public sealed class NoiseParameters : GeneratorParameters
    {
        /// <summary>
        /// Размах белого шума.
        /// </summary>
        public float Range { get; set; }
    }
}
