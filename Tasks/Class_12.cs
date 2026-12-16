using System;
using System.Collections.Generic;
using System.Text;

namespace Tasks
{
    internal class Class_12
    {
        public void Test()
        {
            int n = Convert.ToInt32(Console.ReadLine());
            int[,] array = new int[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    array[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }
            int startIndex = Convert.ToInt32(Console.ReadLine()) - 1;
            int endIndex = Convert.ToInt32(Console.ReadLine()) - 1;


            int p = Test2(startIndex, endIndex, n, array);

            Console.WriteLine(p);
        }


        private int Test2(int startIndex, int endIndex, int n, int[,] array)
        {
            List<int> points = new List<int>();
            int p = 0;

            points.Clear();
            for (int i = 0; i < n; i++)
            {
                if (array[startIndex, i] == 1)
                {
                    points.Add(i);
                }
            }

            foreach (int i in points)
            {
                if (i == endIndex)
                {
                    return 1;
                }
                return 1 + Test2(i, endIndex, n, array);
            }

            return -1;
        }
    }
}
