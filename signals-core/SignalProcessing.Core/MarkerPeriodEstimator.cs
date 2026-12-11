using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Вычисляет средний период между последовательными
    /// пересечениями порога вверх.
    /// </summary>
    public sealed class MarkerPeriodEstimator
    {
        private float? _previousUpTime;
        private float _totalPeriod;
        private int _periodCount;

        /// <summary>
        /// Средний период между пересечениями вверх, в секундах.
        /// Возвращает null, если найдено меньше двух пересечений.
        /// </summary>
        public float? AveragePeriod
        {
            get
            {
                if (_periodCount == 0)
                    return null;

                return _totalPeriod / _periodCount;
            }
        }

        /// <summary>
        /// Обрабатывает событие обнаружения маркера.
        /// </summary>
        public void OnMarkerDetected(
            object sender,
            MarkerDetectedEventArgs e)
        {
            if (e == null)
                throw new ArgumentNullException(nameof(e));

            if (e.Marker.Direction != CrossingDirection.Up)
                return;

            if (_previousUpTime.HasValue)
            {
                _totalPeriod += e.Time - _previousUpTime.Value;
                _periodCount++;
            }

            _previousUpTime = e.Time;
        }

        /// <summary>
        /// Сбрасывает накопленные данные.
        /// </summary>
        public void Reset()
        {
            _previousUpTime = null;
            _totalPeriod = 0;
            _periodCount = 0;
        }
    }
}
