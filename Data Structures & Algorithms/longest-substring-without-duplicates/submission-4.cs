public class Solution {
    public int LengthOfLongestSubstring(string s) {
      HashSet<char> hashSet = new HashSet<char>();
      int left = 0;
      int maxLength = 0;

      for(int right = 0; right < s.Length; right++){

        while(hashSet.Contains(s[right])){
            hashSet.Remove(s[left]);
            left++;
        }
        hashSet.Add(s[right]);
      
      maxLength = Math.Max(maxLength, right-left + 1);
      }
      return maxLength;
    }
}
