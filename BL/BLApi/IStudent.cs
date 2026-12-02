namespace BL.BlApi;

public interface IStudent
{
    int Create(BO.Student item);
    BO.Student? Read(int id);
    IEnumerable<BO.Student> ReadAll(Func<BO.Student, bool>? filter = null);
    void Update(BO.Student item);
    void Delete(int id);

    // פעולות עסקיות
    IEnumerable<BO.Test> GetTestsForStudent(int studentId);
    IEnumerable<BO.Question> StartTest(BO.Student student);
    int CheckTest(BO.Student student);
}