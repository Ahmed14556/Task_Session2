using System.Threading.Channels;

namespace Task_Session2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = [];
            char choice;

            do
            {
                Console.WriteLine(" P - Print numbers");
                Console.WriteLine(" A - Add a number");
                Console.WriteLine(" M - Display mean of the numbers");
                Console.WriteLine(" S - Display the smallest number");
                Console.WriteLine(" L - Display the largest number");
                Console.WriteLine(" F - Find a number in the list");
                Console.WriteLine(" E - Count the even numbers");
                Console.WriteLine(" O - Count the odd numbers");
                Console.WriteLine(" C - Clear the list");
                Console.WriteLine(" Q - Print Quit");

                Console.Write("Enter your choice: ");
                choice = Char.ToUpper(Convert.ToChar(Console.ReadLine()));

                switch (choice)
                {
                    case 'P':
                        if (list.Count == 0)
                        {
                            Console.WriteLine("[] - the list is empty");
                        }
                        else
                        {
                            Console.Write("[");
                            for (int i = 0; i < list.Count; i++)
                            {
                                Console.Write($" {list[i]}");
                            }
                            Console.WriteLine(" ]");
                        }
                        break;
                    case 'A':
                        Console.Write("Enter an integer to add: ");
                        int number = Convert.ToInt32((Console.ReadLine()));
                        if(list.Count == 0)
                        {
                            list.Add(number);
                            Console.WriteLine($"{number} added");
                        }
                        else
                        {
                            bool flag = false;
                            for(int i = 0; i < list.Count; i++)
                            {
                                if(number == list[i])
                                {
                                    flag = true;
                                    Console.WriteLine("The number already exists, enter another number");
                                    break;
                                }
                            }
                            if (flag == false)
                            {
                                list.Add(number);
                                Console.WriteLine($"{number} added");
                            }
                        }
                        break;
                    case 'M':
                        if (list.Count == 0)
                        {
                            Console.WriteLine("Unable to calculate the mean - no data");
                        }
                        else
                        {
                            int sum = 0;
                            for (int i = 0; i < list.Count; i++)
                            {
                                sum += list[i];
                            }
                            int mean = sum / list.Count;
                            Console.WriteLine($"Mean: {mean}");
                        }
                        break;
                    case 'S':
                        if (list.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the smallest number - list is empty");
                        }
                        else
                        {
                            int small = list[0];
                            for (int i = 1; i < list.Count; i++)
                            {
                                if (small > list[i])
                                {
                                    small = list[i];
                                }
                            }
                            Console.WriteLine($"The smallest number is {small}");
                        }
                        break;
                    case 'L':
                        if (list.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the largest number - list is empty");
                        }
                        else
                        {
                            int large = list[0];
                            for (int i = 1; i < list.Count; i++)
                            {
                                if (large < list[i])
                                {
                                    large = list[i];
                                }
                            }
                            Console.WriteLine($"The largest number is {large}");
                        }
                        break;
                    case 'F':
                        if (list.Count == 0)
                        {
                            Console.WriteLine("Unable to find the number - list is empty");
                        }
                        else
                        {
                            Console.Write("Enter a number to find: ");
                            int search = Convert.ToInt32(Console.ReadLine());
                            bool flag2 = false;
                            for (int i = 0; i < list.Count; i++)
                            {
                                if (search == list[i])
                                {
                                    flag2 = true;
                                    Console.WriteLine($"{search} found at index {i}");
                                }
                            }
                            if (flag2 == false)
                            {
                                Console.WriteLine("Not found");
                            }
                        }
                        break;
                    case 'E':
                        if (list.Count == 0)
                        {
                            Console.WriteLine("Unable to count the even numbers - list is empty");
                        }
                        else
                        {
                            int even = 0;
                            for(int i = 0; i < list.Count; i++)
                            {
                                if (list[i] % 2 == 0)
                                {
                                    even++;
                                }
                            }
                            Console.WriteLine($"count of even numbers: {even}");
                        }
                        break;
                    case 'O':
                        if (list.Count == 0)
                        {
                            Console.WriteLine("Unable to count the odd numbers - list is empty");
                        }
                        else
                        {
                            int odd = 0;
                            for (int i = 0; i < list.Count; i++)
                            {
                                if (list[i] % 2 != 0)
                                {
                                    odd++;
                                }
                            }
                            Console.WriteLine($"count of odd numbers: {odd}");
                        }
                        break;
                    case 'C':
                        if (list.Count == 0)
                        {
                            Console.WriteLine("The list is already cleared");
                        }
                        else
                        {
                            list.Clear();
                            Console.WriteLine("List cleared");
                        }
                        break;
                    case 'Q':
                        Console.WriteLine("Goodbye");
                        break;
                    default:
                        Console.WriteLine("Unknown selection, please try again");
                        break;
                }
            } while (choice != 'Q');
        }
    }
}

    
