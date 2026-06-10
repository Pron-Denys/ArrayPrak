using System.Text;
class Task1
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        try
        {
            Random rand = new Random();
            int[] array = new int[10];
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = rand.Next(0, 6);
            }
            Console.WriteLine("Початковий масив:");
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write(array[i]);
                Console.Write(' ');
            }
            Console.WriteLine();
            int writeIndex = 0;
            for (int readIndex = 0; readIndex < array.Length; readIndex++)
            {
                if (array[readIndex] != 0)
                {
                    array[writeIndex] = array[readIndex];
                    writeIndex++;
                }
            }
            while (writeIndex < array.Length)
            {
                array[writeIndex] = -1;
                writeIndex++;
            }
            Console.WriteLine("Стиснений масив:");
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write(array[i]);
                Console.Write(' ');
            }
            Console.WriteLine();
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
