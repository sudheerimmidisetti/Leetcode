public class Solution {
    public int MinLights(int[] lights) {
        int n = lights.Length;

        int[] diff = new int[n + 1];
        for (int i = 0; i < n; i++) {
            if (lights[i] > 0) {
                int l = Math.Max(0, i - lights[i]);
                int r = Math.Min(n - 1, i + lights[i]);

                diff[l]++;
                if (r + 1 < n)
                    diff[r + 1]--;
            }
        }

        bool[] vist = new bool[n];
        
        int cnt = 0;
        for (int i = 0; i < n; i++) {
            cnt += diff[i];
            vist[i] = (cnt > 0);
        }

        int minCnt = 0, idx = 0;
        while (idx < n) {
            if (vist[idx]) {
                idx++;
                continue;
            }

            minCnt++;

            int idx2 = Math.Min(n - 1, idx + 1);
            idx = idx2 + 2;
        }

        return minCnt;
    }
}