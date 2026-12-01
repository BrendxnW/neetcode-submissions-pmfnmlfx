public class Solution {
    public int LengthOfLongestSubstring(string s) {

        HashSet<char> seen = new();

        int l = 0;
        int maxCount = 0;

        for (int r = 0; r < s.Length; r++) {
            while (seen.Contains(s[r])) {
                seen.Remove(s[l]);                
                l++;
            }
            seen.Add(s[r]);
            maxCount = Math.Max(maxCount, r - l + 1);
        }

        return maxCount;
    }
}
