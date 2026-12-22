public class Solution {
    public int MaxProfit(int[] prices) {
       int maxProfit = 0;
       int buy = prices[0];
        for(int i = 1; i < prices.Length; i++){
            if (prices[i] < buy) {
                buy = prices[i];
            }

            int currentProfit = prices[i] - buy;

            if (currentProfit > maxProfit) {
                maxProfit = currentProfit;
            }
        }
        return maxProfit;
        
    }
}
