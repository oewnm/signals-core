using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Подсчитывает маркеры пересечения вверх и вниз.
    /// </summary>
    public sealed class MarkerDirectionCounter
    {
        /// <summary>
        /// Получает количество пересечений вверх.
        /// </summary>
        public int UpCount { get; private set; }

        /// <summary>
        /// Получает количество пересечений вниз.
        /// </summary>
        public int DownCount { get; private set; }

        /// <summary>
        /// Обрабатывает событие обнаружения маркера.
        /// </summary>
        public void OnMarkerDetected(
            object sender,
            MarkerDetectedEventArgs e)
        {
            if (e == null)
                throw new ArgumentNullException(nameof(e));

            switch (e.Marker.Direction)
            {
                case CrossingDirection.Up:
                    UpCount++;
                    break;

                case CrossingDirection.Down:
                    DownCount++;
                    break;

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(e),
                        "Неизвестное направление маркера.");
            }
        }

        /// <summary>
        /// Сбрасывает оба счётчика.
        /// </summary>
        public void Reset()
        {
            UpCount = 0;
            DownCount = 0;
        }
    }
}
