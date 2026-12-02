namespace BL.BlApi;

/// <summary>
/// ממשק לוגי לישות השאלה (למסך ניהול שאלות).
/// </summary>
public interface IQuestion
{
    int Create(BO.Question item);
    BO.Question? Read(int id);
    IEnumerable<BO.Question> ReadAll(Func<BO.Question, bool>? filter = null);
    void Update(BO.Question item);
    void Delete(int id);
}