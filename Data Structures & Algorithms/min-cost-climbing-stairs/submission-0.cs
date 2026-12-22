public class Solution {
    public int MinCostClimbingStairs(int[] cost) {
        int prev1 = 0;
        int prev2 = 0;

        for(int i = 2; i <= cost.Length; i++){
            int current = Math.Min(prev1 + cost[i -1], prev2 + cost[i-2]);
            prev2 = prev1;
            prev1 = current;
        }
        return prev1;
    }
}
