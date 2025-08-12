using System.IO;

internal class Program
{
    private static void Main(string[] args)
    {
        int[,] numbers = getNumbers();
        sortArray(numbers);
        int distance = 0;

        for (int i = 0; i < numbers.GetLength(1); i++)
        {
            distance = distance + Math.Abs(numbers[0, i] - numbers[1, i]);
        }

        Console.WriteLine(distance);

        static int[,] getNumbers()
        {
            string[] rawLines = File.ReadAllLines("input.txt");
            int[,] numbers = new int[2, rawLines.Length];
            string[] buffer;
            int counter = 0;
            foreach (string line in rawLines)
            {
                buffer = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                numbers[0, counter] = int.Parse(buffer[0]);
                numbers[1, counter] = int.Parse(buffer[1]);
                counter++;
            }
            return numbers;
        }

        static void sortArray(int[,] array)
        {
            int size = array.GetLength(1);
            int sorted = 0;
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size - 1; j++)
                {
                    if (array[0, j] > array[0, j + 1])
                    {
                        int temp = array[0, j];
                        array[0, j] = array[0, j + 1];
                        array[0, j + 1] = temp;
                        sorted = 0;
                    }
                }
                if (sorted == 1)
                {
                    break;
                }
                sorted = 1;
            }

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size - 1; j++)
                {
                    if (array[1, j] > array[1, j + 1])
                    {
                        int temp = array[1, j];
                        array[1, j] = array[1, j + 1];
                        array[1, j + 1] = temp;
                        sorted = 0;
                    }
                }
                if (sorted == 1)
                {
                    break;
                }
                sorted = 1;
            }
        }
    }
}