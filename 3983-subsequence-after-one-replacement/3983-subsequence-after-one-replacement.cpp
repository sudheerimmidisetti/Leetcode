class Solution {
public:
    bool canMakeSubsequence(string s, string t) {
        int n = s.size(), n2 = t.size();

        vector<int> pref(n, -1);

        int j = 0;
        for (int i = 0; i < n; i++) {
            while (j < n2 && t[j] != s[i])
                j++;

            if (j == n2)
                break;

            pref[i] = j;
            j++;
        }

        if (n == 0 || pref[n - 1] != -1)
            return true;

        vector<int> suff(n, -1);

        j = n2 - 1;
        for (int i = n - 1; i >= 0; i--) {
            while (j >= 0 && t[j] != s[i])
                j--;

            if (j < 0)
                break;

            suff[i] = j;
            j--;
        }

        for (int i = 0; i < n; i++) {
            int st = (i == 0) ? -1 : pref[i - 1];
            int ed = (i == n - 1) ? n2 : suff[i + 1];

            if ((i == 0 || st != -1) && (i == n - 1 || ed != -1) && (st + 1) < ed)
                return true;
        }

        return false;
    }
};