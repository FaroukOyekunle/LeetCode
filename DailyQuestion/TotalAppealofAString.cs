using System;

namespace DailyQuestion
{
    public class TotalAppealofAString
    {
        public long AppealSum(string inputString)
        {
            int totalCharacterCount = inputString.Length;

            int[] lastSeenIndexByCharacter = new int[26];

            Array.Fill(lastSeenIndexByCharacter, -1);

            long totalSubstringAppeal = 0;
            long currentEndingPositionAppeal = 0;

            for (int currentCharacterIndex = 0; currentCharacterIndex < totalCharacterCount; currentCharacterIndex++)
            {
                int currentCharacterAlphabetIndex = inputString[currentCharacterIndex] - 'a';

                currentEndingPositionAppeal += currentCharacterIndex - lastSeenIndexByCharacter[currentCharacterAlphabetIndex];

                lastSeenIndexByCharacter[currentCharacterAlphabetIndex] = currentCharacterIndex;

                totalSubstringAppeal += currentEndingPositionAppeal;
            }

            return totalSubstringAppeal;
        }
    }
}