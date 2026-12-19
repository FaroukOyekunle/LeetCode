using System;

namespace DailyQuestion
{
    public class CheckIfStringIsaPrefixofArray
    {
        public bool IsPrefixString(string inputString, string[] wordArray)
        {
            string concatenatedWordPrefix = string.Empty;

            foreach (string currentWord in wordArray)
            {
                concatenatedWordPrefix += currentWord;

                if (concatenatedWordPrefix == inputString)
                {
                    return true;
                }

                if (concatenatedWordPrefix.Length >= inputString.Length)
                {
                    return false;
                }
            }

            return false;
        }
    }
}