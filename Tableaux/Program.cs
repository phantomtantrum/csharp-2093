class Program
{
    static void Main(string[] args)
    {
        AfficherTitre();
        
        Console.Write("Give me a couple of days: ");
        int days = Convert.ToInt32(Console.ReadLine());
        
        double[] matrix = new double[days];
        
        FillMatrix(matrix);
        CompareMatrix(matrix);
        Succesion(matrix);
        SortArray(matrix);
    }

    static void AfficherTitre()
    {
        Console.WriteLine(" == Analyzer le meteo ==");
        
    }

    static void FillMatrix(double[] matrix)
    {
        for (int x = 0; x < matrix.Length; x++)
        {
            Console.Write($"Number {x + 1}: ");
            matrix[x] = Convert.ToInt32(Console.ReadLine());
        }
    }

    static void PrintMatrix(double[] matrix)
    {
        foreach (int item in matrix)
        {
            Console.WriteLine($"{item} ");
        }
    }

    static double Moyenne(double[] matrix)
    {
        return matrix.Average();
    }
    
    static double CompareMatrix(double[] matrix)
    {
        if (matrix.Sum() == 0)
        {
            Console.WriteLine("Le calcul est impossible.");
            return 0;
        }
        
        double maximum = Math.Abs(matrix[0] - matrix[1]);

        for (int q = 1; q < matrix.Length - 1; q++)
        {
            double ecart = Math.Abs(matrix[q] - matrix[q + 1]);

            if (ecart > maximum)
            {
                maximum = ecart;
            }
        }

        return maximum;
    }

    static void Succesion(double[] matrix)
    {
        double moyenne = Moyenne(matrix);
        int win = 0;
        int max = 0;
        int from = 0;
        int to = 0;
        
        for (int i = 0; i < matrix.Length; i++)
        {
            if (matrix[i] > moyenne)
            {
                win++;
            }
            else
            {
                max = win;
                from = i - 1;
                to = i;
                win = 0;
            }
            
            
        }
        Console.WriteLine("Température moyenne : " + moyenne);
        Console.WriteLine("Plus longue succession :" + max + " jours");
        Console.WriteLine($"Du jour {from} au jour {to}");
    }

    static void SortArray(double[] matrix)
    {
        Console.WriteLine("=== TEMPERATURES TRIEES ===\n");
        for (int i = 0; i < matrix.Length - 1; i++)
        {
            for (int a = 0; a < matrix.Length - 1; a++)
            {
                if (matrix[a] > matrix[a + 1])
                {
                    double temp = matrix[a + 1];
                    matrix[a + 1] = matrix[a];
                    matrix[a] = temp;
                }
            }
            
        }
        Console.WriteLine(string.Join(" \n", matrix));
    }
    
    
}