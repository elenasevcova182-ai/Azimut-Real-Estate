using System;

namespace Azimuth
{
    public static class CaesarCipher
    {
        private const string EnglishLower = "abcdefghijklmnopqrstuvwxyz";
        private const string EnglishUpper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        private const string RussianLower = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
        private const string RussianUpper = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

        private const string Digits = "0123456789";

        public static string Encrypt(string text, int shift)
        {
            return Process(text, shift);
        }

        public static string Decrypt(string text, int shift)
        {
            return Process(text, -shift);
        }

        private static string Process(string text, int shift)
        {
            if (text == null)
                return null;

            string result = "";

            foreach (char symbol in text)
            {
                char encryptedSymbol = ShiftSymbol(symbol, EnglishLower, shift);

                if (encryptedSymbol == symbol)
                    encryptedSymbol = ShiftSymbol(symbol, EnglishUpper, shift);

                if (encryptedSymbol == symbol)
                    encryptedSymbol = ShiftSymbol(symbol, RussianLower, shift);

                if (encryptedSymbol == symbol)
                    encryptedSymbol = ShiftSymbol(symbol, RussianUpper, shift);

                if (encryptedSymbol == symbol)
                    encryptedSymbol = ShiftSymbol(symbol, Digits, shift);

                result += encryptedSymbol;
            }

            return result;
        }

        private static char ShiftSymbol(
            char symbol,
            string alphabet,
            int shift)
        {
            int index = alphabet.IndexOf(symbol);

            if (index < 0)
                return symbol;

            int newIndex = (index + shift) % alphabet.Length;

            if (newIndex < 0)
                newIndex += alphabet.Length;

            return alphabet[newIndex];
        }
    }
}