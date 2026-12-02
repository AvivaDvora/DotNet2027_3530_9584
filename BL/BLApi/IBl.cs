namespace BL.BlApi;

/// <summary>
/// נקודת הכניסה לשכבת הלוגיקה.
/// </summary>
public interface IBl
{
    ITest Test { get; }
    IQuestion Question { get; }
    IStudent Student { get; }
}
