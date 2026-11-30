class Solution:
    def isAnagram(self, s: str, t: str) -> bool:
        seen_s = {}
        seen_t = {}

        if len(s) != len(t):
            return False

        for l in s:
            seen_s[l] = seen_s.get(l, 0) + 1

        for l in t:
            seen_t[l] = seen_t.get(l, 0) + 1

        for letter in seen_s:
            if letter not in seen_t or seen_s[letter] != seen_t[letter]:
                return False

        return True