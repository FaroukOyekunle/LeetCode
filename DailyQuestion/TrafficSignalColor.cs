using System;

namespace DailyQuestion
{
    public class TrafficSignalColor
    {
        public string TrafficSignal(int elapsedTimeInSeconds)
        {
            if (elapsedTimeInSeconds == 0)
            {
                return "Green";
            }

            if (elapsedTimeInSeconds == 30)
            {
                return "Orange";
            }

            if (elapsedTimeInSeconds > 30 && elapsedTimeInSeconds <= 90)
            {
                return "Red";
            }

            return "Invalid";
        }
    }
}