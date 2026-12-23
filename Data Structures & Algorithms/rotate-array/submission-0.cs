public class Solution {
    public void Rotate(int[] nums, int k) {

      int n = nums.Length;
      if(n == 0)return;
      k = k%n;

      Reverse(nums, 0, n-1);
      Reverse(nums, 0, k-1);
      Reverse(nums, k, n-1);

    }
    public void Reverse(int[] nums, int left, int right){
      while(left <= right){
        int temp = nums[left];
        nums[left] = nums[right];
        nums[right] = temp;
        left++;
        right--;
      }
    }
}