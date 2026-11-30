public class Solution {
    public int MaxArea(int[] heights) {


        int l = 0, r = heights.Length - 1;
        int maxHeight = 0;

        while (l < r) {
            int height = (r - l) * Math.Min(heights[l], heights[r]);
            maxHeight = Math.Max(maxHeight, height);

            if (heights[l] < heights[r]) {
                l++;
            }
            else {
                r--;
            }


        }
        return maxHeight;

    }
}
