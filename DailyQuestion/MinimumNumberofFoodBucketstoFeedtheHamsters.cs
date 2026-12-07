using System;

namespace DailyQuestion
{
    public class MinimumNumberofFoodBucketstoFeedtheHamsters
    {
        public int MinimumBuckets(string hamsterArrangement)
        {
            int minimumBucketCount = 0;
            bool previousHamsterWasServedByBucket = false;

            for (int currentHamsterIndex = 0; currentHamsterIndex < hamsterArrangement.Length; currentHamsterIndex++)
            {
                if (hamsterArrangement[currentHamsterIndex] != 'H')
                {
                    previousHamsterWasServedByBucket = false;
                    continue;
                }

                if (previousHamsterWasServedByBucket)
                {
                    previousHamsterWasServedByBucket = false;
                    continue;
                }

                if (currentHamsterIndex + 1 < hamsterArrangement.Length && hamsterArrangement[currentHamsterIndex + 1] == '.')
                {
                    minimumBucketCount++;
                    currentHamsterIndex++;
                    previousHamsterWasServedByBucket = true;
                }

                else if (currentHamsterIndex > 0 && hamsterArrangement[currentHamsterIndex - 1] == '.')
                {
                    minimumBucketCount++;
                    previousHamsterWasServedByBucket = false;
                }
                else
                {
                    return -1;
                }
            }

            return minimumBucketCount;
        }
    }
}