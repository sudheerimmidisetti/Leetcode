
class Solution {
public:
    long long mod = 1e9 + 7;
    long long power(long long a, long long b) {
        long long res = 1;
        while (b > 0) {
            if (b & 1)
                res = (res * a) % mod;

            a = (a * a) % mod;
            b /= 2;
        }

        return res;
    }

    int countValidStrings(int n, int k) {
        long long res = power(26, k);
        res = (res * power(25, n - k)) % mod;
        return res;
    }
};
