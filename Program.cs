using DesignPatterns.Common;
using DesignPatterns.Registry;

namespace DesignPatterns
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Select Design Pattern Category:");
                Console.WriteLine("1. Creational");
                Console.WriteLine("2. Structural");
                Console.WriteLine("3. Behavioral");
                Console.WriteLine("0. Exit");

                if (!int.TryParse(Console.ReadLine(), out int categoryChoice) || categoryChoice == 0)
                {
                    return;
                }

                var category = (PatternCategory)categoryChoice;

                if (!PatternRegistry.Patterns.ContainsKey(category))
                {
                    continue;
                }

                Console.Clear();
                Console.WriteLine($"Patterns in {category}");

                var patterns = PatternRegistry.Patterns[category];
                foreach (var p in patterns)
                {
                    Console.WriteLine($"{p.Key}. {p.Value.PatternName}");
                }

                Console.WriteLine("0. Back");

                if (!int.TryParse(Console.ReadLine(), out int patternChoice) || patternChoice == 0)
                {
                    continue;
                }

                if (!patterns.ContainsKey(patternChoice))
                {
                    continue;
                }

                Console.Clear();
                Console.WriteLine("Select Implementation:");
                Console.WriteLine("1. Structural");
                Console.WriteLine("2. Real-World");

                if (!int.TryParse(Console.ReadLine(), out int implementationChoice))
                {
                    continue;
                }

                var implementation = (ImplementationType)implementationChoice;

                var factory = patterns[patternChoice];
                var pattern = factory.Create(implementation);

                Console.Clear();
                pattern.Execute();

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }
    }
}
