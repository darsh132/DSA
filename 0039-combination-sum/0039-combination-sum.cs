public class Solution {
    public IList<IList<int>> CombinationSum(int[] candidates, int target) {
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

                // Because candidates is sorted, no later element can fit
                if(val > remaining) {
                    break;
                }

                current.Add(val);
                // Pass 'i' (not 'i + 1') because the same candidate can be reused.
                Backtrack(candidates, remaining - val, i, current, results);
                current.RemoveAt(current.Count - 1);
            }
        }
}