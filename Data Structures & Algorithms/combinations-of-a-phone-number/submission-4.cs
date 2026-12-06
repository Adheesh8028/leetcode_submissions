public class Solution {
    public List<string> LetterCombinations(string digits) {
        List<string> result  = new List<string>();
        if (digits.Length == 0) {
         return result;
        }
         string[] phone = {
            "","","abc","def",
            "ghi","jkl","mno",
            "pqrs","tuv","wxyz"
         };
        BackTrack(digits, phone, 0, "", result);
        return result;
    }
    private void BackTrack(string digits,string[] phone, int index, string current, List<string> result){

        if(index == digits.Length){
            result.Add(current);
            return;
        }
        string letters = phone[digits[index] - '0'];
        foreach(char ch in letters){
            BackTrack(digits, phone, index+1, current+ch,result);
        }
    }
}
