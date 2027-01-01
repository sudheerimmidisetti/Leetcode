public class Solution {
    public int SingleNumber(int[] nums) {
        int c = 0, k = 0;
        for (int i = 0; i < nums.Length; i++) {
            for (int j = 0; j < nums.Length; j++) {
                if (nums[i] == nums[j])
                    c++;
            }

            if (c == 1)
                k = nums[i];
            else
                c = 0;
        }

        return k;
    }
}