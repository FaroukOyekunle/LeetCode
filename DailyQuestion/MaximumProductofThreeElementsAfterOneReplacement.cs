using System;

namespace DailyQuestion
{
    public class MaximumProductofThreeElementsAfterOneReplacement
    {
        public long MaxProduct(int[] numbers)
        {
            const long maximumReplacementValue = 100000;

            long largestAbsoluteValue = 0;
            long secondLargestAbsoluteValue = 0;

            foreach (int currentNumber in numbers)
            {
                long currentAbsoluteValue = Math.Abs((long)currentNumber);

                if (currentAbsoluteValue >= largestAbsoluteValue)
                {
                    secondLargestAbsoluteValue = largestAbsoluteValue;
                    largestAbsoluteValue = currentAbsoluteValue;
                }
                else if (currentAbsoluteValue > secondLargestAbsoluteValue)
                {
                    secondLargestAbsoluteValue = currentAbsoluteValue;
                }
            }

            return largestAbsoluteValue * secondLargestAbsoluteValue * maximumReplacementValue;
        }
    }
}