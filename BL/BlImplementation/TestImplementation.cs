namespace BlImplementation;

using BlApi;
using static BO.Tools;

internal class TestImplementation : ITest
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;

    public int Create(BO.Test item) => _dal.Test.Create(item.ToDO());

    public BO.Test? Read(int id) => _dal.Test.Read(id)?.ToBO();

    public IEnumerable<BO.Test> ReadAll(Func<BO.Test, bool>? filter = null)
    {
        
        var q = from DO.Test t in _dal.Test.ReadAll()
                select t.ToBO();
        return filter is null ? q.ToList() : q.Where(filter).ToList();
    }

    public void Update(BO.Test item) => _dal.Test.Update(item.ToDO());

    public void Delete(int id) => _dal.Test.Delete(id);

    public BO.Test? Read(Func<BO.Test, bool> filter)
    {
        
        return _dal.Test.ReadAll().Select(t => t.ToBO()).FirstOrDefault(filter);
    }
}