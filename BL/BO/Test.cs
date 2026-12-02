namespace BO;


public class Test
{
    public int Id { get; init; }
    public Subject Subject { get; init; }
    public DateTime ExamDate { get; init; }
    public int NumOfQuestions { get; init; }

    public override string ToString() => this.ToStringProperty();
}