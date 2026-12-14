namespace BlImplementation;

using BlApi;

internal class Bl : IBl
{
    //public IAnswer Answer => new AnswerImplementation();
    public IQuestion Question => new QuestionImplementation();
    public ITest Test => new TestImplementation();
    //public IQuestionForStudent QuestionForStudent => new QuestionForStudentImplementation();
    public IStudent Student => new StudentImplementation();
}
