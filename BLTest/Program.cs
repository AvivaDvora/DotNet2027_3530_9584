using BlApi;
using DalTest;
using BO;
using BlApi;
using BlImplementation;

namespace BLTest;

public static class Program
{
    private static readonly IBl s_bl = BlApi.Factory.Get();

    public static void Main()
    {
        Initialization.Initialize();

        while (true)
        {
            try
            {
                if (!RunExamFlow()) break;
            }
            catch (BO.BlInvalidInputException ex)
            {
                Console.WriteLine($"⚠️ Invalid input: {ex.Message}");
            }
            catch (BO.BlDoesNotExistException ex)
            {
                Console.WriteLine($"🔍 Not found: {ex.Message}");
            }
            catch (BO.BlAlreadyExistsException ex)
            {
                Console.WriteLine($"📌 Already exists: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                if (ex.InnerException is not null)
                    Console.WriteLine($"↳ Inner: {ex.InnerException.Message}");
            }
        }
    }

    private static bool RunExamFlow()
    {
        Console.WriteLine();
        Console.WriteLine("=== 📝 Exam System ===");

        int? studentId = ReadIntOrNull("Enter student ID (0 to exit)");
        if (studentId is null) return false;
        if (studentId == 0) return false;

        var existing = s_bl.Student.Read(studentId.Value);
        if (existing is null)
            throw new BO.BlDoesNotExistException($"Student {studentId} does not exist");

        var tests = s_bl.Student.GetTestsForStudent(studentId.Value).ToList();
        if (tests.Count == 0)
        {
            Console.WriteLine("ℹ️ No available tests for this student.");
            return true;
        }

        Console.WriteLine("📋 Available tests:");
        for (int i = 0; i < tests.Count; i++)
            Console.WriteLine($"  {i + 1}. {tests[i]}");

        int pick = ReadIntInRange($"Choose a test (1-{tests.Count})", 1, tests.Count);
        var chosen = tests[pick - 1];

        var student = new BO.Student
        {
            Id = existing.Id,
            Name = existing.Name,
            TestId = chosen.Id,
            Score = 0
        };

        var questions = s_bl.Student.StartTest(student).ToList();

        if (questions.Count == 0)
        {
            Console.WriteLine("ℹ️ Test has no questions.");
            return true;
        }

        if (questions.Any(q => q.Answers.Count == 0))
            throw new BO.BlInvalidInputException("StartTest returned a question without answers");

        var answers = new List<BO.QuestionForStudent>();

        foreach (var q in questions)
        {
            Console.WriteLine();
            Console.WriteLine($"❓ Question #{q.Id} (subject: {q.Subject})");
            Console.WriteLine($"  {q.Content}");

            var validIds = q.Answers.Select(a => a.Id).ToHashSet();
            foreach (var a in q.Answers)
                Console.WriteLine($"    [{a.Id}] {a.Content}");

            int answerId;
            do
            {
                answerId = ReadIntInRange("Select answer ID", validIds.Min(), validIds.Max());
                if (!validIds.Contains(answerId))
                    Console.WriteLine("⚠️ This answer does not belong to the current question, try again.");
            } while (!validIds.Contains(answerId));

            answers.Add(new BO.QuestionForStudent
            {
                StudentId = student.Id,
                TestId = student.TestId,
                QuestionId = q.Id,
                SelectedAnswerId = answerId
            });
        }

        Console.WriteLine();
        Console.WriteLine("📊 Your answers:");
        foreach (var a in answers)
            Console.WriteLine($"  Question {a.QuestionId} → Answer {a.SelectedAnswerId}");

        var final = new BO.Student
        {
            Id = student.Id,
            Name = student.Name,
            TestId = student.TestId,
            Score = 0,
            QuestionForStudents = answers
        };

        s_bl.Student.CheckTest(final);

        var saved = s_bl.Student.Read(final.Id);
        Console.WriteLine();
        Console.WriteLine($"✅ Done! Final score: {saved?.Score}");
        return true;
    }

    private static int? ReadIntOrNull(string prompt)
    {
        Console.Write($"{prompt}: ");
        string? line = Console.ReadLine();
        if (line is null)
        {
            Console.WriteLine("👋 Input closed.");
            return null;
        }
        return int.TryParse(line, out int v) ? v : null;
    }

    private static int ReadIntInRange(string prompt, int min, int max)
    {
        if (min > max)
            throw new BO.BlInvalidInputException("Internal range error");

        while (true)
        {
            int? v = ReadIntOrNull($"{prompt} [{min}-{max}]");
            if (v is null) continue;
            if (v >= min && v <= max) return v.Value;
            Console.WriteLine("⚠️ Out of range, try again.");
        }
    }
}