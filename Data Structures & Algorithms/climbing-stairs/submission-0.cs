public class Solution {
    public int ClimbStairs(int n) {     
       int first = 1;
       int second = 2;

       if(n <= 2)return n;
       for(int i = 3; i <= n; i++){
        int current = first + second;
        first = second;
        second = current;
       } 
       return second;

    }
}
