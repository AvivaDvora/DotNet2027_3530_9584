namespace BlImplementation;

using BlApi;
using static BO.Tools;

internal class StudentImplementation : IStudent
{
    private const int PassMark = 70;
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;

    // --- CRUD בסיסי ---
    public int Create(BO.Student item) => _dal.Student.Create(item.ToDO());
    public BO.Student? Read(int id) => _dal.Student.Read(id)?.ToBO();
    public void Update(BO.Student item) => _dal.Student.Update(item.ToDO());
    public void Delete(int id) => _dal.Student.Delete(id);

    public IEnumerable<BO.Student> ReadAll(Func<BO.Student, bool>? filter = null)
    {
        var q = _dal.Student.ReadAll().Select(s => s.ToBO());
        return filter is null ? q.ToList() : q.Where(filter).ToList();
    }

    public BO.Student? Read(Func<BO.Student, bool> filter)
        => _dal.Student.ReadAll().Select(s => s.ToBO()).FirstOrDefault(filter);


    /// <summary>
    /// בדיקות שהתלמיד צריך לעבור: תאריך לא עבר, וציון מתחת ל-70/ריק.
    /// </summary>
    public IEnumerable<BO.Test> GetTestsForStudent(int studentId)
    {
        try
        {
            
            var failingTests = from s in _dal.Student.ReadAll(st => st.Id == studentId)
                               where s.Score < PassMark
                               select s.TestId;

            return (from t in _dal.Test.ReadAll(t => failingTests.Contains(t.Id) && t.ExamDate >= DateTime.Now)
                    select t.ToBO()).ToList();
        }
        catch (DO.DalException ex)
        {
            throw new BO.BlDoesNotExistException("שגיאה בשליפת בדיקות לתלמיד", ex);
        }
    }

    
    public IEnumerable<BO.Question> StartTest(BO.Student student)
    {
        try
        {
            DO.Test? doTest = _dal.Test.Read(student.TestId)
                ?? throw new BO.BlDoesNotExistException($"המבחן {student.TestId} לא קיים");

            // כל השאלות של הנושא
            List<DO.Question> pool = _dal.Question.ReadAll(q => q.Subject == doTest.Subject);

            if (pool.Count < doTest.NumOfQuestions)
                throw new BO.BlInvalidInputException(
                    $"אין מספיק שאלות בנושא {doTest.Subject}: יש {pool.Count}, נדרשות {doTest.NumOfQuestions}");

            // בחירה אקראית של N שאלות שונות
            Random rnd = new();
            List<DO.Question> picked = pool.OrderBy(_ => rnd.Next()).Take(doTest.NumOfQuestions).ToList();

            return picked.Select(q => new QuestionImplementation().Read(q.Id)!).ToList();
        }
        catch (DO.DalException ex)
        {
            throw new BO.BlDoesNotExistException("שגיאה בהתחלת בחינה", ex);
        }
    }

    public void CheckTest(BO.Student student)
    {
        try
        {
            DO.Test? doTest = _dal.Test.Read(student.TestId)
                ?? throw new BO.BlDoesNotExistException($"המבחן {student.TestId} לא קיים");

            int correct = 0;

            foreach (BO.QuestionForStudent qfs in student.QuestionForStudents)
            {
                // 1) שמירת התשובה שנבחרה
                _dal.QuestionForStudent.Create(qfs.ToDO());

                // 2) בדיקה אם נכונה
                DO.Question? doQ = _dal.Question.Read(qfs.QuestionId);
                if (doQ is not null && doQ.CorrectAnswerId == qfs.SelectedAnswerId)
                    correct++;
            }

            // 3) חישוב ציון (0–100)
            int score = doTest.NumOfQuestions == 0
                ? 0
                : (int)Math.Round(100.0 * correct / doTest.NumOfQuestions);

            // 4) עדכון התלמיד
            _dal.Student.Update(new BO.Student
            {
                Id = student.Id,
                Name = student.Name,
                TestId = student.TestId,
                Score = score
            }.ToDO());
        }
        catch (DO.DalException ex)
        {
            throw new BO.BlDoesNotExistException("שגיאה בבדיקת הבחינה", ex);
        }
    }
}
