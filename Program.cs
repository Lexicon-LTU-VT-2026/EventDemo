using System;
using System.Collections.Generic;
using System.Linq;

namespace EventDemo
{
    class Program
    {
        static void Main()
        {
            List<int> numbers = new() { 3, 8, 1, 10, 5 };

            Func<int, bool> isEven = n => n % 2 == 0;

            var evens = numbers.Where(isEven).ToList();

            Console.WriteLine(string.Join(", ", evens)); // 8, 10

            var button = new Button();
            button.Clicked += () => Console.WriteLine("Knappen klickades!");
            button.SimulateClick();
        }
    }

    class Button
    {
        public event Action? Clicked;

        public void SimulateClick()
        {
            Clicked?.Invoke();
        }
    }
}
