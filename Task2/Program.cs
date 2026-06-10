using System.Text;
class Task2
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        try
        {
            Console.Write("Введіть непарне число: ");
            int n = int.Parse(Console.ReadLine()!);
            if (n % 2 == 0)
            {
                Console.WriteLine("Число має бути непарним!");
                return;
            }
            int[,] matrix = new int[n, n];
            int r = n / 2;
            int c = n / 2;
            int value = 1;
            matrix[r, c] = value;
            int[] dr = { 1, 0, -1, 0 };
            int[] dc = { 0, 1, 0, -1 };
            int dir = 0;        
            int step_length = 1; 

            while (value < n * n)
            {
                for (int i = 0; i < 2; i++)
                {
                    for (int j = 0; j < step_length; j++)
                    {
                        r += dr[dir];
                        c += dc[dir];
                        if (r >= 0 && r < n && c >= 0 && c < n)
                        {
                            value++;
                            matrix[r, c] = value;
                        }
                    }
                    dir = (dir + 1) % 4;
                }
                step_length++;
            }
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write("{0,4}", matrix[i, j]);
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