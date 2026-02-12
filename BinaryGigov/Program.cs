namespace BinaryGigov
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string binary = "101010";
            int number = Convert.ToInt32(binary, 2); // 42
            Console.WriteLine(number);

        }
    }
}
