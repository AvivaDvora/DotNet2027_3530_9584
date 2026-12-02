namespace BL.BlApi;

/// <summary>
/// מפעל ליצירת מופע של שכבת הלוגיקה.
/// </summary>
public static class Factory
{
    public static IBl Get()
    {
        return new BlImplementation.Bl();
    }
}