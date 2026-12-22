public class Solution {
    public int MajorityElement(int[] nums) {
        Dictionary<int,int> set = new Dictionary<int,int>();
        int count = 0;

        for(int i = 0; i < nums.Length; i++){
            if(set.ContainsKey(nums[i])){
               set[nums[i]]++;
            }
            else{
                set.Add(nums[i], 1);
            }
        }
        int key = set.OrderByDescending(x => x.Value).First().Key;
        return key;

    }
}