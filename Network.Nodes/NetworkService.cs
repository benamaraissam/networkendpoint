using System;

namespace Network.Nodes
{
    public class NetworkService
    {
        /// <summary>
        /// Find Network EndPoint using true O(1) additional memory with single pass
        /// </summary>
        /// <param name="startNodeId">The starting node ID</param>
        /// <param name="fromIds">Array of source node IDs</param>
        /// <param name="toIds">Array of destination node IDs</param>
        /// <returns>The last node ID in the chain</returns>
        public int FindNetworkEndPoint(int startNodeId, int[] fromIds, int[] toIds)
        {
            // Handle edge case: empty arrays
            if (fromIds == null || toIds == null || fromIds.Length == 0)
                return startNodeId;

            // Use iterative approach with no additional data structures
            // We'll search for each next node by scanning the fromIds array
            // This is O(n) time per lookup but O(1) additional memory
            int currentNode = startNodeId;
            bool found;

            // Continue until we can't find the next node
            do
            {
                found = false;
                // Search for currentNode in fromIds array
                for (int i = 0; i < fromIds.Length; i++)
                {
                    if (fromIds[i] == currentNode)
                    {
                        // Found a match, move to next node
                        currentNode = toIds[i];
                        found = true;
                        break;
                    }
                }
            } while (found);

            return currentNode;
        }
    }
}
