namespace BlImplementation;

using BlApi;
using static BO.Tools;

internal class StudentImplementation : IStudent
{
    private const int PassMark = 70;
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;

    // --- CRUD בסיסי ---
    public int Create(BO.Student item)
    {
        try { return _dal.Student.Create(item.ToDO()); }
        catch (DO.DalDoesNotExistException ex) { throw new BO.BlDoesNotExistException($"Student {item.Id} does not exist", ex); }
        catch (DO.DalAlreadyExistsException ex) { throw new BO.BlAlreadyExistsException($"Student {item.Id} already exists", ex); }
        catch (DO.DalException ex) { throw new BO.BlDataCorruptionException("General DAL error", ex); }
    }

    public BO.Student? Read(int id)
    {
        try { return _dal.Student.Read(id)?.ToBO(); }
        catch (DO.DalDoesNotExistException ex) { throw new BO.BlDoesNotExistException($"Student {id} does not exist", ex); }
        catch (DO.DalAlreadyExistsException ex) { throw new BO.BlAlreadyExistsException($"Student {id} already exists", ex); }
        catch (DO.DalException ex) { throw new BO.BlDataCorruptionException("General DAL error", ex); }
    }

    public void Update(BO.Student item)
    {
        try { _dal.Student.Update(item.ToDO()); }
        catch (DO.DalDoesNotExistException ex) { throw new BO.BlDoesNotExistException($"Student {item.Id} does not exist", ex); }
        catch (DO.DalAlreadyExistsException ex) { throw new BO.BlAlreadyExistsException($"Student {item.Id} already exists", ex); }
        catch (DO.DalException ex) { throw new BO.BlDataCorruptionException("General DAL error", ex); }
    }

    public void Delete(int id)
    {
        try { _dal.Student.Delete(id); }
        catch (DO.DalDoesNotExistException ex) { throw new BO.BlDoesNotExistException($"Student {id} does not exist", ex); }
        catch (DO.DalAlreadyExistsException ex) { throw new BO.BlAlreadyExistsException($"Student {id} already exists", ex); }
        catch (DO.DalException ex) { throw new BO.BlDataCorruptionException("General DAL error", ex); }
    }

    public IEnumerable<BO.Student> ReadAll(Func<BO.Student, bool>? filter = null)
    {
        try
        {
            var q = _dal.Student.ReadAll().Select(s => s.ToBO());
            return filter is null ? q.ToList() : q.Where(filter).ToList();
        }
        catch (DO.DalDoesNotExistException ex) { throw new BO.BlDoesNotExistException("Error reading students", ex); }
        catch (DO.DalAlreadyExistsException ex) { throw new BO.BlAlreadyExistsException("Error reading students", ex); }
        catch (DO.DalException ex) { throw new BO.BlDataCorruptionException("General DAL error", ex); }
    }

    public BO.Student? Read(Func<BO.Student, bool> filter)
    {
        try { return _dal.Student.ReadAll().Select(s => s.ToBO()).FirstOrDefault(filter); }
        catch (DO.DalDoesNotExistException ex) { throw new BO.BlDoesNotExistException("Error searching for student", ex); }
        catch (DO.DalAlreadyExistsException ex) { throw new BO.BlAlreadyExistsException("Error searching for student", ex); }
        catch (DO.DalException ex) { throw new BO.BlDataCorruptionException("General DAL error", ex); }
    }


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

