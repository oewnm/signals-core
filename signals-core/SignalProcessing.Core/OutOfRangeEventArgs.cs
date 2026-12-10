
using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Данные о выходе сигнала за допустимые границы.
    /// </summary>
    public class OutOfRangeEventArgs : EventArgs
    {
        public double StartTime { get; private set; }
        public double EndTime { get; private set; }

        public int StartIndex { get; private set; }
        public int EndIndex { get; private set; }

        public OutOfRangeEventArgs(
            int startIdx,
            int endIdx,
            double startTime,
            double endTime)
        {
            if (startIdx < 0 || endIdx < startIdx)
                throw new ArgumentException("Некорректные индексы.");

            if (double.IsNaN(startTime) ||
                double.IsInfinity(startTime) ||
                double.IsNaN(endTime) ||
                double.IsInfinity(endTime) ||
                startTime < 0 ||
                endTime < startTime)
                throw new ArgumentException("Некорректное время.");

            StartIndex = startIdx;
            EndIndex = endIdx;
            StartTime = startTime;
            EndTime = endTime;
        }
    }
}
