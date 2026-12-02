public class Solution {
    public IList<IList<int>> CombinationSum2(int[] candidates, int target) {
        IList<IList<int>> results = new List<IList<int>>();
        Array.Sort(candidates);
        Backtrack(candidates, target, 0, new List<int>(), results);
        return results;
    }

    private void Backtrack(
        int[] candidates,
        int remaining,
        int startIndex,
        List<int> current,
        IList<IList<int>> results) {
            if(remaining == 0) {
                results.Add(new List<int>(current));
                return;
            }

            for(int i = startIndex; i < candidates.Length; i++) {
                int val = candidates[i];

                if(val > remaining) {
                    break;
                }

                // Skip duplicates at the SAME recursion depth (same 'for' loop),
                // but still allow picking equal values along a DEEPER recursive call.
                if(i > startIndex && val == candidates[i - 1]) {
                    continue;
                }

                current.Add(val);
                // Advance to 'i + 1' because each element can only be used once.
                Backtrack(candidates, remaining - val, i + 1, current, results);
                current.RemoveAt(current.Count - 1);
            }
        }
}