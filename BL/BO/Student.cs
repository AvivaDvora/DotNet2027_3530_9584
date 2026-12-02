namespace BO;

public class Student
{
    public int Id { get; init; }
    public string? Name { get; init; }
    public int TestId { get; init; }
    public int Score { get; init; }
    public List<QuestionForStudent> QuestionForStudents { get; init; } = new();

    public override string ToString() => this.ToStringProperty();
}