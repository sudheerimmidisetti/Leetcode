public class Solution {
    public string ReplaceDigits(string s) {
        char[] res = s.ToCharArray();

        for (int i = 1; i < res.Length; i += 2)
            res[i] = (char)(res[i - 1] + (res[i] - '0'));
        
        return new string(res);
    }
}