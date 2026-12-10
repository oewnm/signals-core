
namespace SignalProcessing.Core
{
    /// <summary>
    /// Определяет общий интерфейс генератора одноканального сигнала.
    /// </summary>
    public interface ISignalGenerator
    {
        /// <summary>
        /// Генерирует сигнал с заданными параметрами дискретизации.
        /// </summary>
        /// <param name="sampling">
        /// Частота квантования в герцах и длительность в секундах.
        /// </param>
        /// <returns>Сгенерированный одноканальный сигнал.</returns>
        SingleChannelSignal Generate(SamplingParameters sampling);
    }
}
