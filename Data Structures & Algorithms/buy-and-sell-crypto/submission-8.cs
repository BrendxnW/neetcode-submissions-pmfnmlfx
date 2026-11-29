public class Solution {
    public int MaxProfit(int[] prices){

        int profit = 0;
        int l = 0;

        for (int r = 1; r < prices.Length; r++) {
            if (prices[l] > prices[r]) {
                l = r;
            }
            int currentProfit = prices[r] - prices[l];
            profit = Math.Max(profit, currentProfit);
        }
        return profit;

    }
}
