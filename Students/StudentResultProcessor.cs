using System;
using System.Collections.Generic;
using System.IO;

namespace DCIT318_Assignments.Q4_Students
{
    public class StudentResultProcessor
    {
        public List<Student> ReadStudentsFromFile(string inputFilePath)
        {
            var students = new List<Student>();
            if (!File.Exists(inputFilePath)) throw new FileNotFoundException("Input file not found.", inputFilePath);

            using var reader = new StreamReader(inputFilePath);
            string? line;
            int lineNo = 0;
            while ((line = reader.ReadLine()) != null)
            {
                lineNo++;
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split(',');
                if (parts.Length < 3) throw new MissingFieldException($"Line {lineNo}: missing fields.");
                if (!int.TryParse(parts[0].Trim(), out int id)) throw new InvalidScoreFormatException($"Line {lineNo}: invalid ID.");
                var name = parts[1].Trim();
                if (!int.TryParse(parts[2].Trim(), out int score)) throw new InvalidScoreFormatException($"Line {lineNo}: invalid score.");
                students.Add(new Student(id, name, score));
            }

            return students;
        }

        public void WriteReportToFile(List<Student> students, string outputFilePath)
        {
            using var writer = new StreamWriter(outputFilePath);
            foreach (var s in students)
            {
                writer.WriteLine($"{s.FullName} (ID: {s.Id}): Score = {s.Score}, Grade = {s.GetGrade()}");
            }
        }
    }
}