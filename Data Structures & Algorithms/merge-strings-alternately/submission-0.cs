public class Solution {
    public string MergeAlternately(string word1, string word2) {
        
        List<char> merge = new List<char>();
        int n1 = word1.Length;
        int n2 = word2.Length;
        int n = 0;
        string result = "";
        if(n1 > n2){
            n = n1;
        }
        else{
            n = n2;
        }
        for(int i = 0; i < n; i++){
            if(i < word1.Length){
                merge.Add(word1[i]);
            }
            if(i < word2.Length){
            merge.Add(word2[i]);
            }
        }
         result = new string(merge.ToArray());
         return result;
        
    }
}