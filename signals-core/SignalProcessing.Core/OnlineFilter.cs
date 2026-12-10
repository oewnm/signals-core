
using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Выполняет потоковую фильтрацию сигнала
    /// методом скользящего среднего.
    /// </summary>
    public class OnlineFilter
    {
        private readonly int _windowSize;
        private readonly CircularBuffer<float> _buffer;

        private double _sum;
        private bool _initialized;

        /// <summary>
        /// Создаёт онлайн-фильтр с заданным размером окна.
        /// </summary>
        /// <param name="windowSize">Положительный размер окна.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Если размер окна меньше или равен нулю.
        /// </exception>
        public OnlineFilter(int windowSize)
        {
            if (windowSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(windowSize));

            _windowSize = windowSize;
            _buffer = new CircularBuffer<float>(windowSize);

            _sum = 0;
            _initialized = false;
        }

        /// <summary>
        /// Фильтрует очередной фрагмент сигнала.
        /// Состояние фильтра сохраняется между вызовами.
        /// </summary>
        /// <param name="data">Фрагмент исходного сигнала.</param>
        /// <returns>Массив отфильтрованных значений.</returns>
        /// <exception cref="ArgumentNullException">
        /// Если входной массив равен null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Если сигнал содержит NaN или Infinity.
        /// </exception>
        public float[] Filter(float[] data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            foreach (float value in data)
            {
                if (float.IsNaN(value) || float.IsInfinity(value))
                {
                    throw new ArgumentException(
                        "Сигнал содержит некорректные значения.",
                        nameof(data));
                }
            }

            float[] result = new float[data.Length];

            if (data.Length == 0)
                return result;

            for (int i = 0; i < data.Length; i++)
            {
                float currentValue = data[i];

                // Инициализация окна первым отсчётом сигнала
                if (!_initialized)
                {
                    for (int j = 0; j < _windowSize - 1; j++)
                    {
                        _buffer.Add(currentValue);
                    }

                    _sum = (double)(_windowSize - 1) * currentValue;
                    _initialized = true;
                }

                // Если окно заполнено, удаляем самый старый отсчёт
                if (_buffer.Count == _windowSize)
                {
                    _sum -= _buffer[0];
                }

                // Добавляем новый отсчёт
                _buffer.Add(currentValue);
                _sum += currentValue;

                // Вычисляем скользящее среднее
                result[i] = (float)(_sum / _windowSize);
            }

            return result;
        }

        /// <summary>
        /// Сбрасывает состояние фильтра.
        /// Следующий вызов Filter начинает обработку нового сигнала.
        /// </summary>
        public void Reset()
        {
            _buffer.Clear();
            _sum = 0;
            _initialized = false;
        }
    }
}
