using System;

namespace DailyQuestion
{
    public class ProcessRestrictedFriendRequests
    {
        public bool[] FriendRequests(int totalNumberOfPeople, int[][] friendshipRestrictions, int[][] friendshipRequests)
        {
            int[] parentByPerson = new int[totalNumberOfPeople];
            int[] groupRankByRoot = new int[totalNumberOfPeople];

            for (int personIndex = 0; personIndex < totalNumberOfPeople; personIndex++)
            {
                parentByPerson[personIndex] = personIndex;
            }

            bool[] friendshipRequestResults = new bool[friendshipRequests.Length];

            for (int friendshipRequestIndex = 0; friendshipRequestIndex < friendshipRequests.Length; friendshipRequestIndex++)
            {
                int[] currentFriendshipRequest = friendshipRequests[friendshipRequestIndex];

                int requestedPersonA = currentFriendshipRequest[0];
                int requestedPersonB = currentFriendshipRequest[1];

                int rootGroupOfPersonA = Find(requestedPersonA, parentByPerson);
                int rootGroupOfPersonB = Find(requestedPersonB, parentByPerson);

                if (rootGroupOfPersonA == rootGroupOfPersonB)
                {
                    friendshipRequestResults[friendshipRequestIndex] = true;
                    continue;
                }

                bool wouldViolateFriendshipRestriction = false;

                foreach (int[] currentRestriction in friendshipRestrictions)
                {
                    int restrictedPersonA = currentRestriction[0];
                    int restrictedPersonB = currentRestriction[1];

                    int rootGroupOfRestrictedPersonA = Find(restrictedPersonA, parentByPerson);

                    int rootGroupOfRestrictedPersonB = Find(restrictedPersonB, parentByPerson);

                    bool restrictionConnectsRequestedGroups = (rootGroupOfRestrictedPersonA == rootGroupOfPersonA && rootGroupOfRestrictedPersonB == rootGroupOfPersonB) || (rootGroupOfRestrictedPersonA == rootGroupOfPersonB && rootGroupOfRestrictedPersonB == rootGroupOfPersonA);

                    if (restrictionConnectsRequestedGroups)
                    {
                        wouldViolateFriendshipRestriction = true;
                        break;
                    }
                }

                if (wouldViolateFriendshipRestriction)
                {
                    friendshipRequestResults[friendshipRequestIndex] = false;
                }
                else
                {
                    Union(rootGroupOfPersonA, rootGroupOfPersonB, parentByPerson, groupRankByRoot);

                    friendshipRequestResults[friendshipRequestIndex] = true;
                }
            }

            return friendshipRequestResults;
        }

        private int Find(int person, int[] parentByPerson)
        {
            if (parentByPerson[person] != person)
            {
                parentByPerson[person] = Find(parentByPerson[person], parentByPerson);
            }

            return parentByPerson[person];
        }

        private void Union(int rootGroupOfPersonA, int rootGroupOfPersonB, int[] parentByPerson, int[] groupRankByRoot)
        {
            if (groupRankByRoot[rootGroupOfPersonA] < groupRankByRoot[rootGroupOfPersonB])
            {
                parentByPerson[rootGroupOfPersonA] = rootGroupOfPersonB;
            }
            else if (groupRankByRoot[rootGroupOfPersonA] > groupRankByRoot[rootGroupOfPersonB])
            {
                parentByPerson[rootGroupOfPersonB] = rootGroupOfPersonA;
            }
            else
            {
                parentByPerson[rootGroupOfPersonB] = rootGroupOfPersonA;
                groupRankByRoot[rootGroupOfPersonA]++;
            }
        }

    }
}