using System;

namespace DailyQuestion
{
    public class MinimumCosttoDivideArrayIntoSubarrays
    {
        public long MinimumCost(int[] numbers, int[] costs, int partitionCost)
        {
            int totalElementCount = numbers.Length;

            long[] prefixSumOfNumbers = new long[totalElementCount + 1];
            long[] prefixSumOfCosts = new long[totalElementCount + 1];

            for (int currentIndex = 0; currentIndex < totalElementCount; currentIndex++)
            {
                prefixSumOfNumbers[currentIndex + 1] = prefixSumOfNumbers[currentIndex] + numbers[currentIndex];

                prefixSumOfCosts[currentIndex + 1] = prefixSumOfCosts[currentIndex] + costs[currentIndex];
            }

            long[] minimumPartitionCostByEndIndex = new long[totalElementCount + 1];

            for (int currentPartitionEndIndex = 1; currentPartitionEndIndex <= totalElementCount; currentPartitionEndIndex++)
            {
                minimumPartitionCostByEndIndex[currentPartitionEndIndex] = long.MaxValue;

                for (int previousPartitionEndIndex = 0; previousPartitionEndIndex < currentPartitionEndIndex; previousPartitionEndIndex++)
                {
                    long currentGroupCost = prefixSumOfNumbers[currentPartitionEndIndex] * (prefixSumOfCosts[currentPartitionEndIndex] - prefixSumOfCosts[previousPartitionEndIndex]);

                    long remainingPartitionAdjustment = (long)partitionCost * (prefixSumOfCosts[totalElementCount] - prefixSumOfCosts[currentPartitionEndIndex]);

                    long candidateTotalPartitionCost = minimumPartitionCostByEndIndex[previousPartitionEndIndex] + currentGroupCost + remainingPartitionAdjustment;

                    minimumPartitionCostByEndIndex[currentPartitionEndIndex] = Math.Min(minimumPartitionCostByEndIndex[currentPartitionEndIndex], candidateTotalPartitionCost);
                }
            }

            return minimumPartitionCostByEndIndex[totalElementCount] + (long)partitionCost * prefixSumOfCosts[totalElementCount];
        }
    }
}