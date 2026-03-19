namespace matrici5
{
    internal class Program
    {
        static int[,] somma(int[,] m1, int[,] m2)
        {
            for(int i = 0; i < m2.GetLength(0); i++)
            {
                for(int j = 0; j < m2.GetLength(1); j++)
                {
                    for(int k = 0; k < m1.GetLength(0); k++)
                    {
                        for(int l = 0; l < m1.GetLength(1); l++)
                        {
                            if(k!=i && l != j)
                            {
                                m2[k,l] += m1[i,j];
                            }
                           
                        }

                    }
                    

                }
                
            }
            return m2;
        }
        static void Main(string[] args)
        {
            int[,] m1 = { { 1, 6, 9, 1 }, { 6, 4, 7, 2 }, { 2, 3, 4, 5 }, { 1, 9, 3, 1 } };
            int[,] m2 = new int [m1.GetLength(0),m1.GetLength(1)];
            int[,] matriceS = somma(m1, m2);
            for(int i = 0;i < matriceS.GetLength(0); i++)
            {
                for(int j = 0; j < matriceS.GetLength(1); j++)
                {
                    Console.Write(matriceS[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
