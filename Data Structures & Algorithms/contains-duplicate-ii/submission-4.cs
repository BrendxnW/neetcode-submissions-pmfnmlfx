public class Solution {
    public bool ContainsNearbyDuplicate(int[] nums, int k) {
        Dictionary<int, int> seen = new();

        for (int i = 0; i < nums.Length; i++) {
            if (!seen.ContainsKey(nums[i])) {
                seen[nums[i]] = seen.GetValueOrDefault(nums[i], i);
                continue;
            }
            if (Math.Abs(seen[nums[i]] - i) <= k) {
                return true;
            }

            else{
                seen[nums[i]] = i;
            }

        }
        return false;

    }
}