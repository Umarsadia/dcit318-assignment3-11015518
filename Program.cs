using System.Reflection;
using DCIT318_Assignments.Q1_Finance;
using DCIT318_Assignments.Q2_Healthcare;
using DCIT318_Assignments.Q3_Warehouse;
using DCIT318_Assignments.Q4_Students;
using DCIT318_Assignments.Q5_Inventory;

namespace DCIT318_Assignments
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n--- DCIT318 Assignments (Questions 1-5) ---");
                Console.WriteLine("1. Question 1 — Finance Management");
                Console.WriteLine("2. Question 2 — Healthcare System");
                Console.WriteLine("3. Question 3 — Warehouse Inventory");
                Console.WriteLine("4. Question 4 — Student Results (file I/O)");
                Console.WriteLine("5. Question 5 — Inventory Logger (file persist)");
                Console.WriteLine("6. Exit");
                Console.Write("Enter choice: ");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        new FinanceApp().Run();
                        break;
                    case "2":
                        new HealthSystemApp().Run();
                        break;
                    case "3":
                        new WareHouseManager().RunDemo();
                        break;
                    case "4":
                        RunStudentProcessor();
                        break;
                    case "5":
                        RunInventoryLoggerDemo();
                        break;
                    case "6":
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        static void RunStudentProcessor()
        {
            var processor = new StudentResultProcessor();
            var input = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "students.txt");
            var output = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "students_report.txt");

            try
            {
                var students = processor.ReadStudentsFromFile(input);
                processor.WriteReportToFile(students, output);
                Console.WriteLine($"Report written to {output}");
            }
            catch (System.IO.FileNotFoundException)
            {
                Console.WriteLine("Input file not found. Create 'students.txt' in the project folder.");
            }
            catch (InvalidScoreFormatException ex)
            {
                Console.WriteLine($"Invalid score format: {ex.Message}");
            }
            catch (StudentMissingFieldException ex)
            {
                Console.WriteLine($"Missing field: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }

        static void RunInventoryLoggerDemo()
        {
            var file = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "inventory.json");
            var app = new InventoryApp(file);
            app.SeedSampleData();
            app.SaveData();

            // Simulate new session
            var app2 = new InventoryApp(file);
            app2.LoadData();
            app2.PrintAllItems();
        }
    }
}
