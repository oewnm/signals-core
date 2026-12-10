
using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Циклический буфер фиксированной ёмкости.
    /// Хранит последние добавленные элементы.
    /// </summary>
    public sealed class CircularBuffer<T>
    {
        private readonly T[] _items;
        private int _start;
        private int _count;

        /// <summary>
        /// Создаёт циклический буфер заданной ёмкости.
        /// </summary>
        /// <param name="capacity">Максимальное количество элементов.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Если ёмкость меньше или равна нулю.
        /// </exception>
        public CircularBuffer(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity));

            Capacity = capacity;
            _items = new T[capacity];
            _start = 0;
            _count = 0;
        }

        /// <summary>
        /// Максимальная ёмкость буфера.
        /// </summary>
        public int Capacity { get; }

        /// <summary>
        /// Текущее количество элементов.
        /// </summary>
        public int Count
        {
            get { return _count; }
        }

        /// <summary>
        /// Возвращает true, если буфер заполнен.
        /// </summary>
        public bool IsFull
        {
            get { return _count == Capacity; }
        }

        /// <summary>
        /// Добавляет элемент в конец буфера.
        /// Если буфер заполнен, вытесняет самый старый элемент.
        /// </summary>
        /// <param name="item">Добавляемый элемент.</param>
        public void Add(T item)
        {
            if (_count < Capacity)
            {
                int index = (_start + _count) % Capacity;
                _items[index] = item;
                _count++;
            }
            else
            {
                _items[_start] = item;
                _start = (_start + 1) % Capacity;
            }
        }

        /// <summary>
        /// Получает элемент по логическому индексу.
        /// Нулевой индекс соответствует самому старому элементу.
        /// </summary>
        /// <param name="index">Индекс элемента.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Если индекс выходит за границы текущего содержимого буфера.
        /// </exception>
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    throw new ArgumentOutOfRangeException(nameof(index));

                int actualIndex = (_start + index) % Capacity;
                return _items[actualIndex];
            }
        }

        /// <summary>
        /// Возвращает копию элементов от самого старого к самому новому.
        /// </summary>
        public T[] ToArray()
        {
            T[] result = new T[_count];

            for (int i = 0; i < _count; i++)
            {
                result[i] = this[i];
            }

            return result;
        }

        /// <summary>
        /// Удаляет все элементы, сохраняя ёмкость буфера.
        /// </summary>
        public void Clear()
        {
            Array.Clear(_items, 0, _items.Length);
            _start = 0;
            _count = 0;
        }
    }
}
