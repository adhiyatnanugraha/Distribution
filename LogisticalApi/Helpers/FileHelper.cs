namespace LogisticalApi.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Text.RegularExpressions;

    public class FileHelper
    {
        public static string ExtractFileNameFromProcessingLog(string input)
        {
            // Regex to match: and name of <filename> (any extension with letters and optional digits)
            var match = Regex.Match(input, @"and name of (.+?\.[a-zA-Z0-9]+)", RegexOptions.IgnoreCase);

            if (match.Success)
            {
                return match.Groups[1].Value.Trim();
            }

            return null; // Or throw an exception if needed
        }

        public static string GetUniqueFileName(string fileName, List<string> existingFileNames)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("File name must not be null or empty.", nameof(fileName));

            if (existingFileNames == null)
                existingFileNames = new List<string>();

            // If the fileName doesn't exist, return it directly
            if (!existingFileNames.Contains(fileName))
                return fileName;

            string extension = System.IO.Path.GetExtension(fileName);
            string nameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(fileName);

            // Extract base name and suffix chain
            string baseName = ExtractBaseName(nameWithoutExtension);
            List<int> inputSuffixChain = ExtractSuffixChain(nameWithoutExtension);

            // Build regex pattern to find files with same base name
            string escapedBase = Regex.Escape(baseName);
            string pattern = $@"^{escapedBase}((\[\d+\])*){Regex.Escape(extension)}$";
            var regex = new Regex(pattern);

            // Find matching suffix chains
            var matchingSuffixChains = existingFileNames
                .Select(fn => regex.Match(fn))
                .Where(m => m.Success)
                .Select(m => ExtractSuffixChain(System.IO.Path.GetFileNameWithoutExtension(m.Value)))
                .Where(chain => chain.Take(inputSuffixChain.Count).SequenceEqual(inputSuffixChain))
                .ToList();

            // Determine the next suffix value
            int next = 1;
            if (matchingSuffixChains.Any())
            {
                next = matchingSuffixChains
                    .Where(c => c.Count > inputSuffixChain.Count)
                    .Select(c => c[inputSuffixChain.Count])
                    .DefaultIfEmpty(1)
                    .Max() + 1;
            }

            // Build the new filename with added suffix
            var newSuffixChain = inputSuffixChain.Concat(new[] { next });
            string suffixPart = string.Concat(newSuffixChain.Select(n => $"[{n}]"));
            return baseName + suffixPart + extension;
        }

        private static string ExtractBaseName(string name)
        {
            return Regex.Replace(name, @"(\[\d+\])+$", "");
        }

        private static List<int> ExtractSuffixChain(string name)
        {
            var matches = Regex.Matches(name, @"\[(\d+)\]");
            return matches.Cast<Match>().Select(m => int.Parse(m.Groups[1].Value)).ToList();
        }
    }
}
