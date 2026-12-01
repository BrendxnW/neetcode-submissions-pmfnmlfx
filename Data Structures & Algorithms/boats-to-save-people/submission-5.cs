public class Solution {
    public int NumRescueBoats(int[] people, int limit) {

        int l = 0, r = people.Length - 1, boats = 0;
        Array.Sort(people);

        while (l <= r) {
            if (people[r] == limit || people[l] + people[r] > limit) {
                r--;
                boats++;
            }

            else {
                l++;
                r--;
                boats++;
            }
        }
        return boats;

    }
}