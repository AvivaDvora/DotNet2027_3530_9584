
namespace BO;
using BO.Enums;

public class Question
{
    public int Id { get; init; }
    public Enums.Subject Subject { get; init; }
    public string Content { get; init; } = string.Empty;
    public int CorrectAnswerId { get; init; }
    public List<Answer> Answers { get; init; } = new();

    public override string ToString() => this.ToStringProperty();
}