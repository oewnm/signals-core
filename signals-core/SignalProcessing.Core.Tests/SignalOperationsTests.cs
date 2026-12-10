
using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SignalOperationsTests
    {
        [Fact]
        public void Sum_SignalsOfDifferentLengths_ReturnsPaddedSum()
        {
            var signals = new[]
            {
                new SingleChannelSignal(
                    new float[] { 1, 2, 3 }, 100),

                new SingleChannelSignal(
                    new float[] { 10, 20 }, 100)
            };

            SingleChannelSignal result =
                SignalOperations.Sum(signals);

            Assert.Equal(100, result.Frequency);
            Assert.Equal(
                new float[] { 11, 22, 3 },
                result.Data);
        }

        [Fact]
        public void Concat_TwoSignals_ReturnsCombinedSignal()
        {
            var signals = new[]
            {
                new SingleChannelSignal(
                    new float[] { 1, 2 }, 100),

                new SingleChannelSignal(
                    new float[] { 3 }, 100)
            };

            SingleChannelSignal result =
                SignalOperations.Concat(signals);

            Assert.Equal(100, result.Frequency);
            Assert.Equal(
                new float[] { 1, 2, 3 },
                result.Data);
        }

        [Fact]
        public void Sum_DifferentFrequencies_ThrowsArgumentException()
        {
            var signals = new[]
            {
                new SingleChannelSignal(
                    new float[] { 1, 2 }, 100),

                new SingleChannelSignal(
                    new float[] { 3, 4 }, 200)
            };

            Assert.Throws<ArgumentException>(
                () => SignalOperations.Sum(signals));
        }

        [Fact]
        public void Concat_DifferentFrequencies_ThrowsArgumentException()
        {
            var signals = new[]
            {
                new SingleChannelSignal(
                    new float[] { 1, 2 }, 100),

                new SingleChannelSignal(
                    new float[] { 3, 4 }, 200)
            };

            Assert.Throws<ArgumentException>(
                () => SignalOperations.Concat(signals));
        }

        [Fact]
        public void Sum_NullList_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(
                () => SignalOperations.Sum(null));
        }

        [Fact]
        public void Concat_NullList_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(
                () => SignalOperations.Concat(null));
        }

        [Fact]
        public void Sum_EmptyList_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(
                () => SignalOperations.Sum(
                    new SingleChannelSignal[0]));
        }

        [Fact]
        public void Concat_EmptyList_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(
                () => SignalOperations.Concat(
                    new SingleChannelSignal[0]));
        }

        [Fact]
        public void Sum_ListWithNullSignal_ThrowsArgumentNullException()
        {
            var signals = new SingleChannelSignal[]
            {
                new SingleChannelSignal(
                    new float[] { 1, 2 }, 100),
                null
            };

            Assert.Throws<ArgumentNullException>(
                () => SignalOperations.Sum(signals));
        }

        [Fact]
        public void Concat_ListWithNullSignal_ThrowsArgumentNullException()
        {
            var signals = new SingleChannelSignal[]
            {
                new SingleChannelSignal(
                    new float[] { 1, 2 }, 100),
                null
            };

            Assert.Throws<ArgumentNullException>(
                () => SignalOperations.Concat(signals));
        }

        [Fact]
        public void Sum_DoesNotModifyOriginalSignals()
        {
            float[] first = { 1, 2, 3 };
            float[] second = { 10, 20 };

            var signals = new[]
            {
                new SingleChannelSignal(first, 100),
                new SingleChannelSignal(second, 100)
            };

            SignalOperations.Sum(signals);

            Assert.Equal(new float[] { 1, 2, 3 }, first);
            Assert.Equal(new float[] { 10, 20 }, second);
        }

        [Fact]
        public void Concat_DoesNotModifyOriginalSignals()
        {
            float[] first = { 1, 2 };
            float[] second = { 3, 4 };

            var signals = new[]
            {
                new SingleChannelSignal(first, 100),
                new SingleChannelSignal(second, 100)
            };

            SignalOperations.Concat(signals);

            Assert.Equal(new float[] { 1, 2 }, first);
            Assert.Equal(new float[] { 3, 4 }, second);
        }

        [Fact]
        public void Sum_FrequenciesWithinTolerance_AreAccepted()
        {
            var signals = new[]
            {
                new SingleChannelSignal(
                    new float[] { 1 }, 100),

                new SingleChannelSignal(
                    new float[] { 2 }, 100.000005f)
            };

            SingleChannelSignal result =
                SignalOperations.Sum(signals);

            Assert.Equal(new float[] { 3 }, result.Data);
        }
    }
}
