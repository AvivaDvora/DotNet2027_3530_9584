using BlApi;
using DalTest;
using System;
using BL;
using System.Collections.Generic;

namespace BLTest;

public static class Program
{
    private static readonly IBl s_bl = BlApi.Factory.Get();

    public static void Main()
    {
        Initialization.Initialize();
        try
        {
            RunExamFlow();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error: {ex.Message}");
            if (ex.InnerException is not null)
                Console.WriteLine($"↳ Inner: {ex.InnerException.Message}");
        }
    }

    private static void RunExamFlow()
    {
        Console.WriteLine("=== 📝 Exam System ===");

        int studentId = ReadInt("Enter student ID");
        var tests = s_bl.Student.GetTestsForStudent(studentId);

        if (tests.Count == 0)
        {
            Console.WriteLine("ℹ️ No available tests for this student.");
            return;
        }

        Console.WriteLine("📋 Available tests:");
        for (int i = 0; i < tests.Count; i++)
            Console.WriteLine($"  {i + 1}. {tests[i]}");

        int pick = ReadInt($"Choose a test (1-{tests.Count})");
        if (pick < 1 || pick > tests.Count)
            throw new ArgumentException("Invalid selection");

        var chosenTest = tests[pick - 1];
        var student = new BO.Student
        {
            Id = studentId,
            TestId = chosenTest.Id,
            Name = "Person 1",
            Score = 0
        };

        var questions = s_bl.Student.StartTest(student);
        var answers = new List<BO.QuestionForStudent>();

        foreach (var q in questions)
        {
            Console.WriteLine();
            Console.WriteLine($"❓ Question #{q.Id} (subject: {q.Subject})");
            Console.WriteLine($"  {q.Content}");
            foreach (var a in q.Answers)
                Console.WriteLine($"    [{a.Id}] {a.Content}");

            int answerId = ReadInt("Select answer ID");
            answers.Add(new BO.QuestionForStudent
            {
                StudentId = student.Id,
                TestId = student.TestId,
                QuestionId = q.Id,
                SelectedAnswerId = answerId
            });
        }

        student = new BO.Student
        {
            Id = student.Id,
            Name = student.Name,
            TestId = student.TestId,
            Score = 0,
            QuestionForStudents = answers
        };
        s_bl.Student.CheckTest(student);

        var result = s_bl.Student.Read(student.Id);
        Console.WriteLine();
        Console.WriteLine($"✅ Done! Final score: {result?.Score}");
    }

    private static int ReadInt(string prompt)
    {
        Console.Write($"{prompt}: ");
        return int.TryParse(Console.ReadLine(), out int v)
            ? v
            : throw new ArgumentException("Integer required");
    }
}