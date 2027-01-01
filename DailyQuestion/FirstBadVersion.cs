using System;

namespace DailyQuestion
{
    /* The isBadVersion API is defined in the parent class VersionControl.
        bool IsBadVersion(int version);
    */
    public class FirstBadVersion : VersionControl
    {
        public int FirstBadVersion(int totalVersionCount)
        {
            int firstVersionToCheck = 1;
            int lastVersionToCheck = totalVersionCount;

            while (firstVersionToCheck < lastVersionToCheck)
            {
                int middleVersionToCheck = firstVersionToCheck + (lastVersionToCheck - firstVersionToCheck) / 2;

                if (IsBadVersion(middleVersionToCheck))
                {
                    lastVersionToCheck = middleVersionToCheck;
                }
                else
                {
                    firstVersionToCheck = middleVersionToCheck + 1;
                }
            }

            return firstVersionToCheck;
        }
    }
}