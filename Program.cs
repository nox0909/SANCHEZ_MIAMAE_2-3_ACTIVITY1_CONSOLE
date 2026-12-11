using System;
class Program
{
    static void Main(String[] args)
    {
        bool evaluateAnother = true;

        while (evaluateAnother)
        {
            Console.Clear();
            Console.WriteLine("=== Student Grade Evaluation ===\n");

            string fullName = GetValidName("Enter student's name: ");

            int quiz = GetValidGrade("Enter Quiz grade: ");
            int midterm = GetValidGrade("Enter Midterm Examination grade: ");
            int finalExam = GetValidGrade("Enter Final Examination grade: ");

            double finalGrade = (quiz * 0.30) + (midterm * 0.30) + (finalExam * 0.40);

            // 4. Determine academic standing
            string standing = finalGrade >= 75 ? "Passed" : "Failed";

            // 5. Display results formatted to 2 decimal places
            Console.WriteLine("\n--- Evaluation Report ---");
            Console.WriteLine($"Student Name     : {fullName}");
            Console.WriteLine($"Final Grade      : {finalGrade:F2}");
            Console.WriteLine($"Academic Standing: {standing}");
            Console.WriteLine("-------------------------\n");

            // 6. Ask to evaluate another student
            evaluateAnother = AskToContinue("Do you want to evaluate another student? (Y/N): ");
        }

        Console.WriteLine("\nEvaluation ended. Press any key to exit.");
        Console.ReadKey();
    }
    static string GetValidName(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(input))
        {
            Console.Write("Name cannot be empty. Please enter the student's full name: ");
            input = Console.ReadLine();
        }
        return input.Trim();
    }
    static int GetValidGrade(string prompt)
    {
        int grade;
        Console.Write(prompt);

        while (!int.TryParse(Console.ReadLine(), out grade) || grade < 1 || grade > 100)
        {
            Console.Write("Invalid input. Please enter a numeric grade from 1 to 100: ");
        }

        return grade;
    }

    // Helper method to handle Y/N loop prompt cleanly
    static bool AskToContinue(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? response = Console.ReadLine()?.Trim().ToUpper();

            if (response == "Y" || response == "YES")
                return true;
            if (response == "N" || response == "NO")
                return false;

            Console.WriteLine("Invalid choice. Please enter Y or N.");
        }
    }
}

     
