using System;

namespace WpfApp
{
    public static class ExtensionMethods
    {
        // 1. Capitalizes every second letter per word, lowers the rest
        public static string ToAlternateCase(this string input)
        {
            if (string.IsNullOrEmpty(input)) return input;

            char[] result = new char[input.Length];
            bool capitalizeNext = true;

            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];

                // If it's a space, keep it and reset the toggle for the next word
                if (char.IsWhiteSpace(c))
                {
                    result[i] = c;
                    capitalizeNext = true;
                }
                else
                {
                    result[i] = capitalizeNext ? char.ToUpper(c) : char.ToLower(c);
                    capitalizeNext = !capitalizeNext; // Toggle the flag
                }
            }

            return new string(result);
        }
        // 2. Removes all vowels from a string
        public static string RemoveVowels(this string input)
        {
            if (string.IsNullOrEmpty(input)) return input;

            // Included 'y' and 'Y' for Polish language compatibility
            char[] vowels = { 'a', 'e', 'i', 'o', 'u', 'y', 'A', 'E', 'I', 'O', 'U', 'Y' };

            return new string(input.Where(c => !vowels.Contains(c)).ToArray());
        }

        // 3. Returns an array containing the lengths of each individual word
        public static int[] GetWordLengths(this string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return Array.Empty<int>();

            return input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(word => word.Length)
                        .ToArray();
        }
        // 4. Checks if the string is a proper sentence
        public static bool IsProperSentence(this string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return false;

            // Rule 1: Starts with a capital letter
            if (!char.IsUpper(input[0])) return false;

            char[] punctuationMarks = { '.', '?', '!' };
            char lastChar = input[input.Length - 1];

            // Rule 2: Ends with an appropriate punctuation mark
            if (!punctuationMarks.Contains(lastChar)) return false;

            // Rule 3: Contains NO punctuation marks anywhere else
            for (int i = 0; i < input.Length - 1; i++)
            {
                if (punctuationMarks.Contains(input[i]))
                {
                    return false;
                }
            }

            return true;
        }
        // 5. Returns the most frequent element in an IEnumerable<T>
        public static T GetMostFrequentElement<T>(this IEnumerable<T> collection)
        {
            if (collection == null || !collection.Any())
                throw new ArgumentException("Collection cannot be null or empty.");

            // Group by the element, order by the count descending, and grab the first one
            return collection.GroupBy(x => x)
                             .OrderByDescending(g => g.Count())
                             .First()
                             .Key;
        }
    }
}