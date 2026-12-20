using System;
using System.Collections.Generic;

namespace DailyQuestion
{
    public class SumofSubarrayRanges
    {
        public long SubArrayRanges(int[] numbers)
        {
            long sumOfSubarrayMaximums = 0;
            long sumOfSubarrayMinimums = 0;

            Stack<int> indicesForMaximums = new();
            Stack<int> indicesForMinimums = new();

            for (int currentIndex = 0; currentIndex <= numbers.Length; currentIndex++)
            {
                while (indicesForMaximums.Count > 0 && (currentIndex == numbers.Length || numbers[indicesForMaximums.Peek()] < numbers[currentIndex]))
                {
                    int maximumElementIndex = indicesForMaximums.Pop();

                    int previousGreaterElementIndex = indicesForMaximums.Count > 0 ? indicesForMaximums.Peek() : -1;

                    int nextGreaterElementIndex = currentIndex;

                    long possibleLeftSubarrayExtensions = maximumElementIndex - previousGreaterElementIndex;

                    long possibleRightSubarrayExtensions = nextGreaterElementIndex - maximumElementIndex;

                    sumOfSubarrayMaximums += possibleLeftSubarrayExtensions * possibleRightSubarrayExtensions * numbers[maximumElementIndex];
                }

                while (indicesForMinimums.Count > 0 && (currentIndex == numbers.Length || numbers[indicesForMinimums.Peek()] > numbers[currentIndex]))
                {
                    int minimumElementIndex = indicesForMinimums.Pop();

                    int previousSmallerElementIndex = indicesForMinimums.Count > 0 ? indicesForMinimums.Peek() : -1;

                    int nextSmallerElementIndex = currentIndex;

                    long possibleLeftSubarrayExtensions = minimumElementIndex - previousSmallerElementIndex;

                    long possibleRightSubarrayExtensions = nextSmallerElementIndex - minimumElementIndex;

                    sumOfSubarrayMinimums += possibleLeftSubarrayExtensions * possibleRightSubarrayExtensions * numbers[minimumElementIndex];
                }

                if (currentIndex < numbers.Length)
                {
                    indicesForMaximums.Push(currentIndex);
                    indicesForMinimums.Push(currentIndex);
                }
            }

            return sumOfSubarrayMaximums - sumOfSubarrayMinimums;
        }
    }
}