public class Solution {
    public int RemoveElement(int[] nums, int val) {
        int counter = 0;

        foreach (int num in nums) {
            if (num != val) {
                nums[counter] = num;
                counter++;
            }
        }
        return counter;
    }
}