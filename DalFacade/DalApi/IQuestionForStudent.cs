namespace DalApi;
using DO;

public interface IQuestionForStudent : ICrud<QuestionForStudent>
{
    QuestionForStudent? Read(int studentId, int testId, int questionId);
    void Delete(int studentId, int testId, int questionId);
}