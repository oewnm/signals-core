using System;

namespace SignalProcessing.Core
{

    /// <summary>
    /// Направление пересечения сигналом заданного порога.
    /// </summary>
    public enum CrossingDirection
    {
        /// <summary>Переход из области ниже порога в верхнюю область.</summary>
        Up,

        /// <summary>Переход из верхней области в область ниже порога.</summary>
        Down
    }

    /// <summary>
    /// Маркер, обозначающий пересечение порога конкретным отсчётом сигнала.
    /// </summary>
    public sealed class SignalMarker
    {
        /// <summary>Индекс отсчёта сигнала, начиная с нуля.</summary>
        public int SampleIndex { get; }

        /// <summary>Направление пересечения.</summary>
        public CrossingDirection Direction { get; }

        /// <summary>
        /// Создаёт маркер пересечения.
        /// </summary>
        /// <param name="sampleIndex">Индекс отсчёта, начиная с нуля.</param>
        /// <param name="direction">Направление пересечения.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Индекс отрицательный или направление не определено.
        /// </exception>
        public SignalMarker(int sampleIndex, CrossingDirection direction)
        {
            if (sampleIndex < 0)
                throw new ArgumentOutOfRangeException(nameof(sampleIndex));

            if (!Enum.IsDefined(typeof(CrossingDirection), direction))
                throw new ArgumentOutOfRangeException(nameof(direction));

            SampleIndex = sampleIndex;
            Direction = direction;
        }
    }
}
