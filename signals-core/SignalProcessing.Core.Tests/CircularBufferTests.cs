
using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class CircularBufferTests
    {
        [Fact]
        public void Constructor_CreatesEmptyBuffer()
        {
            var buffer = new CircularBuffer<int>(4);

            Assert.Equal(4, buffer.Capacity);
            Assert.Equal(0, buffer.Count);
            Assert.False(buffer.IsFull);
            Assert.Empty(buffer.ToArray());
        }

        [Fact]
        public void Add_TwoElements_PreservesOrder()
        {
            var buffer = new CircularBuffer<int>(4);

            buffer.Add(10);
            buffer.Add(20);

            Assert.Equal(2, buffer.Count);
            Assert.False(buffer.IsFull);
            Assert.Equal(new[] { 10, 20 }, buffer.ToArray());
        }

        [Fact]
        public void Add_CapacityElements_BufferBecomesFull()
        {
            var buffer = new CircularBuffer<int>(3);

            buffer.Add(10);
            buffer.Add(20);
            buffer.Add(30);

            Assert.Equal(3, buffer.Count);
            Assert.True(buffer.IsFull);
        }

        [Fact]
        public void Add_BeyondCapacity_OldestElementsAreDropped()
        {
            var buffer = new CircularBuffer<int>(3);

            for (int i = 1; i <= 5; i++)
                buffer.Add(i);

            Assert.Equal(3, buffer.Count);
            Assert.Equal(new[] { 3, 4, 5 }, buffer.ToArray());
            Assert.Equal(3, buffer[0]);
            Assert.Equal(5, buffer[2]);
        }

        [Fact]
        public void Add_CapacityOne_StoresOnlyLastElement()
        {
            var buffer = new CircularBuffer<int>(1);

            buffer.Add(10);
            buffer.Add(20);
            buffer.Add(30);

            Assert.Equal(1, buffer.Count);
            Assert.True(buffer.IsFull);
            Assert.Equal(30, buffer[0]);
        }

        [Fact]
        public void Add_OneThousandElements_KeepsLastSeven()
        {
            var buffer = new CircularBuffer<int>(7);

            for (int i = 1; i <= 1000; i++)
                buffer.Add(i);

            Assert.Equal(
                new[] { 994, 995, 996, 997, 998, 999, 1000 },
                buffer.ToArray());
        }

        [Fact]
        public void Clear_AfterOverflow_AllowsAddingNewElements()
        {
            var buffer = new CircularBuffer<int>(3);

            buffer.Add(1);
            buffer.Add(2);
            buffer.Add(3);
            buffer.Add(4);

            buffer.Clear();
            buffer.Add(100);

            Assert.Equal(3, buffer.Capacity);
            Assert.Equal(1, buffer.Count);
            Assert.False(buffer.IsFull);
            Assert.Equal(100, buffer[0]);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_InvalidCapacity_ThrowsArgumentOutOfRangeException(
            int capacity)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                "capacity",
                () => new CircularBuffer<int>(capacity));
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(2)]
        public void Indexer_OutOfRange_ThrowsArgumentOutOfRangeException(
            int index)
        {
            var buffer = new CircularBuffer<int>(5);
            buffer.Add(10);
            buffer.Add(20);

            Assert.Throws<ArgumentOutOfRangeException>(
                "index",
                () => buffer[index]);
        }

        [Fact]
        public void ToArray_ReturnsCopyOfBuffer()
        {
            var buffer = new CircularBuffer<int>(3);

            buffer.Add(10);
            buffer.Add(20);
            buffer.Add(30);

            int[] result = buffer.ToArray();
            result[0] = 999;

            Assert.Equal(10, buffer[0]);
        }

        [Fact]
        public void Add_AfterOverflow_PreservesLogicalOrder()
        {
            var buffer = new CircularBuffer<int>(3);

            buffer.Add(1);
            buffer.Add(2);
            buffer.Add(3);
            buffer.Add(4);
            buffer.Add(5);
            buffer.Add(6);

            Assert.Equal(new[] { 4, 5, 6 }, buffer.ToArray());
        }
    }
}
