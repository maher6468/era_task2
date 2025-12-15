using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int>();
        char choice;

        do
        {
            Console.WriteLine("--- Main Menu ---");
            Console.WriteLine("P - Print numbers");
            Console.WriteLine("A - Add a number");
            Console.WriteLine("M - Display mean");
            Console.WriteLine("S - Display smallest number");
            Console.WriteLine("L - Display largest number");
            Console.WriteLine("F - Find a number");
            Console.WriteLine("C - Clear list");
            Console.WriteLine("Q - Quit");

            Console.Write("Enter your choice: ");
            choice = char.ToUpper(Console.ReadLine()[0]);

            switch (choice)
            {
                case 'P':
                    if (numbers.Count == 0)
                        Console.WriteLine("[] - List is empty");
                    else
                    {
                        Console.Write("[ ");
                        for (int i = 0; i < numbers.Count; i++)
                            Console.Write(numbers[i] + " ");
                        Console.WriteLine("]");
                    }
                    break;

                case 'A':
                    Console.Write("Enter a number to add: ");
                    int num = Convert.ToInt32(Console.ReadLine());
                    numbers.Add(num);
                    Console.WriteLine($"{num} added");
                    break;

                case 'M':
                    if (numbers.Count == 0)
                    {
                        Console.WriteLine("Unable to calculate mean - list is empty");
                    }
                    else
                    {
                        int sum = 0;
                        for (int i = 0; i < numbers.Count; i++)
                            sum += numbers[i];

                        double mean = (double)sum / numbers.Count;
                        Console.WriteLine($"Mean = {mean}");
                    }
                    break;

                case 'S':
                    if (numbers.Count == 0)
                    {
                        Console.WriteLine("Unable to determine the smallest number - list is empty");
                    }
                    else
                    {
                        int smallest = numbers[0];
                        for (int i = 1; i < numbers.Count; i++)
                        {
                            if (numbers[i] < smallest)
                                smallest = numbers[i];
                        }
                        Console.WriteLine($"The smallest number is {smallest}");
                    }
                    break;

                case 'L':
                    if (numbers.Count == 0)
                    {
                        Console.WriteLine("Unable to determine the largest number - list is empty");
                    }
                    else
                    {
                        int largest = numbers[0];
                        for (int i = 1; i < numbers.Count; i++)
                        {
                            if (numbers[i] > largest)
                                largest = numbers[i];
                        }
                        Console.WriteLine($"The largest number is {largest}");
                    }
                    break;

                case 'F':
                    if (numbers.Count == 0)
                    {
                        Console.WriteLine("List is empty");
                    }
                    else
                    {
                        Console.Write("Enter number to find: ");
                        int search = Convert.ToInt32(Console.ReadLine());
                        bool found = false;

                        for (int i = 0; i < numbers.Count; i++)
                        {
                            if (numbers[i] == search)
                            {
                                found = true;
                                break;
                            }
                        }

                        if (found == true)
{
    Console.WriteLine("Number found");
}
else
{
    Console.WriteLine("Number not found");
}

                    }
                    break;

                case 'C':
                    numbers.Clear();
                    Console.WriteLine("List cleared");
                    break;

                case 'Q':
                    Console.WriteLine("Goodbye ");
                    break;

                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }

        } while (choice != 'Q');
    }
}

