using System;
using System.IO;

namespace FileIOExercise1
{
    class Program
    {
        static void Main()
        {
            // 1. define file path (for this purpose only, on desktop for easy access):
			string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "quiz_test.txt");
            
            // 2. write to file:
			Console.WriteLine("Writing to file...");

            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine("Question 1: What is the result of 2 + 2?");
                writer.WriteLine("Answer: 4");
                writer.WriteLine("---");
                writer.WriteLine("What is the capital of France?");
                writer.WriteLine("Answer: Paris");
                Console.WriteLine($"File written to: {filePath}");		
			}

			

			// 3. read from file:
			Console.WriteLine("\nReading from file...");
			using (StreamReader reader = new StreamReader(filePath))
			{
				string line;
				while ((line = reader.ReadLine()) != null)
				{
					Console.WriteLine(line);
				}
			}

			Console.WriteLine("\nDone!");

			Console.WriteLine("---");

			Console.WriteLine("\nEnter your question: ");
			string userQuestion = Console.ReadLine();

			using (StreamWriter writer = new StreamWriter(filePath, append: true))
			{
				writer.WriteLine(userQuestion);
			}
		}
	}
}