public class Solution {
    private const int Mod = 1_000_000_007;
    public int[] ProductQueries(int n, int[][] queries) {
        var exponents = new List<int>();
        for(int bit = 0; bit < 31; bit++) {
            if((n & (1 << bit)) != 0) {
                exponents.Add(bit);
            }
        }

        int m = exponents.Count;
        var prefixExp = new long[m + 1];
        for(int i = 0; i < m; i++) {
            prefixExp[i + 1] = prefixExp[i] + exponents[i];
        }

        int qLen = queries.Length;
        var ans = new int[qLen];

        for(int i = 0; i < qLen; i++) {
            int left = queries[i][0];
            int right = queries[i][1];
            long expSum = prefixExp[right + 1] - prefixExp[left];
            ans[i] = (int)BigInteger.ModPow(2, expSum, Mod);
        }

        return ans;

    }
}