using System;
using System.Collections.Generic;

namespace DailyQuestion
{
    public class SortItemsbyGroupsRespectingDependencies
    {
        public int[] SortItems(int totalNumberOfItems, int totalNumberOfGroups, int[] groupIdByItem, IList<IList<int>> prerequisiteItemsByItem)
        {
            int nextAvailableGroupId = totalNumberOfGroups;

            for (int itemIndex = 0; itemIndex < totalNumberOfItems; itemIndex++)
            {
                if (groupIdByItem[itemIndex] == -1)
                {
                    groupIdByItem[itemIndex] = nextAvailableGroupId;
                    nextAvailableGroupId++;
                }
            }

            int totalNumberOfGroupsIncludingNewGroups = nextAvailableGroupId;

            List<int>[] itemDependencyGraph = new List<int>[totalNumberOfItems];
            List<int>[] groupDependencyGraph = new List<int>[totalNumberOfGroupsIncludingNewGroups];

            for (int itemIndex = 0; itemIndex < totalNumberOfItems; itemIndex++)
            {
                itemDependencyGraph[itemIndex] = new List<int>();
            }

            for (int groupIndex = 0; groupIndex < totalNumberOfGroupsIncludingNewGroups; groupIndex++)
            {
                groupDependencyGraph[groupIndex] = new List<int>();
            }

            int[] itemInDegreeByItem = new int[totalNumberOfItems];

            int[] groupInDegreeByGroup = new int[totalNumberOfGroupsIncludingNewGroups];

            for (int currentItemIndex = 0; currentItemIndex < totalNumberOfItems; currentItemIndex++)
            {
                foreach (int prerequisiteItemIndex in prerequisiteItemsByItem[currentItemIndex])
                {
                    int prerequisiteItemGroupId = groupIdByItem[prerequisiteItemIndex];

                    int currentItemGroupId = groupIdByItem[currentItemIndex];

                    itemDependencyGraph[prerequisiteItemIndex].Add(currentItemIndex);
                    itemInDegreeByItem[currentItemIndex]++;

                    if (prerequisiteItemGroupId != currentItemGroupId)
                    {
                        groupDependencyGraph[prerequisiteItemGroupId].Add(currentItemGroupId);

                        groupInDegreeByGroup[currentItemGroupId]++;
                    }
                }
            }

            List<int> sortedGroupIds = TopologicalSort(groupDependencyGraph, groupInDegreeByGroup, totalNumberOfGroupsIncludingNewGroups);

            if (sortedGroupIds.Count != totalNumberOfGroupsIncludingNewGroups)
            {
                return Array.Empty<int>();
            }

            List<int> sortedItemIndices = TopologicalSort(itemDependencyGraph, itemInDegreeByItem, totalNumberOfItems);

            if (sortedItemIndices.Count != totalNumberOfItems)
            {
                return Array.Empty<int>();
            }

            List<int>[] sortedItemsByGroup = new List<int>[totalNumberOfGroupsIncludingNewGroups];

            for (int groupIndex = 0; groupIndex < totalNumberOfGroupsIncludingNewGroups; groupIndex++)
            {
                sortedItemsByGroup[groupIndex] = new List<int>();
            }

            foreach (int sortedItemIndex in sortedItemIndices)
            {
                int assignedGroupId = groupIdByItem[sortedItemIndex];

                sortedItemsByGroup[assignedGroupId].Add(sortedItemIndex);
            }

            List<int> finalSortedItemOrder = new List<int>(totalNumberOfItems);

            foreach (int sortedGroupId in sortedGroupIds)
            {
                finalSortedItemOrder.AddRange(sortedItemsByGroup[sortedGroupId]);
            }

            return finalSortedItemOrder.ToArray();
        }

        private List<int> TopologicalSort(List<int>[] dependencyGraph, int[] inDegreeByNode, int totalNumberOfNodes)
        {
            Queue<int> nodesWithNoUnresolvedPrerequisites = new Queue<int>();

            for (int nodeIndex = 0; nodeIndex < totalNumberOfNodes; nodeIndex++)
            {
                if (inDegreeByNode[nodeIndex] == 0)
                {
                    nodesWithNoUnresolvedPrerequisites.Enqueue(nodeIndex);
                }
            }

            List<int> topologicallySortedNodes = new List<int>(totalNumberOfNodes);

            while (nodesWithNoUnresolvedPrerequisites.Count > 0)
            {
                int currentNodeIndex = nodesWithNoUnresolvedPrerequisites.Dequeue();

                topologicallySortedNodes.Add(currentNodeIndex);

                foreach (int dependentNodeIndex in dependencyGraph[currentNodeIndex])
                {
                    inDegreeByNode[dependentNodeIndex]--;

                    if (inDegreeByNode[dependentNodeIndex] == 0)
                    {
                        nodesWithNoUnresolvedPrerequisites.Enqueue(dependentNodeIndex);
                    }
                }
            }

            return topologicallySortedNodes;
        }
    }
}