using System.Collections;

public static class Recursion
{
    public static int SumSquaresRecursive(int n)
    {
        // stop when n hits 0 or goes negative
        if (n <= 0)
            return 0;

        // square n and add the sum for n - 1
        return (n * n) + SumSquaresRecursive(n - 1);
    }

    public static void PermutationsChoose(List<string> results, string letters, int size, string word = "")
    {
        // once we have enough letters, save the combo
        if (word.Length == size)
        {
            results.Add(word);
            return;
        }

        // try adding each letter that is not already in word
        for (int i = 0; i < letters.Length; i++)
        {
            char letter = letters[i];
            if (!word.Contains(letter))
            {
                PermutationsChoose(results, letters, size, word + letter);
            }
        }
    }

    public static decimal CountWaysToClimb(int s, Dictionary<int, decimal>? remember = null)
    {
        // basic cases for small stair counts
        if (s == 0)
            return 0;
        if (s == 1)
            return 1;
        if (s == 2)
            return 2;
        if (s == 3)
            return 4;

        // create cache dictionary on first call
        remember ??= new Dictionary<int, decimal>();

        // reuse saved answer if we already solved this s
        if (remember.ContainsKey(s))
            return remember[s];

        // last step can be 1, 2, or 3 stairs
        decimal total = CountWaysToClimb(s - 1, remember)
                      + CountWaysToClimb(s - 2, remember)
                      + CountWaysToClimb(s - 3, remember);

        // save before returning so we don't recompute
        remember[s] = total;
        return total;
    }

    public static void WildcardBinary(string pattern, List<string> results)
    {
        // look for the first *
        int star = pattern.IndexOf('*');

        // no * left means we have a full binary string
        if (star == -1)
        {
            results.Add(pattern);
            return;
        }

        // split around * and try both 0 and 1
        string before = pattern[..star];
        string after = pattern[(star + 1)..];

        WildcardBinary(before + "0" + after, results);
        WildcardBinary(before + "1" + after, results);
    }

    public static void SolveMaze(List<string> results, Maze maze, int x = 0, int y = 0, List<ValueTuple<int, int>>? currPath = null)
    {
        if (currPath == null)
            currPath = new List<ValueTuple<int, int>>();

        // mark current spot as part of this path
        currPath.Add((x, y));

        if (maze.IsEnd(x, y))
        {
            results.Add(currPath.AsString());
        }
        else
        {
            // check right, left, down, up
            if (maze.IsValidMove(currPath, x + 1, y))
                SolveMaze(results, maze, x + 1, y, currPath);
            if (maze.IsValidMove(currPath, x - 1, y))
                SolveMaze(results, maze, x - 1, y, currPath);
            if (maze.IsValidMove(currPath, x, y + 1))
                SolveMaze(results, maze, x, y + 1, currPath);
            if (maze.IsValidMove(currPath, x, y - 1))
                SolveMaze(results, maze, x, y - 1, currPath);
        }

        // step back and remove current spot before trying other branches
        currPath.RemoveAt(currPath.Count - 1);
    }
}
