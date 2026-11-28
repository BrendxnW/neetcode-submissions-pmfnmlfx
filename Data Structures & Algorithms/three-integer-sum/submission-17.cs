public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {

        Array.Sort(nums);
        List<List<int>> res = new();

        for (int i = 0; i < nums.Length; i++){
            int l = i + 1, r = nums.Length - 1;

            if (i > 0 && nums[i] == nums[i - 1]) {
                continue;
            }

            while (l < r){
                int sum = nums[l] + nums[r] + nums[i];
                
                if (sum > 0) {
                    r--;
                }
                else if(sum < 0) {
                    l++;
                }
                else{
                    res.Add(new List<int> {nums[l], nums[r], nums[i]});
                    l++;
                    r--;
                    while (l < r && nums[l] == nums[l - 1]){
                        l++;
                    }
                    while (r > l && nums[r] == nums[r + 1]){
                        r--;
                    }
                }

            }
        }
        return res;

    }
}
