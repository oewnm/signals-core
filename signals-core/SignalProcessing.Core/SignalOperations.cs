
using System;
using System.Collections.Generic;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Содержит операции над одноканальными сигналами.
    /// </summary>
    public static class SignalOperations
    {
        /// <summary>
        /// Выполняет поэлементное суммирование сигналов.
        /// Если длины различаются, отсутствующие отсчёты
        /// коротких сигналов считаются равными нулю.
        /// </summary>
        /// <param name="signals">Список сигналов для суммирования.</param>
        /// <returns>Новый сигнал, содержащий сумму исходных сигналов.</returns>
        public static SingleChannelSignal Sum(
            IReadOnlyList<SingleChannelSignal> signals)
        {
            ValidateSignals(signals);

            float frequency = signals[0].Frequency;
            int maxLength = 0;

            for (int i = 0; i < signals.Count; i++)
            {
                if (Math.Abs(signals[i].Frequency - frequency) > 1e-5)
                {
                    throw new ArgumentException(
                        "Частоты сигналов различаются: " +
                        frequency + " Гц и " +
                        signals[i].Frequency + " Гц.",
                        nameof(signals));
                }

                if (signals[i].Data.Length > maxLength)
                    maxLength = signals[i].Data.Length;
            }

            float[] result = new float[maxLength];

            for (int i = 0; i < signals.Count; i++)
            {
                float[] data = signals[i].Data;

                for (int j = 0; j < data.Length; j++)
                {
                    result[j] += data[j];
                }
            }

            return new SingleChannelSignal(result, frequency);
        }

        /// <summary>
        /// Последовательно склеивает сигналы
        /// в порядке их следования в списке.
        /// </summary>
        /// <param name="signals">Список сигналов для склеивания.</param>
        /// <returns>Новый объединённый сигнал.</returns>
        public static SingleChannelSignal Concat(
            IReadOnlyList<SingleChannelSignal> signals)
        {
            ValidateSignals(signals);

            float frequency = signals[0].Frequency;
            int totalLength = 0;

            for (int i = 0; i < signals.Count; i++)
            {
                if (Math.Abs(signals[i].Frequency - frequency) > 1e-5)
                {
                    throw new ArgumentException(
                        "Частоты сигналов различаются: " +
                        frequency + " Гц и " +
                        signals[i].Frequency + " Гц.",
                        nameof(signals));
                }

                totalLength = checked(
                    totalLength + signals[i].Data.Length);
            }

            float[] result = new float[totalLength];
            int position = 0;

            for (int i = 0; i < signals.Count; i++)
            {
                float[] data = signals[i].Data;

                Array.Copy(
                    data,
                    0,
                    result,
                    position,
                    data.Length);

                position += data.Length;
            }

            return new SingleChannelSignal(result, frequency);
        }

        /// <summary>
        /// Проверяет список сигналов и его элементы.
        /// </summary>
        private static void ValidateSignals(
            IReadOnlyList<SingleChannelSignal> signals)
        {
            if (signals == null)
                throw new ArgumentNullException(nameof(signals));

            if (signals.Count == 0)
                throw new ArgumentException(
                    "Список сигналов пуст.",
                    nameof(signals));

            for (int i = 0; i < signals.Count; i++)
            {
                if (signals[i] == null)
                {
                    throw new ArgumentNullException(
                        nameof(signals),
                        "Сигнал с индексом " + i + " равен null.");
                }
            }
        }
    }
}
