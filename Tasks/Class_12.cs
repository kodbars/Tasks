using System;
using System.Collections.Generic;
using System.Text;

namespace Tasks
{
    internal class Class_12
    {
        private int _n;
        private int[,] _array;
        public void Test()
        {
            _n = Convert.ToInt32(Console.ReadLine());
            _array = new int[_n, _n];
            for (int i = 0; i < _n; i++)
            {
                for (int j = 0; j < _n; j++)
                {
                    _array[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }
            int startIndex = Convert.ToInt32(Console.ReadLine()) - 1;
            int endIndex = Convert.ToInt32(Console.ReadLine()) - 1;

            int p = Test2(startIndex, endIndex);



            Console.WriteLine(p);
        }


        private int Test2(int startIndex, int endIndex)
        {
            List<int> points = new List<int>();
            bool[] _isEdge = new bool[_n];

            for (int i = 0; i < _n; i++)
            {
                if (_array[startIndex, i] == 1)
                {
                    points.Add(i);
                }
            }

            foreach (int i in points)
            {
                if (_isEdge[i] == true)
                    continue;
                if (i == endIndex)
                {
                    return 1;
                }
                _isEdge[i] = true;
                return 1 + Test2(i, endIndex);
            }

            return -1;
        }
    }
}

//решение задачи 21.12