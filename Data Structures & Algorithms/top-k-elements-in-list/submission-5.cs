public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> seen = new();
        int[] res = new int[k];

        foreach(int num in nums){
            seen[num] = seen.GetValueOrDefault(num, 0) + 1;
        }

        while (k > 0) {
            int maxValue = seen.MaxBy(pair => pair.Value).Key;
            res[k - 1] = maxValue;
            seen.Remove(maxValue);
            k--;
        }
        return res;
    }
}
