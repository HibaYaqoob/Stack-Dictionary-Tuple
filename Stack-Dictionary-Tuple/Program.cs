namespace Stack_Dictionary_Tuple
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Stack: LIFO (Last In, First Out) data structure
            // Top 
            // plate 3  <- Last added, First one removed
            // plate 2
            // plate 1  <- First added, Last one removed


            // Creating a stack:
            Stack<string> books = new Stack<string>();

            // Adding items to the stack (Push):
            books.Push("Math");
            books.Push("IT");
            books.Push("English");
            // Displaying the stack:
            foreach (var book in books)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine("Books in the stack: "+ books);

            // Removing the top item from the stack (Pop):
            books.Pop();
            foreach (var book in books)
            {
               Console.WriteLine("The stack after removing the top: " + books);

            }

            // Displaying the top item without removing it (Peek):
            Console.WriteLine("The top item in the stack is: " + books.Peek());

            // Count the number of items in the stack:
            Console.WriteLine("The number of items in the stack: " + books.Count());

            // To remove all items from the stack, you can use the Clear method:
            books.Clear();

            // Asking user to enter a number of items to add to the stack;

            Stack<int> numbers = new Stack<int>();

            while (true)
            {
                Console.Write("Enter a number (or -1 to stop): ");
                int num = int.Parse(Console.ReadLine());

                if (num == -1)
                {
                    break;
                }

                numbers.Push(num);
            }

            Console.WriteLine("\nStack contents:");

            foreach (int number in numbers)
            {
                Console.WriteLine(number);
            }

        }
    }
}
