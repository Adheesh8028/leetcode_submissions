public class Solution {
    public bool Exist(char[][] board, string word) {
       int row = board.Length;
       int col = board[0].Length;

       for(int r = 0; r < board.Length; r++){
          for(int c = 0; c < board[0].Length; c++){
            if(BackTrack(board,word,r,c,0)){
                return true;
            }
          }
       }
       return false; 
    }
    private bool BackTrack(char[][] board, string word, int r, int c, int index){
        if(word.Length == index){
            return true;
        }
        if(r < 0 || c < 0 || r >= board.Length || c >= board[0].Length || board[r][c] != word[index]){
            return false;
        }
        char temp = board[r][c];
        board[r][c] = '#';

        bool found = BackTrack(board,word,r+1,c,index+1)||
                     BackTrack(board,word,r-1,c,index+1)||
                     BackTrack(board,word,r,c+1,index+1)||
                     BackTrack(board,word,r,c-1,index+1);
        board[r][c] = temp;
        return found;
    }
}
