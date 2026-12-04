using System;
using System.Collections.Generic;

public static class Recursion
{
    public static int SumSquaresRecursive(int n)
    {
        // Stop once n drops to 0 or below
        if (n <= 0)
            return 0;

        // Add n squared to the sum of squares for everything below n
        return (n * n) + SumSquaresRecursive(n - 1);
    }

    public static void PermutationsChoose(List<string> results, string letters, int size, string word = "")
    {
        // Save the word once it reaches the target length
        if (word.Length == size)
        {
            results.Add(word);
            return;
        }

        // Try each unused letter next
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
        // Handle invalid or starting values
        if (s <= 0)
            return 0;
        if (s == 1)
            return 1;
        if (s == 2)
            return 2;
        if (s == 3)
            return 4;

        // Set up the cache on the first call
        remember ??= new Dictionary<int, decimal>();

        // Return cached result if we already figured out s
        if (remember.ContainsKey(s))
            return remember[s];

        // Last move can be a 1, 2, or 3 step jump
        decimal total = CountWaysToClimb(s - 1, remember)
                      + CountWaysToClimb(s - 2, remember)
                      + CountWaysToClimb(s - 3, remember);

        // Save the answer so we don't redo the work later
        remember[s] = total;
        return total;
    }

    public static void WildcardBinary(string pattern, List<string> results)
    {
        // Find the first wildcard left in the string
        int star = pattern.IndexOf('*');

        // No '*' means we have a complete binary string
        if (star == -1)
        {
            results.Add(pattern);
            return;
        }

        // Split around '*' and branch with 0 and 1
        string before = pattern[..star];
        string after = pattern[(star + 1)..];

        WildcardBinary(before + "0" + after, results);
        WildcardBinary(before + "1" + after, results);
    }

    public static void SolveMaze(List<string> results, Maze maze, int x = 0, int y = 0, List<ValueTuple<int, int>>? currPath = null)
    {
        if (currPath == null)
            currPath = new List<ValueTuple<int, int>>();

        // Add current spot so we don't step on it again in this path
        currPath.Add((x, y));

        if (maze.IsEnd(x, y))
        {
            // Found the exit, record this path
            results.Add(currPath.AsString());
        }
        else
        {
            // Try moving right, left, down, and up if valid
            if (maze.IsValidMove(currPath, x + 1, y))
                SolveMaze(results, maze, x + 1, y, currPath);
            if (maze.IsValidMove(currPath, x - 1, y))
                SolveMaze(results, maze, x - 1, y, currPath);
            if (maze.IsValidMove(currPath, x, y + 1))
                SolveMaze(results, maze, x, y + 1, currPath);
            if (maze.IsValidMove(currPath, x, y - 1))
                SolveMaze(results, maze, x, y - 1, currPath);
        }

        // Remove current spot when backing out to try other routes
        currPath.RemoveAt(currPath.Count - 1);
    }
}
