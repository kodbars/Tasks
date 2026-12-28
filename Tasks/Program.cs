using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


class Program
{
    private static int _n;
    private static int[,] _array;
    private static List<int> _edges = new();
    static void Main()
    {
        _n = Convert.ToInt32(Console.ReadLine());
        _array = new int[_n, _n];
        for (int i = 0; i < _n; i++)
        {
            int[] b = Console.ReadLine()
                        .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                        .Select(int.Parse)
                        .ToArray();
            for (int j = 0; j < _n; j++)
            {
                _array[i, j] = b[j];
            }
        }


        int[] c = Console.ReadLine()
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                    .Select(int.Parse)
                    .ToArray();
        Test2(c[0], c[1], new(), 0);


        Console.WriteLine(_edges.Count > 0 ? _edges.Min() : 0);
    }


    private static void Test2(int startIndex, int endIndex, List<int> array, int count)
    {
        List<int> points = new List<int>();
        List<int> edges = [.. array];
        edges.Add(startIndex);




        for (int i = 0; i < _n; i++)
        {
            if (_array[startIndex, i] == 1)
            {
                points.Add(i);
            }
        }


        foreach (int i in points)
        {
            if (!edges.Exists(x => x == i))
            {
                if (i == endIndex)
                {
                    _edges.Add(count + 1);
                    continue;
                }
                Test2(i, endIndex, edges, count + 1);
            }


        }
    }
}


