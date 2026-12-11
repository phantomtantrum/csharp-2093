namespace Tableaux;

public class TemperatureAnalyzer
{
    public static void Run()
    {
        AfficherTitre();
        bool isPlus = true;
        int days;

        do
        {
            Console.Write("Give me a couple of days(int): ");
            isPlus = int.TryParse(Console.ReadLine(), out days);
        } while (!isPlus || days <= 0);

        double[] matrix = new double[days];

        FillMatrix(matrix);
        CompareMatrix(matrix);
        Succesion(matrix);
        SortArray(matrix);
    }
    
    public static void AfficherTitre()
    {
        Console.WriteLine(" == Analyzer le meteo ==");
        
    }

    public static void FillMatrix(double[] matrix)
    {
        for (int x = 0; x < matrix.Length; x++)
        {
            Console.Write($"Number {x + 1}: ");
            matrix[x] = Convert.ToDouble(Console.ReadLine());
        }
    }

    public static void PrintMatrix(double[] matrix)
    {
        for (int i = 0; i < matrix.Length; i++)
        {
            Console.WriteLine($"{matrix[i]} °C");
        }
    }

    public static double Moyenne(double[] matrix)
    {
        double sum = 0;

        for (int i = 0; i < matrix.Length; i++)
        {
            sum += matrix[i];
        }
        return sum / matrix.Length;
    }
    
    public static double CompareMatrix(double[] matrix)
    {
        if (matrix.Length < 2)
        {
            Console.WriteLine("Le calcul est impossible.");
            return 0;
        }
        
        double maximum = Math.Abs(matrix[0] - matrix[1]);
        int index = 0;
        
        for (int q = 1; q < matrix.Length - 1; q++)
        {
            double ecart = Math.Abs(matrix[q] - matrix[q + 1]);

            if (ecart > maximum)
            {
                maximum = ecart;
                index = q;
            }
        }
        Console.WriteLine($"Écart maximal : {maximum} °C");
        Console.WriteLine($"Entre les jours {index + 1} et {index + 2}");
        return maximum;
    }

    public static void Succesion(double[] matrix)
    {
        double moyenne = Moyenne(matrix);
        int win = 0;
        int max = 0;
        int from = 0;
        
        for (int i = 0; i < matrix.Length; i++)
        {
            if (matrix[i] > moyenne)
            {
                win++;
                if (win > max)
                {
                    max = win;
                    from = i - win + 1;
                }
            }
            else
            {
                win = 0;

            }
        }
        int finMax = from + max - 1;

        Console.WriteLine($"Plus longue succession : {max} jours");
        Console.WriteLine($"Du jour {from + 1} au jour {finMax + 1}");
    }

    public static void SortArray(double[] matrix)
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