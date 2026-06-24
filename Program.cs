using System;

// Course names used throughout the program
string[] courses = {
    "Programming with C#",
    "Database Systems",
    "Computer Networks",
    "Web Development",
    "Mathematics for Computing"
};

// Initialize array of 3 students and data entry flag
Student[] students = new Student[3];
bool dataEntered = false;

// Main program loop — runs until user selects Exit
while (true)
{
    // Display menu header in cyan
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("\n===== STUDENT RESULTS PROCESSING SYSTEM =====");
    Console.ResetColor();

    Console.WriteLine("1. Enter Student Results");
    Console.WriteLine("2. View Student Report");
    Console.WriteLine("3. Exit");
    Console.Write("Choose an option: ");

    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            // Clear screen before data entry begins
            Console.Clear();

            // Loop through all 3 students
            for (int i = 0; i < 3; i++)
            {
                // Initialize scores array for each student
                students[i].Scores = new double[5];

                Console.WriteLine($"\nEnter details for Student {i + 1}");
                Console.WriteLine(new string('-', 35));

                // Collect student personal details
                Console.Write("Enter full name: ");
                students[i].Name = Console.ReadLine() ?? "";

                Console.Write("Enter student ID: ");
                students[i].ID = Console.ReadLine() ?? "";

                Console.Write("Enter programme: ");
                students[i].Programme = Console.ReadLine() ?? "";

                Console.Write("Enter level: ");
                students[i].Level = Console.ReadLine() ?? "";

                Console.WriteLine();

                // Collect and validate scores for all 5 courses
                for (int j = 0; j < courses.Length; j++)
                {
                    while (true)
                    {
                        Console.Write($"Enter score for {courses[j]}: ");
                        string input = Console.ReadLine() ?? "";

                        // Validate: must be a valid number between 0 and 100
                        if (double.TryParse(input, out double score) && score >= 0 && score <= 100)
                        {
                            students[i].Scores[j] = score;
                            break;
                        }

                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid score. Score must be between 0 and 100.");
                        Console.ResetColor();
                    }
                }

                // Calculate total, average, grade, and status for this student
                CalculateResults(ref students[i]);
            }

            // Mark data as successfully entered
            dataEntered = true;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nAll student data entered successfully!");
            Console.ResetColor();
            break;

        case "2":
            // Guard: ensure data has been entered before showing report
            if (!dataEntered)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nNo student data entered yet. Please select option 1 first.");
                Console.ResetColor();
                break;
            }

            // Display report header in green
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n===== STUDENT RESULTS REPORT =====");
            Console.ResetColor();

            // Display full report for each of the 3 students
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nStudent Name: {students[i].Name}");
                Console.WriteLine($"Student ID: {students[i].ID}");
                Console.WriteLine($"Programme: {students[i].Programme}");
                Console.WriteLine($"Level: {students[i].Level}");
                Console.WriteLine();

                // Display score for each course
                for (int j = 0; j < courses.Length; j++)
                {
                    Console.WriteLine($"{courses[j]}: {students[i].Scores[j]}");
                }

                Console.WriteLine();
                Console.WriteLine($"Total Score: {students[i].Total}");
                Console.WriteLine($"Average Score: {students[i].Average:F2}");
                Console.WriteLine($"Grade: {students[i].Grade}");
                Console.WriteLine($"Status: {students[i].Status}");
                Console.WriteLine("----------------------------------------");
            }
            break;

        case "3":
            // Exit the application gracefully
            Console.WriteLine("\nThank you for using the Student Results Processing System.");
            Environment.Exit(0);
            break;

        default:
            // Handle any invalid menu input
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nInvalid option. Please enter 1, 2, or 3.");
            Console.ResetColor();
            break;
    }
}

// Calculates and assigns Total, Average, Grade, and Status for a student
static void CalculateResults(ref Student s)
{
    // Sum all 5 course scores
    s.Total = 0;
    for (int i = 0; i < s.Scores.Length; i++)
    {
        s.Total += s.Scores[i];
    }

    // Compute average from total
    s.Average = s.Total / 5;

    // Assign letter grade based on average score
    if (s.Average >= 80)
        s.Grade = 'A';
    else if (s.Average >= 70)
        s.Grade = 'B';
    else if (s.Average >= 60)
        s.Grade = 'C';
    else if (s.Average >= 50)
        s.Grade = 'D';
    else
        s.Grade = 'F';

    // Assign academic status based on average
    s.Status = s.Average >= 50 ? "Passed" : "Failed";
}

// Student struct: holds all data for a single student
struct Student
{
    public string Name;
    public string ID;
    public string Programme;
    public string Level;
    public double[] Scores;   // Scores for 5 courses
    public double Total;      // Sum of all scores
    public double Average;    // Average score (Total / 5)
    public char Grade;        // Letter grade (A–F)
    public string Status;     // "Passed" or "Failed"
}