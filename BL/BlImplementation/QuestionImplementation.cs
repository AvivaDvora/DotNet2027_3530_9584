namespace BlImplementation;

using BlApi;
using static BO.Tools;

internal class QuestionImplementation : IQuestion
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;

  
    public int Create(BO.Question item)
    {
        try
        {
            int correctCount = item.Answers.Count(a => a.CorrectAnswer);
            if (correctCount != 1)
                throw new BO.BlInvalidInputException($"בשאלה {item.Id} יש חייב להיות בדיוק תשובה נכונה אחת (נמצאו {correctCount})");

            // 1) הוספת השאלה בלי תשובה נכונה
            DO.Question doQ = new(item.Id, (DO.Subject)(int)item.Subject, item.Content ?? string.Empty, 0);
            int newQId = _dal.Question.Create(doQ);

            // 2) הוספת התשובות, עם שמירת מזהה התשובה הנכונה
            List<(int AnsId, bool IsCorrect)> created =
                item.Answers
                    .Select(boAns => (
                        AnsId: _dal.Answer.Create(new BO.Answer { Id = boAns.Id, QuestionId = newQId, Content = boAns.Content }.ToDO()),
                        IsCorrect: boAns.CorrectAnswer))
                    .ToList();

            int correctId = created.First(c => c.IsCorrect).AnsId;

            // 3) עדכון השאלה עם מזהה התשובה הנכונה
            DO.Question? saved = _dal.Question.Read(newQId) ?? throw new BO.BlDoesNotExistException($"שאלה {newQId} לא נמצאה");
            _dal.Question.Update(saved with { CorrectAnswerId = correctId });

            return newQId;
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException("שגיאה ביצירת שאלה", ex);
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException("שאלה או תשובה עם מזהה זה כבר קיימת", ex);
        }
        catch (DO.DalException ex)
        {
            throw new BO.BlDataCorruptionException("שגיאה כללית בשכבת הנתונים", ex);
        }
    }

    public BO.Question? Read(int id)
    {
        try
        {
            DO.Question? doQ = _dal.Question.Read(id);
            return doQ is null ? null : ComposeQuestion(doQ);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"שאלה {id} לא נמצאה", ex);
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException($"שאלה {id} כבר קיימת", ex);
        }
        catch (DO.DalException ex)
        {
            throw new BO.BlDataCorruptionException("שגיאה כללית בשכבת הנתונים", ex);
        }
    }

    public IEnumerable<BO.Question> ReadAll(Func<BO.Question, bool>? filter = null)
    {
        try
        {
            var questions = from DO.Question doQ in _dal.Question.ReadAll()
                            select ComposeQuestion(doQ);
            return filter is null ? questions.ToList() : questions.Where(filter).ToList();
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException("שגיאה בקריאת שאלות", ex);
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException("שגיאה בקריאת שאלות", ex);
        }
        catch (DO.DalException ex)
        {
            throw new BO.BlDataCorruptionException("שגיאה כללית בשכבת הנתונים", ex);
        }
    }

    public void Update(BO.Question item)
    {
        try
        {
            if (item.Answers.Count(a => a.CorrectAnswer) != 1)
                throw new BO.BlInvalidInputException("בשאלה חייב להיות בדיוק תשובה נכונה אחת");

            _dal.Question.Update(new DO.Question(item.Id, (DO.Subject)(int)item.Subject, item.Content ?? string.Empty, item.CorrectAnswerId));
            item.Answers
                .Select(a => a.ToDO())
                .ToList()
                .ForEach(doA => _dal.Answer.Update(doA));
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"שאלה {item.Id} לא נמצאה", ex);
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException($"שאלה {item.Id} כבר קיימת", ex);
        }
        catch (DO.DalException ex)
        {
            throw new BO.BlDataCorruptionException("שגיאה כללית בשכבת הנתונים", ex);
        }
    }

    public void Delete(int id)
    {
        try
        {
            // גם מוחקים את התשובות של השאלה
            _dal.Answer.ReadAll(a => a.QuestionId == id).ForEach(a => _dal.Answer.Delete(a.Id));
            _dal.Question.Delete(id);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"שאלה {id} לא נמצאה", ex);
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException($"שאלה {id} כבר קיימת", ex);
        }
        catch (DO.DalException ex)
        {
            throw new BO.BlDataCorruptionException("שגיאה כללית בשכבת הנתונים", ex);
        }
    }

    public BO.Question? Read(Func<BO.Question, bool> filter)
    {
        try
        {
            DO.Question? doQ = _dal.Question.Read(filter: q => filter(ComposeQuestion(q)));
            return doQ is null ? null : ComposeQuestion(doQ);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException("שגיאה בחיפוש שאלה", ex);
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException("שגיאה בחיפוש שאלה", ex);
        }
        catch (DO.DalException ex)
        {
            throw new BO.BlDataCorruptionException("שגיאה כללית בשכבת הנתונים", ex);
        }
    }

    /// <summary>
    /// מרכיב BO.Question שלם – כולל רשימת התשובות וסימון הנכונה.
    /// </summary>
    private BO.Question ComposeQuestion(DO.Question doQ)
    {
        // The DAL re-numbers Question/Answer ids on Create, while the seed data
        // links Answers to Questions by their original (logical) numbers 1..N.
        // Map the current question back to its logical number by creation order.
        int logicalId = _dal.Question.ReadAll().FindIndex(q => q.Id == doQ.Id) + 1;

        List<DO.Answer> doAnswers = _dal.Answer.ReadAll(a => a.QuestionId == logicalId);
        int logicalCorrect = doQ.CorrectAnswerId;   // still points at the logical number

        List<BO.Answer> answers = doAnswers
                                      .Select(a => new BO.Answer
                                      {
                                          Id = a.Id,
                                          QuestionId = a.QuestionId,
                                          Content = a.Content,
                                          CorrectAnswer = a.QuestionId == logicalCorrect
                                      })
                                      .ToList();
        return new BO.Question
        {
            Id = doQ.Id,
            Subject = (BO.Subject)(int)doQ.Subject,
            Content = doQ.Content,
            CorrectAnswerId = answers.FirstOrDefault(a => a.CorrectAnswer)?.Id ?? doQ.CorrectAnswerId,
            Answers = answers
        };
    }
}