using System;

namespace DailyQuestion
{
    public class FirstMatchingCharacterFromBothEnds
    {
        public int FirstMatchingIndex(string inputString)
        {
            int totalStringLength = inputString.Length;

            for (int currentIndex = 0; currentIndex < totalStringLength; currentIndex++)
            {
                int oppositeIndex = totalStringLength - currentIndex - 1;

                char currentCharacter = inputString[currentIndex];
                char oppositeCharacter = inputString[oppositeIndex];

                if (currentCharacter == oppositeCharacter)
                {
                    return currentIndex;
                }
            }

            return -1;
        }
    }
}