using System;

namespace DailyQuestion
{
    public class MinimumLightstoIlluminateaRoad
    {
        public int MinLights(int[] lightCoverageByPosition)
        {
            int totalRoadLength = lightCoverageByPosition.Length;

            int[] illuminationCoverageChanges = new int[totalRoadLength + 1];

            for (int currentRoadPosition = 0; currentRoadPosition < totalRoadLength; currentRoadPosition++)
            {
                if (lightCoverageByPosition[currentRoadPosition] == 0)
                {
                    continue;
                }

                int illuminationStartPosition = Math.Max(0, currentRoadPosition - lightCoverageByPosition[currentRoadPosition]);

                int illuminationEndPosition = Math.Min(totalRoadLength - 1, currentRoadPosition + lightCoverageByPosition[currentRoadPosition]);

                illuminationCoverageChanges[illuminationStartPosition]++;
                illuminationCoverageChanges[illuminationEndPosition + 1]--;
            }

            int additionalBulbCount = 0;
            int activeExistingBulbCoverageCount = 0;
            int additionalBulbRightmostCoveragePosition = -1;

            for (int currentRoadPosition = 0; currentRoadPosition < totalRoadLength; currentRoadPosition++)
            {
                activeExistingBulbCoverageCount += illuminationCoverageChanges[currentRoadPosition];

                bool isCoveredByExistingBulb = activeExistingBulbCoverageCount > 0;

                bool isCoveredByAdditionalBulb = currentRoadPosition <= additionalBulbRightmostCoveragePosition;

                if (isCoveredByExistingBulb || isCoveredByAdditionalBulb)
                {
                    continue;
                }

                int additionalBulbPosition = Math.Min(currentRoadPosition + 1, totalRoadLength - 1);

                additionalBulbCount++;

                additionalBulbRightmostCoveragePosition = Math.Min(totalRoadLength - 1, additionalBulbPosition + 1);
            }

            return additionalBulbCount;
        }
    }
}