            return (from t in _dal.Test.ReadAll(t => failingTests.Contains(t.Id) && t.ExamDate >= DateTime.Now.AddDays(5))
                    select t.ToBO()).ToList();
        }
        catch (DO.DalDoesNotExistException ex) { throw new BO.BlDoesNotExistException("שגיאה בשליפת בדיקות לתלמיד", ex); }
        catch (DO.DalAlreadyExistsException ex) { throw new BO.BlAlreadyExistsException("שגיאה בשליפת בדיקות לתלמיד", ex); }
        catch (DO.DalException ex) { throw new BO.BlDataCorruptionException("General DAL error", ex); }
    }


    public IEnumerable<BO.Question> StartTest(BO.Student student)
    {
        DO.Test? doTest;
        try
        {
            doTest = _dal.Test.Read(student.TestId)
                ?? throw new BO.BlDoesNotExistException($"המבחן {student.TestId} לא קיים");
        }
        catch (DO.DalDoesNotExistException ex) { throw new BO.BlDoesNotExistException($"המבחן {student.TestId} לא קיים", ex); }
        catch (DO.DalAlreadyExistsException ex) { throw new BO.BlAlreadyExistsException($"המבחן {student.TestId} כבר קיים", ex); }
        catch (DO.DalException ex) { throw new BO.BlDataCorruptionException("General DAL error", ex); }

        // כל השאלות של הנושא
        List<DO.Question> pool;
        try
        {
            pool = _dal.Question.ReadAll(q => q.Subject == doTest.Subject);
        }
        catch (DO.DalDoesNotExistException ex) { throw new BO.BlDoesNotExistException("שגיאה בקריאת שאלות", ex); }
        catch (DO.DalAlreadyExistsException ex) { throw new BO.BlAlreadyExistsException("שגיאה בקריאת שאלות", ex); }
        catch (DO.DalException ex) { throw new BO.BlDataCorruptionException("General DAL error", ex); }

        if (pool.Count < doTest.NumOfQuestions)
            throw new BO.BlInvalidInputException(
                $"אין מספיק שאלות בנושא {doTest.Subject}: יש {pool.Count}, נדרשות {doTest.NumOfQuestions}");

        // בחירה אקראית של N שאלות שונות
        Random rnd = new();
        List<DO.Question> picked = pool.OrderBy(_ => rnd.Next()).Take(doTest.NumOfQuestions).ToList();

        try { return picked.Select(q => new QuestionImplementation().Read(q.Id)!).ToList(); }
        catch (DO.DalDoesNotExistException ex) { throw new BO.BlDoesNotExistException("שגיאה בקריאת שאלה", ex); }
        catch (DO.DalAlreadyExistsException ex) { throw new BO.BlAlreadyExistsException("שגיאה בקריאת שאלה", ex); }
        catch (DO.DalException ex) { throw new BO.BlDataCorruptionException("General DAL error", ex); }
    }

    public void CheckTest(BO.Student student)
    {
        DO.Test? doTest;
        try
        {
            doTest = _dal.Test.Read(student.TestId)
                ?? throw new BO.BlDoesNotExistException($"המבחן {student.TestId} לא קיים");
        }
        catch (DO.DalDoesNotExistException ex) { throw new BO.BlDoesNotExistException($"המבחן {student.TestId} לא קיים", ex); }
        catch (DO.DalAlreadyExistsException ex) { throw new BO.BlAlreadyExistsException($"המבחן {student.TestId} כבר קיים", ex); }
        catch (DO.DalException ex) { throw new BO.BlDataCorruptionException("General DAL error", ex); }

        int correct;
        try
        {
            correct =
                student.QuestionForStudents
                    .Select(qfs =>
                    {
                        _dal.QuestionForStudent.Create(qfs.ToDO());
                        DO.Question? doQ = _dal.Question.Read(qfs.QuestionId);
                        if (doQ is null) return false;

                        // The DAL re-numbers Question/Answer ids on Create, so
                        // DO.Question.CorrectAnswerId holds a 1-based position inside
                        // the question's answer list (not an Answer.Id). Map the
                        // question back to its logical number by creation order, then
                        // check whether the selected answer sits at that position.
                        int logicalId = _dal.Question.ReadAll().FindIndex(q => q.Id == doQ.Id) + 1;
                        List<DO.Answer> answers = _dal.Answer.ReadAll(a => a.QuestionId == logicalId);

                        int selectedPosition = answers.FindIndex(a => a.Id == qfs.SelectedAnswerId) + 1;
                        return selectedPosition != 0 && selectedPosition == doQ.CorrectAnswerId;
                    })
                    .Count(isRight => isRight);
        }
        catch (DO.DalDoesNotExistException ex) { throw new BO.BlDoesNotExistException("שגיאה בשמירת תשובות", ex); }
        catch (DO.DalAlreadyExistsException ex) { throw new BO.BlAlreadyExistsException("כבר ענה על הבחינה", ex); }
        catch (DO.DalException ex) { throw new BO.BlDataCorruptionException("General DAL error", ex); }

        // 3) חישוב ציון (0–100)
        int score = doTest.NumOfQuestions == 0
            ? 0
            : (int)Math.Round(100.0 * correct / doTest.NumOfQuestions);

        // 4) עדכון התלמיד
        try
        {
            _dal.Student.Update(new BO.Student
            {
                Id = student.Id,
                Name = student.Name,
                TestId = student.TestId,
                Score = score
            }.ToDO());
        }
        catch (DO.DalDoesNotExistException ex) { throw new BO.BlDoesNotExistException($"התלמיד {student.Id} לא נמצא", ex); }
        catch (DO.DalAlreadyExistsException ex) { throw new BO.BlAlreadyExistsException($"התלמיד {student.Id} כבר קיים", ex); }
        catch (DO.DalException ex) { throw new BO.BlDataCorruptionException("General DAL error", ex); }
    }
}
