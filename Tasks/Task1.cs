using System;
using System.Text;

namespace Tasks
{
    public static class StringCompressor
    {
        public static string Compress(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;

            var stringBuilder = new StringBuilder();
            int count = 1;

            for (int i = 1; i < input.Length; i++)
            {
                if (input[i] == input[i - 1])
                {
                    count++;
                }
                else
                {
                    stringBuilder.Append(input[i - 1]);
                    if (count > 1) stringBuilder.Append(count);
                    count = 1;
                }
            }

            stringBuilder.Append(input[^1]);
            if (count > 1) stringBuilder.Append(count);
            return stringBuilder.ToString();
        }

        public static string Decompress(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;

            var sb = new StringBuilder();
            int i = 0;

            while (i < input.Length)
            {
                char currentChar = input[i];
                i++;
                int count = 0;

                while (i < input.Length && char.IsDigit(input[i]))
                {
                    count = count * 10 + (input[i] - '0');
                    i++;
                }

                if (count == 0) count = 1;
                sb.Append(currentChar, count);
            }

            return sb.ToString();
        }
    }
}
