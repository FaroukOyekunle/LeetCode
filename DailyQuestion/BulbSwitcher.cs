using System;

namespace DailyQuestion
{
    public class BulbSwitcher
    {
        public int BulbSwitch(int totalBulbCount)
        {
            int numberOfBulbsRemainingOn = (int)Math.Sqrt(totalBulbCount);

            return numberOfBulbsRemainingOn;
        }
    }
}