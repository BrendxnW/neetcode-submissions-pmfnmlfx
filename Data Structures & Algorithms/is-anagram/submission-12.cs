public class Solution {
    public bool IsAnagram(string s, string t) {

        Dictionary<char, int> seenS = new();
        Dictionary<char, int> seenT = new();

        foreach (char c in s) {
            seenS[c] = seenS.GetValueOrDefault(c, 0) + 1;
        }

        foreach (char c in t) {
            seenT[c] = seenT.GetValueOrDefault(c, 0) + 1;
        }

        foreach (char c in seenS.Keys) {
            if (seenT.ContainsKey(c) && seenT[c] == seenS[c] && seenT.Count == seenS.Count) {
                continue;
            }
            else {
                return false;
            }
        }
        return true;

    }
}
