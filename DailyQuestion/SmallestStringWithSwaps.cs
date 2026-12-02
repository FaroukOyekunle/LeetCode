using System;
using System.Collections.Generic;

namespace DailyQuestion
{
    public class SmallestStringWithSwaps
    {
        public string SmallestStringWithSwaps(string inputString, IList<IList<int>> swappableIndexPairs)
        {
            int totalStringLength = inputString.Length;

            int[] parentIndexByPosition = new int[totalStringLength];
            int[] componentRankByRoot = new int[totalStringLength];

            for (int stringPosition = 0; stringPosition < totalStringLength; stringPosition++)
            {
                parentIndexByPosition[stringPosition] = stringPosition;
            }

            int FindComponentRoot(int stringPosition)
            {
                if (parentIndexByPosition[stringPosition] != stringPosition)
                {
                    parentIndexByPosition[stringPosition] = FindComponentRoot(parentIndexByPosition[stringPosition]);
                }

                return parentIndexByPosition[stringPosition];
            }

            void MergeComponents(int firstStringPosition, int secondStringPosition)
            {
                int firstComponentRoot = FindComponentRoot(firstStringPosition);
                int secondComponentRoot = FindComponentRoot(secondStringPosition);

                if (firstComponentRoot == secondComponentRoot)
                {
                    return;
                }

                if (componentRankByRoot[firstComponentRoot] < componentRankByRoot[secondComponentRoot])
                {
                    parentIndexByPosition[firstComponentRoot] = secondComponentRoot;
                }
                else if (componentRankByRoot[firstComponentRoot] > componentRankByRoot[secondComponentRoot])
                {
                    parentIndexByPosition[secondComponentRoot] = firstComponentRoot;
                }
                else
                {
                    parentIndexByPosition[secondComponentRoot] = firstComponentRoot;
                    componentRankByRoot[firstComponentRoot]++;
                }
            }

            foreach (IList<int> swappableIndexPair in swappableIndexPairs)
            {
                int firstSwappablePosition = swappableIndexPair[0];
                int secondSwappablePosition = swappableIndexPair[1];

                MergeComponents(firstSwappablePosition, secondSwappablePosition);
            }

            Dictionary<int, int[]> characterFrequencyByComponentRoot = new();

            for (int stringPosition = 0; stringPosition < totalStringLength; stringPosition++)
            {
                int componentRoot = FindComponentRoot(stringPosition);

                if (!characterFrequencyByComponentRoot.ContainsKey(componentRoot))
                {
                    characterFrequencyByComponentRoot[componentRoot] = new int[26];
                }

                int characterAlphabetIndex = inputString[stringPosition] - 'a';

                characterFrequencyByComponentRoot[componentRoot][characterAlphabetIndex]++;
            }

            char[] smallestLexicographicalString = inputString.ToCharArray();

            for (int stringPosition = 0; stringPosition < totalStringLength; stringPosition++)
            {
                int componentRoot = FindComponentRoot(stringPosition);

                int[] availableCharacterFrequencies = characterFrequencyByComponentRoot[componentRoot];

                for (int alphabetCharacterIndex = 0; alphabetCharacterIndex < 26; alphabetCharacterIndex++)
                {
                    if (availableCharacterFrequencies[alphabetCharacterIndex] > 0)
                    {
                        smallestLexicographicalString[stringPosition] = (char)('a' + alphabetCharacterIndex);

                        availableCharacterFrequencies[alphabetCharacterIndex]--;

                        break;
                    }
                }
            }

            return new string(smallestLexicographicalString);
        }
    }
}