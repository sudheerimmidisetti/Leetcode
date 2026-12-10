public class Solution {
    public int[] ArrayChange(int[] nums, int[][] operations) {
        int n = nums.Length;

        var pos = new Dictionary<int, int>();
        for (int i = 0; i < n; i++)
            pos[nums[i]] = i;

        foreach (var op in operations) {
            int x = op[0], y = op[1];
            
            int idx = pos[x];
            nums[idx] = y;

            pos.Remove(x);
            pos[y] = idx;
        }

        return nums;
    }
}