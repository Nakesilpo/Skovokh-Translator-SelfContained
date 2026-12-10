using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Skovokh_Translator.Self_Contained
{
    public static class GccConverter
    {
        public static Dictionary<string, string> Deserialize(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("GCC dictionary file not found.", filePath);

            return DeserializeFromString(File.ReadAllText(filePath));
        }

        public static Dictionary<string, string> DeserializeFromString(string content)
        {
            var dict = new Dictionary<string, string>();
            if (string.IsNullOrWhiteSpace(content))
                return dict;

            var lines = content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            foreach (var rawLine in lines)
            {
                var line = rawLine.TrimEnd('\r');
                var trimmed = line.Trim();

                if (string.IsNullOrEmpty(trimmed) || trimmed == "[" || trimmed == "]")
                    continue;

                int sepIndex = line.IndexOf(">:", StringComparison.Ordinal);
                if (sepIndex < 0)
                    continue;

                string key = line.Substring(0, sepIndex);
                string value = line.Substring(sepIndex + 2);
                dict[key] = value;
            }

            return dict;
        }

        public static void Serialize(string filePath, Dictionary<string, string> data)
        {
            string? directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllText(filePath, SerializeToString(data));
        }

        public static string SerializeToString(Dictionary<string, string> data)
        {
            var sb = new StringBuilder();
            sb.AppendLine("[");
            foreach (var pair in data)
            {
                sb.Append(pair.Key).Append(">:").AppendLine(pair.Value);
            }
            sb.AppendLine("]");
            return sb.ToString();
        }
    }
}