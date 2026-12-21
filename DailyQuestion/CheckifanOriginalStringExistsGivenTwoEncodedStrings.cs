using System;
using System.Collections.Generic;

namespace DailyQuestion
{
    public class CheckIfStringIsaPrefixofArray
    {
        public bool PossiblyEquals(string firstEncodedString, string secondEncodedString)
        {
            Dictionary<(int FirstStringIndex, int SecondStringIndex, int UnmatchedLengthDifference), bool> matchingResultByState = new();

            return CanMatchEncodedStrings(0, 0, 0);

            bool CanMatchEncodedStrings(int firstStringIndex, int secondStringIndex, int unmatchedLengthDifference)
            {
                var currentMatchingState = (firstStringIndex, secondStringIndex, unmatchedLengthDifference);

                if (matchingResultByState.TryGetValue(currentMatchingState, out bool cachedMatchingResult))
                {
                    return cachedMatchingResult;
                }

                if (firstStringIndex == firstEncodedString.Length && secondStringIndex == secondEncodedString.Length)
                {
                    return unmatchedLengthDifference == 0;
                }

                if (firstStringIndex < firstEncodedString.Length && char.IsDigit(firstEncodedString[firstStringIndex]))
                {
                    int decodedCharacterCount = 0;

                    for (int currentDigitEndIndex = firstStringIndex; currentDigitEndIndex < firstEncodedString.Length && char.IsDigit(firstEncodedString[currentDigitEndIndex]); currentDigitEndIndex++)
                    {
                        decodedCharacterCount = decodedCharacterCount * 10 + (firstEncodedString[currentDigitEndIndex] - '0');

                        if (CanMatchEncodedStrings(currentDigitEndIndex + 1, secondStringIndex, unmatchedLengthDifference + decodedCharacterCount))
                        {
                            return matchingResultByState[currentMatchingState] = true;
                        }
                    }
                }

                if (secondStringIndex < secondEncodedString.Length && char.IsDigit(secondEncodedString[secondStringIndex]))
                {
                    int decodedCharacterCount = 0;

                    for (int currentDigitEndIndex = secondStringIndex; currentDigitEndIndex < secondEncodedString.Length && char.IsDigit(secondEncodedString[currentDigitEndIndex]); currentDigitEndIndex++)
                    {
                        decodedCharacterCount = decodedCharacterCount * 10 + (secondEncodedString[currentDigitEndIndex] - '0');

                        if (CanMatchEncodedStrings(firstStringIndex, currentDigitEndIndex + 1, unmatchedLengthDifference - decodedCharacterCount))
                        {
                            return matchingResultByState[currentMatchingState] = true;
                        }
                    }
                }

                if (unmatchedLengthDifference > 0)
                {
                    if (secondStringIndex < secondEncodedString.Length && char.IsLetter(secondEncodedString[secondStringIndex]))
                    {
                        return matchingResultByState[currentMatchingState] = CanMatchEncodedStrings(firstStringIndex, secondStringIndex + 1, unmatchedLengthDifference - 1);
                    }
                }
                else if (unmatchedLengthDifference < 0)
                {
                    if (firstStringIndex < firstEncodedString.Length && char.IsLetter(firstEncodedString[firstStringIndex]))
                    {
                        return matchingResultByState[currentMatchingState] = CanMatchEncodedStrings(firstStringIndex + 1, secondStringIndex, unmatchedLengthDifference + 1);
                    }
                }
                else if (firstStringIndex < firstEncodedString.Length && secondStringIndex < secondEncodedString.Length && char.IsLetter(firstEncodedString[firstStringIndex]) && firstEncodedString[firstStringIndex] == secondEncodedString[secondStringIndex])
                {
                    return matchingResultByState[currentMatchingState] = CanMatchEncodedStrings(firstStringIndex + 1, secondStringIndex + 1, 0);
                }

                return matchingResultByState[currentMatchingState] = false;
            }
        }
    }
}