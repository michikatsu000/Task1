using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.IO;


namespace Delegat
{
    internal class Program
    {

        public static void ReadFile(string path, out int n, out int[] x, out int[,] mart)
        {
            using (StreamReader sr = new StreamReader(path))
            {
                string[] str = File.ReadAllLines(path);
                n = int.Parse(str[0]);
                x = new int[n];
                string str1 = str[1];
                string[] strmas = str1.Split(' ');
                for (int i = 0; i < n; i++)
                {
                    x[i] = int.Parse(strmas[i]);
                }
                string str3 = str[2];
                string[] strmas1 = str3.Split(' ');
                mart = new int[n, n];
                for (int i = 0; i < n; i++)
                {
                    mart[0, i] = int.Parse(strmas1[i]);
                }
                string str4 = str[3];
                string[] strmas2 = str4.Split(' ');
                for (int i = 0; i < n; i++)
                {
                    mart[1, i] = int.Parse(strmas2[i]);
                }
                string str5 = str[4];
                string[] strmas3 = str5.Split(' ');
                for (int i = 0; i < n; i++)
                {
                    mart[2, i] = int.Parse(strmas3[i]);
                }



            }
        }
        public static bool Symetric(int n, int[,] mart)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (mart[i, j] != mart[j, i])
                    { return false; }

                }
            }
            return true;
        }

        public static int[] MulyiplyMatrixOnVector(int n, int[,] matr, int[] x)
        {
            int sum = 0;
            int[] vec = new int[n];
            for (int i = 0; i < n; i++)
            {
                sum = 0;
                for (int j = 0; j < n; j++)
                {

                    vec[i] = sum += matr[i, j] * x[j];

                }

            }
            return vec;
        }
        public static int MultyplyVectorOnTransponVec(int n, int[] vec, int[,] transpon)
        {
            int sum = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < 1; j++)

                {
                    sum += vec[i] * transpon[i, j];
                }
            }
            return sum;
        }
        static void Main(string[] args)
        {
            string path = @"C:\SomeDir\program\avalon\Task_1.txt";
            int n = 0;
            int[] x = null;
            int[,] matr = null;
            ReadFile(path, out n, out x, out matr);
            if (Symetric(n, matr) == false)
            {
                Console.WriteLine("Матрица не симметрична");
                return;
            }
            int[] vec = MulyiplyMatrixOnVector(n, matr, x);
            int[,] transpon = new int[n, 1];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < 1; j++)
                {
                    transpon[i, j] = x[i];

                }
            }
            double lenghtOfVector = Math.Sqrt(MultyplyVectorOnTransponVec(n, vec, transpon));
            Console.WriteLine("Длина вектора (3,4,0) в 3-х мерном пространстве c заданным базисом=" + lenghtOfVector);
        }
    }
}
