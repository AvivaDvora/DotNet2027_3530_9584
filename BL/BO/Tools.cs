namespace BO;

using System.Collections;
using System.Reflection;
using System.Text;

internal static class Tools
{
    // ---------- הדפסת ישויות (Reflection) ----------

    public static string ToStringProperty<T>(this T o) => ((object?)o).ToStringProperty();

    public static string ToStringProperty(this object? o)
    {
        if (o is null) return "null";

        StringBuilder sb = new();
        foreach (PropertyInfo prop in o.GetType().GetProperties())
        {
            object? value = prop.GetValue(o);

            if (value is IEnumerable list and not string)
            {
                sb.AppendLine($"{prop.Name}: [");
                foreach (object? item in list)
                {
                    if (item is null) { sb.AppendLine("  null"); continue; }

                    string inner = item.ToStringProperty();
                    foreach (string line in inner.Split('\n', StringSplitOptions.RemoveEmptyEntries))
                        sb.AppendLine($"  {line}");
                }
                sb.AppendLine("]");
            }
            else
            {
                sb.AppendLine($"{prop.Name}: {value}");
            }
        }
        return sb.ToString();
    }

    // ---------- המרות DO → BO ----------

    public static BO.Answer ToBO(this DO.Answer doAnswer) => new()
    {
        Id = doAnswer.Id,
        QuestionId = doAnswer.QuestionId,
        Content = doAnswer.Content,
        CorrectAnswer = false // נקבע ב-QuestionImplementation לפי CorrectAnswerId
    };

    public static BO.Test ToBO(this DO.Test doTest) => new()
    {
        Id = doTest.Id,
        Subject = (BO.Subject)(int)doTest.Subject,
        ExamDate = doTest.ExamDate,
        NumOfQuestions = doTest.NumOfQuestions
    };

    public static BO.QuestionForStudent ToBO(this DO.QuestionForStudent doQfs) => new()
    {
        StudentId = doQfs.StudentId,
        TestId = doQfs.TestId,
        QuestionId = doQfs.QuestionId,
        SelectedAnswerId = doQfs.SelectedAnswerId
    };

    public static BO.Student ToBO(this DO.Student doStudent) => new()
    {
        Id = doStudent.Id,
        Name = doStudent.Name,
        TestId = doStudent.TestId,
        Score = doStudent.Score
        // אין QuestionForStudents ב-DO – הוא נבנה רק בזמן בחינה
    };

    public static BO.Question ToBO(this DO.Question doQuestion, IEnumerable<DO.Answer> doAnswers) => new()
    {
        Id = doQuestion.Id,
        Subject = (BO.Subject)(int)doQuestion.Subject,
        Content = doQuestion.Content,
        CorrectAnswerId = doQuestion.CorrectAnswerId,
        Answers = doAnswers.Select(a => new BO.Answer
        {
            Id = a.Id,
            QuestionId = a.QuestionId,
            Content = a.Content,
            CorrectAnswer = a.Id == doQuestion.CorrectAnswerId
        }).ToList()
    };

    // ---------- המרות BO → DO ----------

    public static DO.Answer ToDO(this BO.Answer boAnswer) => new()
    {
        Id = boAnswer.Id,
        QuestionId = boAnswer.QuestionId,
        Content = boAnswer.Content ?? string.Empty
        // CorrectAnswer אינו קיים ב-DO – החלטה של BL בלבד
    };

    public static DO.QuestionForStudent ToDO(this BO.QuestionForStudent boQfs) => new()
    {
        StudentId = boQfs.StudentId,
        TestId = boQfs.TestId,
        QuestionId = boQfs.QuestionId,
        SelectedAnswerId = boQfs.SelectedAnswerId
    };

    public static DO.Student ToDO(this BO.Student boStudent) => new()
    {
        Id = boStudent.Id,
        Name = boStudent.Name ?? string.Empty,
        TestId = boStudent.TestId,
        Score = boStudent.Score
    };

    public static DO.Test ToDO(this BO.Test boTest) => new()
    {
        Id = boTest.Id,
        Subject = (DO.Subject)(int)boTest.Subject,
        ExamDate = boTest.ExamDate,
        NumOfQuestions = boTest.NumOfQuestions
    };

    public static DO.Question ToDO(this BO.Question boQuestion) => new()
    {
        Id = boQuestion.Id,
        Subject = (DO.Subject)(int)boQuestion.Subject,
        Content = boQuestion.Content ?? string.Empty,
        CorrectAnswerId = boQuestion.CorrectAnswerId
    };
}