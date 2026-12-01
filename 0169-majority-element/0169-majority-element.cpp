class Solution {
public:
    int majorityElement(vector<int>& nums) {
        map<int, int> hash;
        int ans = 0;
        int majority = 0;
        for (int n : nums) {
            hash[n]++;
            if (hash[n] > majority) {
                ans = n;
                majority = hash[n];
            }
        }
        return ans;
    }
};