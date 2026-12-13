using System;
using System.Text;

namespace DailyQuestion
{
    public class ReplaceAllDigitswithCharacters
    {
        public string ReplaceDigits(string inputString)
        {
            StringBuilder modifiedString = new StringBuilder(inputString);

            for (int digitIndex = 1; digitIndex < inputString.Length; digitIndex += 2)
            {
                int alphabetShiftValue = inputString[digitIndex] - '0';

                char replacementCharacter = (char)(inputString[digitIndex - 1] + alphabetShiftValue);

                modifiedString[digitIndex] = replacementCharacter;
            }

            return modifiedString.ToString();
        }
    }
}