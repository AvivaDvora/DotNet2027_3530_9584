namespace BO;


public class Answer
{
    public int Id { get; init; }
    public int QuestionId { get; init; }
    public string? Content { get; init; }
    public bool CorrectAnswer { get; init; }

    public override string ToString() => this.ToStringProperty();
}