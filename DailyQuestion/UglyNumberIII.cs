using System;

namespace DailyQuestion
{
    public class UglyNumberIII
    {
        public int NthUglyNumber(int nthUglyNumber, int divisorA, int divisorB, int divisorC)
        {
            long lowerBound = 1;
            long upperBound = 2_000_000_000;

            long leastCommonMultipleOfAAndB =  CalculateLeastCommonMultiple(divisorA, divisorB);

            long leastCommonMultipleOfAAndC = CalculateLeastCommonMultiple(divisorA, divisorC);

            long leastCommonMultipleOfBAndC = CalculateLeastCommonMultiple(divisorB, divisorC);

            long leastCommonMultipleOfAAndBAndC = CalculateLeastCommonMultiple(leastCommonMultipleOfAAndB, divisorC);

            while (lowerBound < upperBound)
            {
                long middleCandidate = lowerBound + (upperBound - lowerBound) / 2;

                long uglyNumberCountUpToCandidate = middleCandidate / divisorA + middleCandidate / divisorB + middleCandidate / divisorC - middleCandidate / leastCommonMultipleOfAAndB - middleCandidate / leastCommonMultipleOfAAndC - middleCandidate / leastCommonMultipleOfBAndC + middleCandidate / leastCommonMultipleOfAAndBAndC;

                if (uglyNumberCountUpToCandidate >= nthUglyNumber)
                {
                    upperBound = middleCandidate;
                }
                else
                {
                    lowerBound = middleCandidate + 1;
                }
            }

            return (int)lowerBound;
        }

        private long CalculateLeastCommonMultiple(long firstNumber, long secondNumber)
        {
            return firstNumber / CalculateGreatestCommonDivisor(firstNumber, secondNumber) * secondNumber;
        }

        private long CalculateGreatestCommonDivisor(long firstNumber, long secondNumber)
        {
            while (secondNumber != 0)
            {
                long remainderAfterDivision = firstNumber % secondNumber;

                firstNumber = secondNumber;
                secondNumber = remainderAfterDivision;
            }

            return firstNumber;
        }
    }
}