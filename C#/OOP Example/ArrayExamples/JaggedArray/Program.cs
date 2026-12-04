namespace JaggedArray;
// columns are fixed but rows are variable in size
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Jagged Array Example");
        int[][] jaggedArray = new int[3][];
        jaggedArray[0] = new int[] { 1, 2, 3, 4 };
        jaggedArray[1] = new int[] { 5, 6, 7 };
        jaggedArray[2] = new int[] { 8, 9 };

        for (int i = 0; i < jaggedArray.Length; i++)
        {
            for (int j = 0; j < jaggedArray[i].Length; j++)
            {
                Console.Write(jaggedArray[i][j] + " ");
            }
            Console.WriteLine();
        }
    }
}
