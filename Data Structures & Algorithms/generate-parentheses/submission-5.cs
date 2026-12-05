public class Solution
{
    List<string> result = new List<string>();
    char[] buffer;
    int n;

    public List<string> GenerateParenthesis(int n)
    {
        this.n = n;
        buffer = new char[2 * n];

        BackTrack(0, 0, 0);

        return result;
    }

    void BackTrack(int index, int open, int close)
    {
        if (index == 2 * n)
        {
            result.Add(new string(buffer));
            return;
        }

        if (open < n)
        {
            buffer[index] = '(';
            BackTrack(index + 1, open + 1, close);
        }

        if (close < open)
        {
            buffer[index] = ')';
            BackTrack(index + 1, open, close + 1);
        }
    }
}