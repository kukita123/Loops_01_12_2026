namespace Loops_01_12_2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region zadacha 1
            /*
             Напишете програма, която чете от конзолата последователност от цели числа до
            въвеждане на числото 0. Накрая програмата трябва да отпечата сумата на въведените числа и
             общия брой (без да брои нулата).
             */
            Console.WriteLine("Enter numbers (0 to stop):");
            Console.Write("Number: ");
            int number = int.Parse(Console.ReadLine());//initialize the number variable with the first input
            int sum = 0;
            int count = 0;
            int multiply = 1;

            int max = int.MinValue;
            //int min = number; // This line is commented out because it may not be necessary to initialize min with the first input
            
            int min = int.MaxValue;
            //int min = int.MaxValue; // This line is commented out because it may not be necessary to initialize min with the first input
            
            int sumOdd = 0;
            int countOdd = 0;
            int maxEven = int.MinValue;

            //1, 2, 3, 4, 12, 13 zadachi:
            while (number != 0)//condition to continue the loop until the user enters 0
            {
                sum += number;//loop body: add the current number to the sum
                count++;//loop body: increment the count of numbers entered
                multiply *= number;//loop body: multiply the current
                if(number > max)
                {
                    max = number;
                }
                if(number < min)
                {
                    min = number;
                }

                if (number % 2 != 0)
                {
                    sumOdd += number;
                    countOdd++;
                }
                else
                {
                    if (number > maxEven)
                    {
                        maxEven = number;
                    }
                }

                Console.Write("Number: ");
                number = int.Parse(Console.ReadLine());//actualize the number variable with the next input               

            }

            Console.WriteLine("Sum: {0}", sum);
            Console.WriteLine("Count: {0}", count);
            Console.WriteLine("Multiply: {0}", multiply);
            Console.WriteLine("Max: {0}", max);
            Console.WriteLine("Min: {0}", min);
            if(countOdd != 0)
            {
                Console.WriteLine("Average of odd numbers: {0}", (double)sumOdd / countOdd);
            }
            else
            {
                Console.WriteLine("No odd numbers were entered.");
            }
            if(maxEven != int.MinValue)
            {
                Console.WriteLine("Max even number: {0}", maxEven);
            }
            else
            {
                Console.WriteLine("No even numbers were entered.");
            }

            #endregion
            #region zadacha 2
            /*
            Контрол на входа:
            Напишете програма, която чете от конзолата цяло число в диапазона [1...100]. 
            При въвеждане на невалидно число (по-малко от 1 или по-голямо от 100), 
            програмата извежда съобщение за грешка и подканва потребителя да въведе 
            ново число.
             */
            Console.WriteLine("Enter a number between 1 and 100:");
            Console.Write("Enter a number:");
            int num = int.Parse(Console.ReadLine());

            while(num < 1 || num > 100)//condition to continue the loop until the user enters a valid number
            {
                Console.WriteLine("Invalid number! Please enter a number between 1 and 100.");
                Console.Write("Enter a number:");
                num = int.Parse(Console.ReadLine());//actualize the num variable with the next input
            }

            Console.WriteLine("Valid number entered: {0}", num);
            #endregion
            #region zadacha 3
            /*
            Напишете програма, която чете едно цяло положително число n от клавиатурата и 
            чрез цикъл while извежда цифрите му в обратен ред, както и пресмята сумата 
            на всичките му цифри. (използвайте % 10 за вземане на последната цифра 
            и / 10 за премахването ѝ). 
            */
            #endregion


        }
    }
}
