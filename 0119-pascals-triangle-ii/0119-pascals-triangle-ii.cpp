class Solution {
public:
    vector<int> getRow(int rowIndex) {
        vector<int> row, prevRow;

        prevRow.push_back({1});
        for (int i = 1; i < rowIndex + 1; i++) {
            row.push_back(1);

            for (int j = 1; j < i; j++) {
                row.push_back(prevRow[j - 1] + prevRow[j]);
            }

            row.push_back(1);
            prevRow = row;
            row.clear();
        }

        return prevRow;
    }
};