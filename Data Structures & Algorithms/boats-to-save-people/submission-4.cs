public class Solution {
    public int NumRescueBoats(int[] people, int limit) {
        
        int res = 0, l = 0, r = people.Length - 1;
        Array.Sort(people);


        while (l <= r) {
            if (people[r] == limit){
                r--;
                res++;
            }
            else if (people[l] + people[r] <= limit){
                res++;
                l++;
                r--;
            }
            else {
                res++;
                r--;
            }

        }
        return res;
    }
}