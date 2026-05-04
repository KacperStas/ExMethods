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
    }
}