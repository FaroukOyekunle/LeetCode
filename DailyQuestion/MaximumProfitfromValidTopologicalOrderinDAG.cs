using System;

namespace DailyQuestion
{
    public class MaximumProfitfromValidTopologicalOrderinDAG
    {
        public int MaxProfit(int totalNodeCount, int[][] dependencyEdges, int[] nodeScores)
        {
            int totalPossibleSubsets = 1 << totalNodeCount;

            int[] prerequisiteMaskByNode = new int[totalNodeCount];

            foreach (int[] dependencyEdge in dependencyEdges)
            {
                int prerequisiteNode = dependencyEdge[0];
                int dependentNode = dependencyEdge[1];

                prerequisiteMaskByNode[dependentNode] |= 1 << prerequisiteNode;
            }

            int[] maximumProfitByProcessedMask = new int[totalPossibleSubsets];

            Array.Fill(maximumProfitByProcessedMask, -1);

            maximumProfitByProcessedMask[0] = 0;

            for (int processedNodesMask = 0; processedNodesMask < totalPossibleSubsets; processedNodesMask++)
            {
                if (maximumProfitByProcessedMask[processedNodesMask] == -1)
                {
                    continue;
                }

                int nextProcessingPosition = BitOperations.PopCount((uint)processedNodesMask) + 1;

                for (int currentNode = 0; currentNode < totalNodeCount; currentNode++)
                {
                    int currentNodeBitMask = 1 << currentNode;

                    if ((processedNodesMask & currentNodeBitMask) != 0)
                    {
                        continue;
                    }

                    bool areAllPrerequisitesProcessed = (prerequisiteMaskByNode[currentNode] & processedNodesMask) == prerequisiteMaskByNode[currentNode];

                    if (!areAllPrerequisitesProcessed)
                    {
                        continue;
                    }

                    int updatedProcessedNodesMask = processedNodesMask | currentNodeBitMask;

                    int candidateProfit = maximumProfitByProcessedMask[processedNodesMask] + nodeScores[currentNode] * nextProcessingPosition;

                    maximumProfitByProcessedMask[updatedProcessedNodesMask] = Math.Max(maximumProfitByProcessedMask[updatedProcessedNodesMask], candidateProfit);
                }
            }

            return maximumProfitByProcessedMask[totalPossibleSubsets - 1];
        }
    }
}