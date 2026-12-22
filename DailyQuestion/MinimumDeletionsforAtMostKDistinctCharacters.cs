using System;

namespace DailyQuestion
{
    public class MinimumDeletionsforAtMostKDistinctCharacters
    {
        public int MinDeletion(string inputString, int maximumDistinctCharacterCount)
        {
            int[] characterFrequencyByAlphabetIndex = new int[26];

            foreach (char currentCharacter in inputString)
            {
                characterFrequencyByAlphabetIndex[currentCharacter - 'a']++;
            }

            Array.Sort(characterFrequencyByAlphabetIndex);
            Array.Reverse(characterFrequencyByAlphabetIndex);

            int minimumDeletionCount = 0;

            for (int characterFrequencyIndex = maximumDistinctCharacterCount; characterFrequencyIndex < characterFrequencyByAlphabetIndex.Length; characterFrequencyIndex++)
            {
                minimumDeletionCount += characterFrequencyByAlphabetIndex[characterFrequencyIndex];
            }

            return minimumDeletionCount;
        }
    }
}