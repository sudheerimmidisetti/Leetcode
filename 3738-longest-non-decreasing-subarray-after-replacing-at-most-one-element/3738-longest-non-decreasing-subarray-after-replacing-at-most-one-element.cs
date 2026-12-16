public class Solution {
    public int LongestSubarray(int[] nums) {
        int n = nums.Length;
        if (n <= 2)
            return n;

        int maxSubArraysCnt = 1;

        int[] l = new int[n];
        Array.Fill(l, 1);

        for (int i = 1; i < n; i++) {
            if (nums[i] >= nums[i - 1])
                l[i] = l[i - 1] + 1;

            maxSubArraysCnt = Math.Max(maxSubArraysCnt, l[i]);
        }

        maxSubArraysCnt = Math.Max(maxSubArraysCnt, l[n - 1]);

        int[] r = new int[n];
        Array.Fill(r, 1);

        for (int i = n - 2; i >= 0; i--) {
            if (nums[i + 1] >= nums[i])
                r[i] = r[i + 1] + 1;
        }

        for (int i = 0; i < n; i++) {
            if (i > 0 && i < n - 1 && nums[i - 1] <= nums[i + 1])
                maxSubArraysCnt = Math.Max( maxSubArraysCnt, l[i - 1] + r[i + 1] + 1);
            else
                maxSubArraysCnt = Math.Max(maxSubArraysCnt, Math.Max(l[i] + 1, r[i] + 1));
        }

        return maxSubArraysCnt > n ? maxSubArraysCnt - 1 : maxSubArraysCnt;
    }
}