using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Читает одноканальный сигнал из текстового файла.
    /// </summary>
    public static class SingleChannelSignalReader
    {
        /// <summary>
        /// Загружает сигнал из файла.
        /// Первая строка содержит частоту, остальные — значения сигнала.
        /// </summary>
        public static SingleChannelSignal Read(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Не указан путь к файлу.", nameof(filePath));

            string[] lines = File.ReadAllLines(filePath);

            if (lines.Length == 0)
                throw new InvalidDataException("Файл пуст.");

            float frequency;

            if (!float.TryParse(
                lines[0],
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out frequency) ||
                frequency <= 0 ||
                float.IsNaN(frequency) ||
                float.IsInfinity(frequency))
            {
                throw new InvalidDataException(
                    "Некорректная частота в строке 1.");
            }

            List<float> values = new List<float>();

            for (int i = 1; i < lines.Length; i++)
            {
                float value;

                if (!float.TryParse(
                    lines[i],
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out value) ||
                    float.IsNaN(value) ||
                    float.IsInfinity(value))
                {
                    throw new InvalidDataException(
                        "Некорректное значение в строке " + (i + 1) + ".");
                }

                values.Add(value);
            }

            return new SingleChannelSignal(values.ToArray(), frequency);
        }
    }
}
