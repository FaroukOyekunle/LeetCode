using System;
using System.Collections.Generic;

namespace DailyQuestion
{
	public class ReplaceElementsinanArray
	{
		public int[] ArrayChange(int[] numbers, int[][] replacementOperations)
		{
			Dictionary<int, int> indexByNumber = new Dictionary<int, int>();

			for (int currentIndex = 0; currentIndex < numbers.Length; currentIndex++)
			{
				int currentNumber = numbers[currentIndex];

				indexByNumber[currentNumber] = currentIndex;
			}

			foreach (int[] replacementOperation in replacementOperations)
			{
				int originalNumber = replacementOperation[0];
				int replacementNumber = replacementOperation[1];

				int indexOfOriginalNumber = indexByNumber[originalNumber];

				numbers[indexOfOriginalNumber] = replacementNumber;

				indexByNumber.Remove(originalNumber);
				indexByNumber[replacementNumber] = indexOfOriginalNumber;
			}

			return numbers;
		}
	}
}