using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Подсчитывает количество обнаруженных маркеров сигнала.
    /// </summary>
    public sealed class MarkerCounter
    {
        /// <summary>
        /// Получает количество обнаруженных маркеров.
        /// </summary>
        public int Count { get; private set; }

        /// <summary>
        /// Обрабатывает событие обнаружения маркера.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные обнаруженного маркера.</param>
        public void OnMarkerDetected(
            object sender,
            MarkerDetectedEventArgs e)
        {
            if (e == null)
                throw new ArgumentNullException(nameof(e));

            Count++;
        }

        /// <summary>
        /// Сбрасывает счётчик обнаруженных маркеров.
        /// </summary>
        public void Reset()
        {
            Count = 0;
        }
    }
}
