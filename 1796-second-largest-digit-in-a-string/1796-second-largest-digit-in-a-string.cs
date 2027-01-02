public class Solution {
    public int SecondHighest(string s) {
        int firstLargest = -1, secondLargest = -1;
        foreach (char c in s) {
            if (char.IsDigit(c)) {
                int x = c - '0';

                if (x > firstLargest) {
                    secondLargest = firstLargest;
                    firstLargest = x;
                } else if (x < firstLargest && x > secondLargest)
                    secondLargest = x;
            }
        }

        return secondLargest;
    }
}