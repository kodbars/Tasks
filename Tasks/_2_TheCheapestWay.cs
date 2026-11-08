using System;
using System.Collections.Generic;
using System.Text;

namespace Tasks
{
    internal class _2_TheCheapestWay
    {
        int[,] array1;


        public void Decision()
        {
            var nm = Console.ReadLine()?.Trim().Split(" ").Select(x => Convert.ToInt32(x)).ToArray();

            array1 = new int[nm[0], nm[1]];

            for (int i = 0; i < array1.GetLength(0); i++)
            {
                var arr = Console.ReadLine()?.Trim().Split(" ").Select(x => Convert.ToInt32(x)).ToArray();
                for (int j = 0; j < array1.GetLength(1); j++)
                {
                    array1[i, j] = arr[j];
                }
            }

            for (int i = 1; i < array1.GetLength(1); i++)
            {
                array1[0, i] = array1[0, i - 1] + array1[0, i];
            }

            for (int i = 1; i < array1.GetLength(0); i++)
            {
                array1[i, 0] = array1[i - 1, 0] + array1[i, 0];
            }

            for (int i = 1; i < array1.GetLength(0); i++)
            {
                for (int j = 1; j < array1.GetLength(1); j++)
                {
                    array1[i, j] = array1[i, j] + (array1[i - 1, j] < array1[i, j - 1] ? array1[i - 1, j] : array1[i, j - 1]);
                }
            }

            Console.WriteLine(array1[nm[0] - 1, nm[1] - 1]);
        }

    }
}
