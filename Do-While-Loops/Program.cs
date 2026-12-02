namespace Do_While_Loops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // zadachi 1, 2, 3, 4, 12
            //Да се позволи въвеждане на числа до въвеждане на 0 и да се отпечата сумата им
            int sum = 0;
            int multiply = 1;
            int count = 0;
            int number;
            int min = int.MaxValue;
            int max = int.MinValue;

            do
            {
                Console.Write("Enter a number (0 to stop): ");
                number = int.Parse(Console.ReadLine());
                sum += number;
                multiply *= number;
                count++;

                if(number > max)
                {
                    max = number;
                }
                if(number < min)
                {
                    min = number;
                }
            } 
            while (number != 0);

            Console.WriteLine("Sum: " + sum);
            Console.WriteLine("Product: " + multiply);
            Console.WriteLine("Count: " + count);
            Console.WriteLine("Average: " + (double)sum / count);
            Console.WriteLine("Max: " + max);
            Console.WriteLine("Min: " + min);

        }
    }
}
