using System;

namespace DailyQuestion
{
    public class MatchSubstringAfterReplacement
    {
        public bool MatchReplacement(string sourceString, string targetSubstring, char[][] characterMappings)
        {
            bool[,] isReplacementAllowed = new bool[128, 128];

            foreach (char[] characterMapping in characterMappings)
            {
                char originalCharacter = characterMapping[0];
                char replacementCharacter = characterMapping[1];

                isReplacementAllowed[originalCharacter, replacementCharacter] = true;
            }

            for (int substringStartIndex = 0; substringStartIndex <= sourceString.Length - targetSubstring.Length; substringStartIndex++)
            {
                bool isCurrentSubstringMatch = true;

                for (int targetCharacterIndex = 0; targetCharacterIndex < targetSubstring.Length; targetCharacterIndex++)
                {
                    char currentSourceCharacter = sourceString[substringStartIndex + targetCharacterIndex];

                    char currentTargetCharacter = targetSubstring[targetCharacterIndex];

                    if (currentSourceCharacter == currentTargetCharacter || isReplacementAllowed[currentTargetCharacter, currentSourceCharacter])
                    {
                        continue;
                    }

                    isCurrentSubstringMatch = false;
                    break;
                }

                if (isCurrentSubstringMatch)
                {
                    return true;
                }
            }

            return false;
        }
    }
}