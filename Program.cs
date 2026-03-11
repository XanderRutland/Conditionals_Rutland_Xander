namespace Conditionals_Rutland_Xander
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a whole number");

            int number = Convert.ToInt32(Console.ReadLine());

            if (number <= 0)
            {
                Console.WriteLine(number + " is negative");
            }
            else if (number >= 0)
            {
                Console.WriteLine(number + " is positive");
            }
            else
            {
                Console.WriteLine("Your number is zero.");
            }


            if (number % 2 == 0)
            {
                Console.WriteLine(number + " is even");
            }
            else
            {
                Console.WriteLine(number + " is odd");
            }

            Console.WriteLine("Type in two more whole numbers.");
            int num = Convert.ToInt32(Console.ReadLine());

            int scale = Convert.ToInt32(Console.ReadLine());

           int frst = Math.Max (num, scale);
            int scnd = Math.Max(frst, number);

            Console.WriteLine("The largest of " + number + ", " + num + ", and " + scale + " is:" + scnd);

            Console.WriteLine("Enter a capital grade letter.");

            char letter = Console.ReadKey().KeyChar;

                switch (letter)
            {
                case 'A':
                    Console.WriteLine(" Superior");
                    break;
                case 'B':
                    Console.WriteLine(" Very Good");
                    break;
                case 'C':
                    Console.WriteLine(" Average");
                    break;
                case 'D':
                    Console.WriteLine(" Below Average");
                    break;
                case 'F':
                    Console.WriteLine(" Fail");
                    break;
            default:
                    Console.WriteLine("Enter A, B, C, D, or F.");
                    break;
            }


        }
    }
}
