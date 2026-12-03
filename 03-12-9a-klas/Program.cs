namespace _03_12_9a_klas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //// zadacha 1, 2, 3, 4
            //int sum = 0;
            //int multiply = 1;
            //int count = 0;
            
            //Console.Write("Enter numbers (0 to stop): ");
            //int number = int.Parse(Console.ReadLine()); //1 - initialize the control variable for the loop

            //int min = number;//with the first input
            ////int min = int.MaxValue;       //with the maximum possible value of int

            //int max = number;//with the first input
            ////int max = int.MinValue;       //with the minimum possible value of int

            ////variables for 12, 13 zadachi
            //int sumOdd = 0;
            //int countOdd = 0;
            //int maxEven = int.MinValue;

            //while (number != 0) //2 - condition to continue the loop until the user enters 0
            //{
            //    sum += number;  //3 - body of the loop: add the current number to the sum
            //    count++;        //3 -body of the loop: increment the count of numbers entered
            //    multiply *= number; //3 - body of the loop: multiply the current number to the product
                
            //    if(number > max)
            //    {
            //        max = number;
            //    }
            //    if(number < min)
            //    {
            //        min = number;
            //    }

            //    if(number % 2 != 0)
            //    {
            //        sumOdd += number;
            //        countOdd++;
            //    }
            //    else
            //    {
            //        if (number > maxEven)
            //        {
            //            maxEven = number;
            //        }
            //    }

            //    Console.Write("Enter next number (0 to stop): ");
            //    number = int.Parse(Console.ReadLine()); //4 - actualize the control variable for the
            //                                            //loop with the next input
            //}

            //Console.WriteLine("Sum: {0}, Count: {1}, Product: {2}", sum, count, multiply);
            //Console.WriteLine("Min: {0}, Max: {1}", min, max);
            //Console.WriteLine("Sum of odd numbers: {0}, Count of odd numbers: {1} , Average of odd numbers: {2}", 
            //    sumOdd, countOdd, Math.Round((double)sumOdd / countOdd, 2) );
            //Console.WriteLine("Max even number: {0}", maxEven);

            //zadacha 6, 7
            Console.Write("Enter a number: ");
            int n = int.Parse(Console.ReadLine());
            int sumDigits = 0;

            Console.WriteLine("The number in reverse order:");
            while (n != 0)
            {
                sumDigits += n % 10;
                Console.Write(n%10);
                n /= 10;    
            }

            Console.WriteLine();
            Console.WriteLine("Sum of digits: {0}", sumDigits);


            //zadacha 11
            int newNumber;
            do
            {
                Console.Write("Enter a number between 5 and 50: ");
                newNumber = int.Parse(Console.ReadLine());
            }
            while (newNumber < 5 || newNumber > 50);

        }
    }
}
