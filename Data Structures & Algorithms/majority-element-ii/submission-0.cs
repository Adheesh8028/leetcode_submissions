public class Solution {
    public List<int> MajorityElement(int[] nums) {
       Dictionary<int,int> store = new Dictionary<int,int>();
        List<int> result = new List<int>();
       for(int i = 0; i < nums.Length; i++){
        if(store.ContainsKey(nums[i])){
            store[nums[i]]++;
        }
        else{
            store.Add(nums[i],1);
        }
       }
       foreach (var item in store) {
            if (item.Value > nums.Length / 3) {
                result.Add(item.Key);
            }
        }
       return result; 
       
    }
}