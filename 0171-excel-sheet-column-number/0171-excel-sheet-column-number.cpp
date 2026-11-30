class Solution {
public:
    int titleToNumber(string columnTitle) {
        long long int res = 0;
        int size = columnTitle.size() - 1;
        for (int c : columnTitle) {
            res += int(c - 64) * pow(26, size--);
        }
        return res;
    }
};