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
                    array[i, n] = Convert.ToInt32(Console.ReadLine());
                }
            }
            int start = Convert.ToInt32(Console.ReadLine());
            int end = Convert.ToInt32(Console.ReadLine());

            
            for (int i = 0; i < n; i++)
            {
                if(array[start, i] == 1)
                {
                    for (int j = 0;j < n; j++)
                    {
                        for (int k = 0; k < n; k++)
                        {
                            if (j != i)
                            {

                            }
                        }
                    }
                }
            }
        }
    }
}
