namespace BL.BlApi;

/// <summary>
/// ממשק לוגי לישות המבחן (למסך ניהול מבחנים).
/// </summary>
public interface ITest
{
    int Create(BO.Test item);
    BO.Test? Read(int id);
    IEnumerable<BO.Test> ReadAll(Func<BO.Test, bool>? filter = null);
    void Update(BO.Test item);
    void Delete(int id);
}