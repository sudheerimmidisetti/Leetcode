public class Solution {
    public int MinimumAverageDifference(int[] nums) {
        int n = nums.Length;

        long totalSum = 0;
        foreach (int x in nums)
            totalSum += x;

        long prefixSum = 0;
        long minAvgDiff = long.MaxValue;
        
        int idx = 0;
        for (int i = 0; i < n; i++) {
            prefixSum += nums[i];

            long leftAvg = prefixSum / (i + 1);

            long rightAvg = 0;
            if (i != n - 1)
                rightAvg = (totalSum - prefixSum) / (n - i - 1);

            long diff = Math.Abs(leftAvg - rightAvg);
            if (diff < minAvgDiff) {
                minAvgDiff = diff;
                idx = i;
            }
        }

        return idx;
    }
}