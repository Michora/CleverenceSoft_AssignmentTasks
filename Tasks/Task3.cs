using System;
using System.IO;

namespace Tasks
{
    public class LogProcessor
    {
        public static void ProcessLogFile(string inputPath, string outputPath, string problemsPath)
        {
            using var reader = new StreamReader(inputPath);
            using var validWriter = new StreamWriter(outputPath);
            using var problemsWriter = new StreamWriter(problemsPath);

            string line;

            while ((line = reader.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] blocks = line.Contains('|') ? Format2(line) : Format1(line);

                if (blocks != null)
                {
                    validWriter.WriteLine($"{blocks[0]}\t{blocks[1]}\t{blocks[2]}\t{blocks[3]}\t{blocks[4]}");
                }
                else
                {
                    problemsWriter.WriteLine(line);
                }
            }
        }

        private static string[] Format1(string line)
        {
            string[] parts = line.Split(' ', 4);

            if (parts.Length != 4) return null;
            return new[]
            {
            ConvertDate(parts[0]),
            parts[1],
            NormalizeLevel(parts[2]),
            "DEFAULT",
            parts[3]
        };
        }

        private static string[] Format2(string line)
        {
            string[] blocks = line.Split('|');

            if (blocks.Length < 5) return null;
            string[] dateTime = blocks[0].Trim().Split(' ');

            if (dateTime.Length != 2) return null;
            return new[]
            {
            dateTime[0],
            dateTime[1],               
            NormalizeLevel(blocks[1]),
            blocks[3].Trim(),     
            blocks[4].TrimStart()
        };
        }

        private static string ConvertDate(string date)
        {
            if (date.Contains('.'))
            {
                string[] d = date.Split('.');
                return $"{d[0]}-{d[1]}-{d[2]}";
            }
            else if (date.Contains('-'))
            {
                string[] d = date.Split('-');
                return $"{d[2]}-{d[1]}-{d[0]}";
            }
            return date;
        }

        private static string NormalizeLevel(string level)
        {
            return level.Trim().ToUpper() switch
            {
                "INFORMATION" or "INFO" => "INFO",
                "WARNING" or "WARN" => "WARN",
                "ERROR" => "ERROR",
                "DEBUG" => "DEBUG",
                _ => level.Trim().ToUpper()
            };
        }
    }
}
