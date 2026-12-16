using System;

namespace DailyQuestion
{
    public class LongestNonDecreasingSubarrayAfterReplacingatMostOneElement
    {
        public int LongestSubarray(int[] numbers)
        {
            int totalElementCount = numbers.Length;

            if (totalElementCount == 1)
            {
                return 1;
            }

            int[] nonDecreasingLengthEndingAtIndex = new int[totalElementCount];
            int[] nonDecreasingLengthStartingAtIndex = new int[totalElementCount];

            nonDecreasingLengthEndingAtIndex[0] = 1;

            for (int currentIndex = 1; currentIndex < totalElementCount; currentIndex++)
            {
                if (numbers[currentIndex] >= numbers[currentIndex - 1])
                {
                    nonDecreasingLengthEndingAtIndex[currentIndex] = nonDecreasingLengthEndingAtIndex[currentIndex - 1] + 1;
                }
                else
                {
                    nonDecreasingLengthEndingAtIndex[currentIndex] = 1;
                }
            }

            nonDecreasingLengthStartingAtIndex[totalElementCount - 1] = 1;

            for (int currentIndex = totalElementCount - 2; currentIndex >= 0; currentIndex--)
            {
                if (numbers[currentIndex] <= numbers[currentIndex + 1])
                {
                    nonDecreasingLengthStartingAtIndex[currentIndex] = nonDecreasingLengthStartingAtIndex[currentIndex + 1] + 1;
                }
                else
                {
                    nonDecreasingLengthStartingAtIndex[currentIndex] = 1;
                }
            }

            int maximumNonDecreasingSubarrayLength = 1;

            for (int currentIndex = 0; currentIndex < totalElementCount; currentIndex++)
            {
                int maximumLengthAfterModifyingCurrentElement = 1;

                if (currentIndex > 0)
                {
                    maximumLengthAfterModifyingCurrentElement = Math.Max(maximumLengthAfterModifyingCurrentElement, nonDecreasingLengthEndingAtIndex[currentIndex - 1] + 1);
                }

                if (currentIndex < totalElementCount - 1)
                {
                    maximumLengthAfterModifyingCurrentElement = Math.Max(maximumLengthAfterModifyingCurrentElement, nonDecreasingLengthStartingAtIndex[currentIndex + 1] + 1);
                }

                if (currentIndex > 0 && currentIndex < totalElementCount - 1 && numbers[currentIndex - 1] <= numbers[currentIndex + 1])
                {
                    maximumLengthAfterModifyingCurrentElement = Math.Max(maximumLengthAfterModifyingCurrentElement, nonDecreasingLengthEndingAtIndex[currentIndex - 1] + 1 + nonDecreasingLengthStartingAtIndex[currentIndex + 1]);
                }

                maximumNonDecreasingSubarrayLength = Math.Max(maximumNonDecreasingSubarrayLength, maximumLengthAfterModifyingCurrentElement);
            }

            return maximumNonDecreasingSubarrayLength;
        }
    }
}