namespace BO;

public class QuestionForStudent
{
    public int StudentId { get; init; }
    public int TestId { get; init; }
    public int QuestionId { get; init; }
    public int SelectedAnswerId { get; init; }

    public override string ToString() => this.ToStringProperty();
}