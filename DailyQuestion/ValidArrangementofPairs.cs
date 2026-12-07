using System;
using System.Collections.Generic;

namespace DailyQuestion
{
    public class ResultingStringAfterAdjacentRemovals
    {
        public int[][] ValidArrangement(int[][] pairs)
        {
            Dictionary<int, Stack<int>> outgoingEdgesByVertex = new Dictionary<int, Stack<int>>();

            Dictionary<int, int> incomingEdgeCountByVertex = new Dictionary<int, int>();

            Dictionary<int, int> outgoingEdgeCountByVertex = new Dictionary<int, int>();

            foreach (int[] currentPair in pairs)
            {
                int startingVertex = currentPair[0];
                int endingVertex = currentPair[1];

                if (!outgoingEdgesByVertex.ContainsKey(startingVertex))
                {
                    outgoingEdgesByVertex[startingVertex] = new Stack<int>();
                }

                outgoingEdgesByVertex[startingVertex].Push(endingVertex);

                outgoingEdgeCountByVertex[startingVertex] = outgoingEdgeCountByVertex.GetValueOrDefault(startingVertex, 0) + 1;

                incomingEdgeCountByVertex[endingVertex] = incomingEdgeCountByVertex.GetValueOrDefault(endingVertex, 0) + 1;
            }

            int eulerianPathStartingVertex = pairs[0][0];

            foreach (int currentVertex in outgoingEdgeCountByVertex.Keys)
            {
                int currentVertexOutgoingEdgeCount = outgoingEdgeCountByVertex[currentVertex];

                int currentVertexIncomingEdgeCount = incomingEdgeCountByVertex.GetValueOrDefault(currentVertex, 0);

                if (currentVertexOutgoingEdgeCount - currentVertexIncomingEdgeCount == 1)
                {
                    eulerianPathStartingVertex = currentVertex;
                    break;
                }
            }

            Stack<int> verticesAwaitingTraversal = new Stack<int>();
            List<int> verticesInEulerianPath = new List<int>();

            verticesAwaitingTraversal.Push(eulerianPathStartingVertex);

            while (verticesAwaitingTraversal.Count > 0)
            {
                int currentVertex = verticesAwaitingTraversal.Peek();

                if (outgoingEdgesByVertex.ContainsKey(currentVertex) && outgoingEdgesByVertex[currentVertex].Count > 0)
                {
                    int nextVertex = outgoingEdgesByVertex[currentVertex].Pop();

                    verticesAwaitingTraversal.Push(nextVertex);
                }
                else
                {
                    verticesInEulerianPath.Add(verticesAwaitingTraversal.Pop());
                }
            }

            verticesInEulerianPath.Reverse();

            int[][] validArrangement = new int[pairs.Length][];

            for (int pairIndex = 0; pairIndex < pairs.Length; pairIndex++)
            {
                validArrangement[pairIndex] = new int[]
                {
                    verticesInEulerianPath[pairIndex],
                    verticesInEulerianPath[pairIndex + 1]
                };
            }

            return validArrangement;
        }
    }
}