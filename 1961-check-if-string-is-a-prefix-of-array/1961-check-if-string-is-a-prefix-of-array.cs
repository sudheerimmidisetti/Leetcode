public class Solution {
    public bool IsPrefixString(string s, string[] words) {
        string prefStr = "";
        foreach (string word in words) {
            prefStr += word;
            if (prefStr == s)
                return true;

            if (prefStr.Length > s.Length)
                return false;
        }

        return false;
    }
}