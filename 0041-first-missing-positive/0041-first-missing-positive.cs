public class Solution {
    public int FirstMissingPositive(int[] nums) {
        int n = nums.Length;

        // Place each value x in [1, n] at its target index (x - 1).
        for(int i = 0; i < n; i++) {
            while(nums[i] >= 1 && nums[i] <= n && nums[nums[i] - 1] != nums[i]) {
                int targetIndex = nums[i] - 1;
                (nums[i], nums[targetIndex]) = (nums[targetIndex], nums[i]);
            }
        }

        // First index i where nums[i] != i + 1 reveals the missing positive (i + 1).
        for(int i = 0; i < n; i++) {
            if(nums[i] != i + 1) {
                return i + 1;
            }
        }

        return n + 1;
    }
}