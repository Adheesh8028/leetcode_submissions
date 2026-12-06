public class Solution {
    public List<List<string>> Partition(string s) {
        List<List<string>> result  = new List<List<string>>();
        List<string> current = new List<string>();
        BackTrack(s,0,current,result);
        return result;

    }
    private void BackTrack(string s, int start, List<string> current, List<List<string>> result){
        if(s.Length == start){
            result.Add(new List<string>(current));
            return;
        }
        for(int end = start; end < s.Length; end++){
          string substring = s.Substring(start, end-start+1);

          if(IsPalindrome(substring)){
            current.Add(substring);
            BackTrack(s,end+1,current,result);
            current.RemoveAt(current.Count - 1);
          }
        }
    }

    private bool IsPalindrome(string s){
        int left = 0;
        int right = s.Length -1;

        while(left < right){
            if(s[left] != s[right]){
                return false;
            }
            left++;
            right--;
        }
        return true;
    }
}
