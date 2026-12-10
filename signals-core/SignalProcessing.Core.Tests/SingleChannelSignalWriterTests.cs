
using System;
using System.IO;
using System.Globalization;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SingleChannelSignalWriterTests
    {
        [Fact]
        public void Write_ValidSignal_CreatesCorrectFile()
        {
            string path = Path.GetTempFileName();

            try
            {
                float[] data = { 1.5f, 2.5f, 3.5f };

                SingleChannelSignal signal =
                    new SingleChannelSignal(data, 100f);

                SingleChannelSignalWriter.Write(signal, path);

                string[] lines = File.ReadAllLines(path);

                Assert.Equal(4, lines.Length);
                Assert.Equal("100", lines[0]);

                Assert.Equal(
                    1.5f,
                    float.Parse(lines[1], CultureInfo.InvariantCulture));

                Assert.Equal(
                    2.5f,
                    float.Parse(lines[2], CultureInfo.InvariantCulture));

                Assert.Equal(
                    3.5f,
                    float.Parse(lines[3], CultureInfo.InvariantCulture));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void Write_NullSignal_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(
                () => SingleChannelSignalWriter.Write(null, "test.csv"));
        }

        [Fact]
        public void Write_EmptyPath_ThrowsArgumentException()
        {
            SingleChannelSignal signal =
                new SingleChannelSignal(new float[] { 1f }, 100f);

            Assert.Throws<ArgumentException>(
                () => SingleChannelSignalWriter.Write(signal, ""));
        }
    }
}
