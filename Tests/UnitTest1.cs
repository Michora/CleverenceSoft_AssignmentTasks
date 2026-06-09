using Tasks;
using Xunit;

namespace Tests
{

    public class TaskTests
    {
        [Theory]
        [InlineData("aaabbcccdde", "a3b2c3d2e")]
        [InlineData("abc", "abc")]
        [InlineData("a", "a")]
        [InlineData("", "")]
        [InlineData(null, null)]                  
        public void Task1Test(string input, string expected)
        {
            Assert.Equal(expected, StringCompressor.Compress(input));
            Assert.Equal(input, StringCompressor.Decompress(StringCompressor.Compress(input)));
        }

        [Fact]
        public void Task2Test()
        {
            MyServer.AddToCount(5);
            MyServer.AddToCount(10);
            Assert.Equal(15, MyServer.GetCount());
        }

        [Fact]
        public void Task3Test()
        {
            string date1 = "10.03.2025";

            string input = "10.03.2025 15:14:49.523 INFORMATION Test message";
            string tempIn = "test_in.txt";
            string tempOut = "test_out.txt";
            string tempProb = "test_prob.txt";

            File.WriteAllText(tempIn, input);
            LogProcessor.ProcessLogFile(tempIn, tempOut, tempProb);

            string result = File.ReadAllText(tempOut).Trim();

            Assert.StartsWith("10-03-2025\t15:14:49.523\tINFO\tDEFAULT\tTest message", result);

            File.Delete(tempIn);
            File.Delete(tempOut);
            File.Delete(tempProb);
        }
    }
}