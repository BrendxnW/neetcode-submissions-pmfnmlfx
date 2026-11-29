public class Solution {
    public int FindMin(int[] nums) {
        int minRes = nums[0];

        foreach (int num in nums) {
            if (num > minRes) {
                continue;
            }
            minRes = num;
        }
        return minRes;

    }
}
