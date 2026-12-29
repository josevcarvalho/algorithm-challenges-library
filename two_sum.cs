public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> numbers = new(nums.Length)
        {
            [nums[0]] = 0
        };

        for (int i = 1; i < nums.Length; i++)
        {
            int subtrahend = nums[i];
            int difference = target - subtrahend;

            if (numbers.TryGetValue(difference, out int j))
            {
                return [j, i];
            }

            numbers[subtrahend] = i;
        }

        return [];
    }
}
