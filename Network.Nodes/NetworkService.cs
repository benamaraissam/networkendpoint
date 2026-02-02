using System;
using System.Collections.Concurrent;
using System.Linq;

namespace Network.Nodes
{
    public class NetworkService
    {
        private ConcurrentDictionary<int, int> _cache = new ConcurrentDictionary<int, int>();
        private int[] _cachedFromIds = null;
        private int[] _cachedToIds = null;

        /// <summary>
        /// Find Network EndPoint
        /// </summary>
        /// <param name="startNodeId"></param>
        /// <param name="fromIds"></param>
        /// <param name="toIds"></param>
        /// <returns name="lastIndex"></returns>
        public int FindNetworkEndPoint(int startNodeId, int[] fromIds, int[] toIds)
        {
            // Invalidate cache if network topology has changed
            if (!TopologyHasChanged(fromIds, toIds))
            {
                // Try to get cached result first
                if (_cache.TryGetValue(startNodeId, out int cachedResult))
                {
                    return cachedResult;
                }
            }
            else
            {
                // Clear cache when topology changes
                _cache.Clear();
                _cachedFromIds = fromIds;
                _cachedToIds = toIds;
            }

            // Calculate result
            int result = CalculateEndPoint(startNodeId, fromIds, toIds);

            // Add to cache with size limit
            if (_cache.Count < 1000)
            {
                _cache.TryAdd(startNodeId, result);
            }

            return result;
        }

        private bool TopologyHasChanged(int[] fromIds, int[] toIds)
        {
            // Check if either array is null or different reference
            if (fromIds == null || toIds == null)
                return true;

            if (_cachedFromIds == null || _cachedToIds == null)
                return true;

            // Check if lengths are different
            if (fromIds.Length != _cachedFromIds.Length || toIds.Length != _cachedToIds.Length)
                return true;

            // Check if content is different
            for (int i = 0; i < fromIds.Length; i++)
            {
                if (fromIds[i] != _cachedFromIds[i] || toIds[i] != _cachedToIds[i])
                    return true;
            }

            return false;
        }

        private int CalculateEndPoint(int startNodeId, int[] fromIds, int[] toIds)
        {
            // Index Of StartNodeId from fromIds
            var startNodeIndex = Array.FindIndex(fromIds, value => value == startNodeId);

            // If Not Found StartNodeId
            if (startNodeIndex < 0)
            {
                return startNodeId;
            }

            // Get NextNodeId from toIds
            var nextNodeId = toIds[startNodeIndex];

            // Check for NextNodeIndex index from fromIds
            var nextNodeIndex = Array.FindIndex(fromIds, value => value == nextNodeId);

            // Check If Recursive loop
            if (nextNodeIndex > 0 && toIds[nextNodeIndex] == startNodeId)
            {
                return nextNodeId;
            }

            // Recursive call with next node
            var lastNodeId = CalculateEndPoint(nextNodeId, fromIds, toIds);

            return lastNodeId;
        }
    }
}
