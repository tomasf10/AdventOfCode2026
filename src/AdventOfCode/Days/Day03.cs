using System.Security.Cryptography.X509Certificates;
using AdventOfCode.Core;

namespace AdventOfCode.Days;

public class Day03 : ISolution
{
    public int Day => 3;

    /// <summary>
    /// Part 1: Your job is to count the number of times that four trees occur exactly at the four corners of a grid-aligned square.
    /// </summary>
    public object Part1(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        var rowsCount = lines.Length;
        var columnsCount = lines[0].Length;

        var trees = new List<Tree>();
        for(int r = 0; r < lines.Length; r++)
        {
            var columns = lines[r].ToCharArray();

            for(int c = 0; c < columns.Length; c++)
            {
                if (lines[r][c] == '#')
                {
                    trees.Add(new Tree(r,c));
                }
            }
        }

        Console.WriteLine($"rows: {rowsCount} | columns: {columnsCount} | trees: {trees.Count}");

        var count = 0;
        foreach(var tree in trees)
        {
            if (tree.r < rowsCount - 1 && tree.c < columnsCount - 1)
            {
                // Console.WriteLine($"firstTree: {tree}"); 
                var sameRow = trees.Where(t => t.r == tree.r && t.c > tree.c).ToList();
                var sameColumns = trees.Where(t => t.c == tree.c && t.r > tree.r).ToList();

                // Console.WriteLine($"sameRow: {sameRow.Count} | sameColumns: {sameColumns.Count}");

                if (sameRow.Count > 0 && sameColumns.Count > 0)
                {
                    foreach(var secondTree in sameRow)
                    {
                        // Console.WriteLine($"secondTree: {secondTree}"); 

                        var thirdTree = sameColumns.FirstOrDefault(t => secondTree.c - tree.c == t.r - tree.r);

                        // Console.WriteLine($"thirdTree: {thirdTree}");

                        var fourthTree = trees.FirstOrDefault(t => thirdTree != null && t.c == secondTree.c && t.r == thirdTree.r );
                        if (fourthTree != null)
                        {
                            // Console.WriteLine($"fourthTree: {fourthTree}");
                            count++;

                            // PrintMap(rowsCount, columnsCount, [tree, secondTree, thirdTree, fourthTree]);
                        }
                    }
                } 

                // Console.WriteLine();               
            }
        }
        
        
        return count;
    }

    private void PrintMap(int rows, int columns, Tree[] trees)
    {
        foreach(var r in Enumerable.Range(0, rows)) {
            var s = "";
            foreach(var c in Enumerable.Range(0, columns)) {
                if (trees.Any(t => t.r == r && t.c == c))
                {
                    s += "#";
                } else
                {
                    s += ".";
                }
            }
            Console.WriteLine(s);
        }
    }

    /// <summary>
    /// Part 2: Your job is once again to count squares, but now, you'll need to include squares at any rotation.
    /// </summary>
    public object Part2(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        throw new NotImplementedException();
    }
}

internal class Tree
{
    public int r;
    public int c;

    public Tree(int r, int c)
    {
        this.r = r;
        this.c = c;
    }

    public override string ToString()
    {
        return $"({r}, {c})";
    }
}