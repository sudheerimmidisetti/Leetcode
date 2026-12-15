public class Solution {
    public int MaximumGap(int[] nums) {
        if (nums.Length < 2)
            return 0;

        nums.Sort();

        int max = 0;
        for (int i = 0; i < nums.Length - 1; i++) {
            int gap = nums[i + 1] - nums[i];
            if (gap > max)
                max = gap;
        }

        return max;
    }
}