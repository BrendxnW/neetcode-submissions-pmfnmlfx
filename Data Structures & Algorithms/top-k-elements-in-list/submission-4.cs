public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {

        Dictionary<int, int> seen = new();
        int[] mostElement = new int[k];

        foreach (int num in nums) {
            seen[num] = seen.GetValueOrDefault(num, 0) + 1;
        }

        while (k > 0) {
            int maxK = seen.MaxBy(pair => pair.Value).Key;
            mostElement[k - 1] = maxK;
            seen.Remove(maxK);
            k--;
        }
        return mostElement;
    }
}
