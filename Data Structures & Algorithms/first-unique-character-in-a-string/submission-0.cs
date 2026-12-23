public class Solution {
    public int FirstUniqChar(string s) {
        Dictionary<char,int> hashSet = new Dictionary<char,int>();

        for(int i = 0; i < s.Length; i++){
            if(hashSet.ContainsKey(s[i])){
                hashSet[s[i]]++;
            }
            else{
            hashSet.Add(s[i],1);
            }
        }
        for(int i=0; i < s.Length; i++){
            if(hashSet[s[i]]== 1){
                return i;            
            }
        }
        return -1;
    }
}