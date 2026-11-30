class Solution:
    def groupAnagrams(self, strs: List[str]) -> List[List[str]]:

        seen = {}

        for word in strs:
            code = [0] * 26

            for c in word:
                index = ord(c) - ord('a')
                code[index] += 1

            seen[tuple(code)] = seen.get(tuple(code), []) + [word]

        return list(seen.values())