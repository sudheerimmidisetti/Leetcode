public class Solution {
    public string KthDistinct(string[] arr, int k) {
        Dictionary<string, int> mp = new Dictionary<string, int>();
        foreach (string s in arr) {
            if (mp.ContainsKey(s))
                mp[s]++;
            else
                mp[s] = 1;
        }

        int cnt = 0;
        foreach (string ch in arr) {
            if (mp[ch] == 1) {
                cnt++;
                
                if (cnt == k)
                    return ch;
            }
        }

        return "";
    }
}