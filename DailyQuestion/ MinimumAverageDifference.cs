using System;

namespace DailyQuestion
{
    public class MinimumNumberofFoodBucketstoFeedtheHamsters
    {
        public int MinimumAverageDifference(int[] numbers)
        {
            long totalArraySum = 0;

            foreach (int currentNumber in numbers)
            {
                totalArraySum += currentNumber;
            }

            long cumulativeLeftSum = 0;
            long minimumAverageDifference = long.MaxValue;
            int minimumAverageDifferenceIndex = 0;

            for (int currentIndex = 0; currentIndex < numbers.Length; currentIndex++)
            {
                cumulativeLeftSum += numbers[currentIndex];

                long leftSubarrayAverage = cumulativeLeftSum / (currentIndex + 1);

                long remainingRightSum = totalArraySum - cumulativeLeftSum;

                int remainingRightElementCount = numbers.Length - currentIndex - 1;

                long rightSubarrayAverage = remainingRightElementCount > 0 ? remainingRightSum / remainingRightElementCount : 0;

                long currentAverageDifference = Math.Abs(leftSubarrayAverage - rightSubarrayAverage);

                if (currentAverageDifference < minimumAverageDifference)
                {
                    minimumAverageDifference = currentAverageDifference;
                    minimumAverageDifferenceIndex = currentIndex;
                }
            }

            return minimumAverageDifferenceIndex;
        }
    }
}