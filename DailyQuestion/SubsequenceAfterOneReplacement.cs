using System;

namespace DailyQuestion
{
    public class SubsequenceAfterOneReplacement
    {
        public bool CanMakeSubsequence(string sourceString, string targetString)
        {
            int matchedTargetLengthWithoutReplacement = 0;
            int matchedTargetLengthWithReplacement = -1;

            foreach (char currentTargetCharacter in targetString)
            {
                int nextMatchedTargetLengthWithoutReplacement = matchedTargetLengthWithoutReplacement;

                int nextMatchedTargetLengthWithReplacement = matchedTargetLengthWithReplacement;

                if (matchedTargetLengthWithoutReplacement < sourceString.Length && sourceString[matchedTargetLengthWithoutReplacement] == currentTargetCharacter)
                {
                    nextMatchedTargetLengthWithoutReplacement++;
                }

                if (matchedTargetLengthWithReplacement >= 0 && matchedTargetLengthWithReplacement < sourceString.Length && sourceString[matchedTargetLengthWithReplacement] == currentTargetCharacter)
                {
                    nextMatchedTargetLengthWithReplacement++;
                }

                if (matchedTargetLengthWithoutReplacement < sourceString.Length)
                {
                    nextMatchedTargetLengthWithReplacement = Math.Max(nextMatchedTargetLengthWithReplacement, matchedTargetLengthWithoutReplacement + 1);
                }

                matchedTargetLengthWithoutReplacement = nextMatchedTargetLengthWithoutReplacement;

                matchedTargetLengthWithReplacement = nextMatchedTargetLengthWithReplacement;

                if (matchedTargetLengthWithoutReplacement == sourceString.Length || matchedTargetLengthWithReplacement == sourceString.Length)
                {
                    return true;
                }
            }

            return false;
        }
    }
}