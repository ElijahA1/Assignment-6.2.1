using System.ComponentModel.DataAnnotations;

namespace Assignment_6._2._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StackArray<int> intStack = new(5);
            StackArray<string> stringStack = new(3);

            // Push Elements
            intStack.Push(1);
            intStack.Push(2);
            intStack.Push(3);
            intStack.Push(4);
            intStack.Push(5);

            stringStack.Push("Bottom");
            stringStack.Push("Middle");
            stringStack.Push("Top");

            // Display all Elements
            intStack.Display();
            Console.WriteLine();
            stringStack.Display();

            // Pop and display stack tops
            Console.WriteLine("Int stack Pop: " + intStack.Pop());
            Console.WriteLine("String stack Pop: " + stringStack.Pop());
            Console.WriteLine();

            // Display all elements
            intStack.Display();
            Console.WriteLine();
            stringStack.Display();

            Console.ReadKey();
        }
    }

}
