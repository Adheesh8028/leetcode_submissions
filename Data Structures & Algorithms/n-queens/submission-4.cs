public class Solution {
    public List<List<string>> SolveNQueens(int n) {
        List<List<string>> result = new List<List<string>>();

        char[][] board = new char[n][];
        for(int i = 0; i < n; i++){
            board[i] = new char[n];
            Array.Fill(board[i],'.');
        }
        BackTrack(0,board,result,n);
        return result;
    }
   private void BackTrack(int row, char[][] board, List<List<string>> result, int n){
    if(row == n){
        List<string> solution = new List<string>();
        for(int i = 0; i < n; i++){
            solution.Add(new string(board[i]));
        }
        result.Add(solution);
        return;
    }
    
    for(int col = 0; col <n; col++){
        if(IsSafe(row,col,board,n)){
            board[row][col] = 'Q';
            BackTrack(row+1, board,result,n);
            board[row][col] = '.';
        }
    }

   }
   private bool IsSafe(int row, int col, char[][] board, int n){
    for(int i = 0; i < row; i ++){
        if(board[i][col] == 'Q')
        return false;
    }

    int r = row - 1;
    int c = col - 1;
    while(r >= 0 && c >= 0){
        if(board[r][c] == 'Q')
        return false;

        r --;
        c --;
    }
    r = row - 1;
    c = col + 1;
     
     while(r >= 0 && c < n){
        if(board[r][c] ==  'Q')
        return false;

        r--;
        c++;
     }
     return true;
   }
}
