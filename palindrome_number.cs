public class Solution {
    public bool IsPalindrome(int x) {
        if (x < 0) return false;
        else if (x < 10) return true; 
        
        var text = x.ToString().AsEnumerable();
        var reverse = text.Reverse();

        return text.SequenceEqual(reverse);
    }
}
