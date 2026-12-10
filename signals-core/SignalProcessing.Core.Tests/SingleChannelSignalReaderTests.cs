
using System;
using System.IO;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SingleChannelSignalReaderTests
    {
        private string CreateTempFile(string content)
        {
            string path = Path.GetTempFileName();
            File.WriteAllText(path, content);
            return path;
        }

        [Fact]
        public void Read_ValidFile_ReturnsSignal()
        {
            string path = CreateTempFile("100\n1.5\n2.5\n3.5");

            try
            {
                SingleChannelSignal signal =
                    SingleChannelSignalReader.Read(path);

                Assert.Equal(100f, signal.Frequency);
                Assert.Equal(
                    new float[] { 1.5f, 2.5f, 3.5f },
                    signal.Data);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void Read_EmptyFile_ThrowsInvalidDataException()
        {
            string path = CreateTempFile("");

            try
            {
                Assert.Throws<InvalidDataException>(
                    () => SingleChannelSignalReader.Read(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void Read_InvalidFrequency_ThrowsInvalidDataException()
        {
            string path = CreateTempFile("abc\n1.0");

            try
            {
                Assert.Throws<InvalidDataException>(
                    () => SingleChannelSignalReader.Read(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void Read_InvalidValue_ThrowsInvalidDataException()
        {
            string path = CreateTempFile("100\nabc");

            try
            {
                Assert.Throws<InvalidDataException>(
                    () => SingleChannelSignalReader.Read(path));
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
