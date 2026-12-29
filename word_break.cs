public class Solution
{
    public bool WordBreak(string s, IList<string> wordDict)
    {
        HashSet<string> words = [.. wordDict];
        var maxLength = words.Max(w => w.Length);
        int sLength = s.Length;

        bool[] canBreak = new bool[sLength + 1];
        canBreak[0] = true;

        for (int i = 1; i <= sLength; i++)
        {
            for (int wordLength = 1; wordLength <= maxLength && wordLength <= i; wordLength++)
            {
                int startIndex = i - wordLength;
                string substring = s.Substring(startIndex, wordLength);

               if (canBreak[startIndex] && words.Contains(substring))
                {
                    canBreak[i] = true;
                    break;
                }
            }
        }

        return canBreak[sLength];
    }
}
