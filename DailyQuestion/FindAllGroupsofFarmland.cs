using System;

namespace DailyQuestion
{
    public class FindAllGroupsofFarmland
    {
        public int[][] FindFarmland(int[][] land)
        {
            int totalRowCount = land.Length;
            int totalColumnCount = land[0].Length;

            List<int[]> farmlandGroups = new List<int[]>();

            for (int currentRowIndex = 0; currentRowIndex < totalRowCount; currentRowIndex++)
            {
                for (int currentColumnIndex = 0; currentColumnIndex < totalColumnCount; currentColumnIndex++)
                {
                    if (land[currentRowIndex][currentColumnIndex] == 1)
                    {
                        if (currentRowIndex > 0 && land[currentRowIndex - 1][currentColumnIndex] == 1)
                        {
                            continue;
                        }

                        if (currentColumnIndex > 0 && land[currentRowIndex][currentColumnIndex - 1] == 1)
                        {
                            continue;
                        }

                        int bottomRowIndex = currentRowIndex;
                        int rightColumnIndex = currentColumnIndex;

                        while (bottomRowIndex + 1 < totalRowCount && land[bottomRowIndex + 1][currentColumnIndex] == 1)
                        {
                            bottomRowIndex++;
                        }

                        while (rightColumnIndex + 1 < totalColumnCount && land[currentRowIndex][rightColumnIndex + 1] == 1)
                        {
                            rightColumnIndex++;
                        }

                        farmlandGroups.Add(new int[]
                        {
                            currentRowIndex, currentColumnIndex, bottomRowIndex, rightColumnIndex
                        });
                    }
                }
            }

            return farmlandGroups.ToArray();
        }
    }
}