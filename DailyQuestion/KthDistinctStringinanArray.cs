using System;

namespace DailyQuestion
{
    public class KthDistinctStringinanArray
    {
        public string KthDistinct(string[] inputStrings, int targetDistinctPosition)
        {
            Dictionary<string, int> occurrenceCountByString = new Dictionary<string, int>();

            foreach (string currentString in inputStrings)
            {
                if (!occurrenceCountByString.ContainsKey(currentString))
                {
                    occurrenceCountByString[currentString] = 0;
                }

                occurrenceCountByString[currentString]++;
            }

            foreach (string currentString in inputStrings)
            {
                if (occurrenceCountByString[currentString] == 1)
                {
                    targetDistinctPosition--;

                    if (targetDistinctPosition == 0)
                    {
                        return currentString;
                    }
                }
            }

            return string.Empty;
        }
    }
}