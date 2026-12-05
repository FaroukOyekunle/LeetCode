using System;
using System.Collections.Generic;

namespace DailyQuestion
{
    public class ResultingStringAfterAdjacentRemovals
    {m
        public string ResultingString(string inputString)
        {
            Stack<char> remainingCharacters = new Stack<char>();

            foreach (char currentCharacter in inputString)
            {
                if (remainingCharacters.Count > 0)
                {
                    char previousCharacter = remainingCharacters.Peek();

                    int alphabetPositionDifference = Math.Abs(currentCharacter - previousCharacter);

                    bool areAdjacentAlphabetCharacters = alphabetPositionDifference == 1 || alphabetPositionDifference == 25;

                    if (areAdjacentAlphabetCharacters)
                    {
                        remainingCharacters.Pop();
                        continue;
                    }
                }

                remainingCharacters.Push(currentCharacter);
            }

            return new string(remainingCharacters.Reverse().ToArray());
        }
    }
}