namespace BlImplementation;

using BlApi;
using BO;
using DO;

internal class QuestionForStudentImplementation : IQuestionForStudent
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;

    public int Create(BO.QuestionForStudent item) => _dal.QuestionForStudent.Create(item.ToDO());

    public BO.QuestionForStudent? Read(int studentId, int testId, int questionId)
        => _dal.QuestionForStudent.Read(studentId, testId, questionId)?.ToBO();

    public List<BO.QuestionForStudent> ReadAll(Func<BO.QuestionForStudent, bool>? filter = null)
    {
        var q = _dal.QuestionForStudent.ReadAll().Select(x => x.ToBO());
        return filter is null ? q.ToList() : q.Where(filter).ToList();
    }

    public void Update(BO.QuestionForStudent item) => _dal.QuestionForStudent.Update(item.ToDO());

    public void Delete(int studentId, int testId, int questionId)
        => _dal.QuestionForStudent.Delete(studentId, testId, questionId);

    public BO.QuestionForStudent? Read(Func<BO.QuestionForStudent, bool> filter)
        => _dal.QuestionForStudent.ReadAll().Select(x => x.ToBO()).FirstOrDefault(filter);
}