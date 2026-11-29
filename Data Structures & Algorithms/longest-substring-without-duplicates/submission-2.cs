public class Solution {
    public int LengthOfLongestSubstring(string s) {
        HashSet<char> seen = new();
        int counter = 0;
        int l = 0;
        
        for (int r = 0; r < s.Length; r++) {

            while (seen.Contains(s[r])) {
                seen.Remove(s[l]);
                l++;
            }

            seen.Add(s[r]);
            counter = Math.Max(counter, r - l + 1);
        }
        return counter;

    }
}
