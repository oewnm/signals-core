using System;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Записывает одноканальный сигнал в текстовый файл.
    /// </summary>
    public static class SingleChannelSignalWriter
    {
        /// <summary>
        /// Сохраняет сигнал в файл.
        /// Первая строка содержит частоту, остальные — значения сигнала.
        /// </summary>
        public static void Write(
            SingleChannelSignal signal,
            string filePath)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));

            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException(
                    "Не указан путь к файлу.", nameof(filePath));

            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine(
                    signal.Frequency.ToString(
                        "R", CultureInfo.InvariantCulture));

                foreach (float value in signal.Data)
                {
                    writer.WriteLine(
                        value.ToString(
                            "R", CultureInfo.InvariantCulture));
                }
            }
        }
    }
}
