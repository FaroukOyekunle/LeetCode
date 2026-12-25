using System;
using System.Collections.Generic;

namespace DailyQuestion
{
    public class BulbSwitcherII 
    {
        public int FlipLights(int totalBulbCount, int totalButtonPresses)
        {
            HashSet<string> distinctBulbConfigurations = new HashSet<string>();

            for (int buttonCombinationMask = 0; buttonCombinationMask < 16; buttonCombinationMask++)
            {
                int selectedButtonCount = 0;

                for (int buttonBitIndex = 0; buttonBitIndex < 4; buttonBitIndex++)
                {
                    if ((buttonCombinationMask & (1 << buttonBitIndex)) != 0)
                    {
                        selectedButtonCount++;
                    }
                }

                if (selectedButtonCount > totalButtonPresses || (totalButtonPresses - selectedButtonCount) % 2 != 0)
                {
                    continue;
                }

                char[] bulbStates = new char[totalBulbCount];

                for (int bulbIndex = 0; bulbIndex < totalBulbCount; bulbIndex++)
                {
                    bool isBulbOn = true;
                    int currentBulbNumber = bulbIndex + 1;

                    if ((buttonCombinationMask & 1) != 0)
                    {
                        isBulbOn = !isBulbOn;
                    }

                    if ((buttonCombinationMask & 2) != 0 && currentBulbNumber % 2 == 0)
                    {
                        isBulbOn = !isBulbOn;
                    }

                    if ((buttonCombinationMask & 4) != 0 && currentBulbNumber % 2 != 0)
                    {
                        isBulbOn = !isBulbOn;
                    }

                    if ((buttonCombinationMask & 8) != 0 && currentBulbNumber % 3 == 1)
                    {
                        isBulbOn = !isBulbOn;
                    }

                    bulbStates[bulbIndex] = isBulbOn ? '1' : '0';
                }

                distinctBulbConfigurations.Add(new string(bulbStates));
            }

            return distinctBulbConfigurations.Count;
        }
    }
}