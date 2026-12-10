
using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Выполняет офлайн-фильтрацию сигнала
    /// методом скользящего среднего.
    /// </summary>
    public static class OfflineFilter
    {
        /// <summary>
        /// Фильтрует сигнал методом скользящего среднего.
        /// За пределами сигнала используются крайние значения.
        /// </summary>
        /// <param name="data">Исходный сигнал.</param>
        /// <param name="windowSize">Положительный нечётный размер окна.</param>
        /// <returns>Новый массив отфильтрованных значений.</returns>
        /// <exception cref="ArgumentNullException">
        /// Если исходный массив равен null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Если размер окна неположительный или чётный.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Если сигнал содержит NaN или Infinity.
        /// </exception>
        public static float[] Filter(float[] data, int windowSize)
        {
            // Проверка входного массива
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            // Проверка размера окна
            if (windowSize <= 0 || windowSize % 2 == 0)
                throw new ArgumentOutOfRangeException(nameof(windowSize));

            // Пустой массив возвращает пустой результат
            if (data.Length == 0)
                return new float[0];

            // Проверка значений сигнала
            foreach (float value in data)
            {
                if (float.IsNaN(value) || float.IsInfinity(value))
                {
                    throw new ArgumentException(
                        "Сигнал содержит некорректные значения.",
                        nameof(data));
                }
            }

            int m = (windowSize - 1) / 2;
            int n = data.Length;

            // Вычисление размера расширенного массива
            long extendedLength = (long)n + 2L * m;

            if (extendedLength > int.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(windowSize));

            float[] extended = new float[(int)extendedLength];

            // Продление сигнала первым и последним значениями
            for (int i = 0; i < m; i++)
            {
                extended[i] = data[0];
                extended[n + m + i] = data[n - 1];
            }

            // Копирование исходного сигнала
            Array.Copy(data, 0, extended, m, n);

            float[] result = new float[n];

            // Вычисление скользящего среднего
            for (int i = 0; i < n; i++)
            {
                double sum = 0;

                for (int j = -m; j <= m; j++)
                {
                    sum += extended[i + m + j];
                }

                result[i] = (float)(sum / windowSize);
            }

            return result;
        }
    }
}
