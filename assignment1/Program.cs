using System;

class AllPrograms
{
    static void Main()
    {
        int choice;

        do
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Even or Odd");
            Console.WriteLine("2. Prime Number");
            Console.WriteLine("3. Palindrome");
            Console.WriteLine("4. Reverse Number");
            Console.WriteLine("5. Factorial");
            Console.WriteLine("6. Fibonacci Series");
            Console.WriteLine("7. Exit");
            Console.Write("Enter your choice: ");

            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter a number: ");
                    int n1 = int.Parse(Console.ReadLine());
                    Console.WriteLine(n1 % 2 == 0 ? "Even" : "Odd");
                    break;

                case 2:
                    Console.Write("Enter a number: ");
                    int n2 = int.Parse(Console.ReadLine());
                    bool isPrime = true;

                    if (n2 <= 1) isPrime = false;
                    for (int i = 2; i <= Math.Sqrt(n2); i++)
                    {
                        if (n2 % i == 0)
                        {
                            isPrime = false;
                            break;
                        }
                    }
                    Console.WriteLine(isPrime ? "Prime Number" : "Not a Prime Number");
                    break;

                case 3:
                    Console.Write("Enter a number: ");
                    int n3 = int.Parse(Console.ReadLine());
                    int temp = n3, rev = 0;

                    while (temp > 0)
                    {
                        rev = rev * 10 + temp % 10;
                        temp /= 10;
                    }
                    Console.WriteLine(n3 == rev ? "Palindrome" : "Not a Palindrome");
                    break;

                case 4:
                    Console.Write("Enter a number: ");
                    int n4 = int.Parse(Console.ReadLine());
                    int reverse = 0;

                    while (n4 > 0)
                    {
                        reverse = reverse * 10 + n4 % 10;
                        n4 /= 10;
                    }
                    Console.WriteLine("Reverse: " + reverse);
                    break;

                case 5:
                    Console.Write("Enter a number: ");
                    int n5 = int.Parse(Console.ReadLine());
                    long fact = 1;

                    for (int i = 1; i <= n5; i++)
                        fact *= i;

                    Console.WriteLine("Factorial: " + fact);
                    break;

                case 6:
                    Console.Write("Enter number of terms: ");
                    int terms = int.Parse(Console.ReadLine());
                    int a = 0, b = 1;

                    Console.Write("Fibonacci Series: ");
                    for (int i = 1; i <= terms; i++)
                    {
                        Console.Write(a + " ");
                        int c = a + b;
                        a = b;
                        b = c;
                    }
                    Console.WriteLine();
                    break;

                case 7:
                    Console.WriteLine("Exiting program...");
                    break;

                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }
        } while (choice != 7);
    }
}

