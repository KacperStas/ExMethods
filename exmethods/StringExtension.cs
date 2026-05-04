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

    }
}