using System;
using System.Collections.Generic;
using System.Text;

namespace Tasks
{
    internal class Class_12
    {
        private int _n;
        private int[,] _array;
        List<int> _edges = new();
        public void Test()
        {
            _n = Convert.ToInt32(Console.ReadLine());
            //_array = new int[5, 5] {
            //    { 0, 1, 0, 0, 1},
            //    { 1, 0, 1, 0, 1},
            //    { 0, 1, 0, 1, 1},
            //    { 0, 0, 1, 0, 1},
            //    { 1, 1, 1, 1, 0}};

            _array = new int[_n,_n];

            for (int i = 0; i < _n; i++)
            {
                int[] b = Console.ReadLine().Split(" ").Select(x => Convert.ToInt32(x)).ToArray();
                for (int j = 0; j < _n; j++)
                {
                    _array[i, j] = b[j];
                }
            }

        int startIndex = Convert.ToInt32(Console.ReadLine()) - 1;
        int endIndex = Convert.ToInt32(Console.ReadLine()) - 1;

        Test2(startIndex, endIndex, new(), 0);
        Console.WriteLine(string.Join(" ", _edges));
        }


        private void Test2(int startIndex, int endIndex, List<int> array, int count)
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
}

//решение задачи 29.12