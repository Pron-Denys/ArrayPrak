using System.Text;
class Task3
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        try
        {
            Random rand = new Random();
            Console.Write("Введіть N (рядки): ");
            int n = int.Parse(Console.ReadLine()!);
            Console.Write("Введіть M (стовпці): ");
            int m = int.Parse(Console.ReadLine()!);
            int[,] matrix = new int[n, m];
            Console.WriteLine("\nПочатковий масив:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    matrix[i, j] = rand.Next(0, 101);
                    Console.Write("{0,4}", matrix[i, j]);
                }
                Console.WriteLine();
            }
            Console.Write("\nВведіть кількість зсувів: ");
            int shifts = int.Parse(Console.ReadLine()!);
            Console.Write("Напрямок (1 - вправо, 2 - вліво): ");
            int direction = int.Parse(Console.ReadLine()!);
            shifts = shifts % m;
            int[,] shiftedMatrix = new int[n, m];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    int newJ;

                    if (direction == 1) 
                    {
                        newJ = (j + shifts) % m;
                    }
                    else 
                    {
                        newJ = (j - shifts + m) % m;
                    }

                    shiftedMatrix[i, newJ] = matrix[i, j];
                }
            }
            Console.WriteLine("\nПісля зсуву:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    Console.Write("{0,4}", shiftedMatrix[i, j]);
                }
                Console.WriteLine();
            }
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
