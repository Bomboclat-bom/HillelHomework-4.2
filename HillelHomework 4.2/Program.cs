namespace CsharpLight
{
    internal class Programm
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the number of stars in the rows: ");
            int number = Convert.ToInt32(Console.ReadLine());
            for (int i = 1; i <= number; i++)
            {
            for (int j = 1; j <= i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}