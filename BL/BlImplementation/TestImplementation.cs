namespace BlImplementation;

using BlApi;
using static BO.Tools;

internal class TestImplementation : ITest
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;

    public int Create(BO.Test item)
    {
        try
        {
            return _dal.Test.Create(item.ToDO());
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException("Test does not exist", ex);
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException("Test already exists", ex);
        }
        catch (DO.DalException ex)
        {
            throw new BO.BlDataCorruptionException("General DAL error", ex);
        }
    }

    public BO.Test? Read(int id)
    {
        try
        {
            return _dal.Test.Read(id)?.ToBO();
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Test {id} does not exist", ex);
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException($"Test {id} already exists", ex);
        }
        catch (DO.DalException ex)
        {
            throw new BO.BlDataCorruptionException("General DAL error", ex);
        }
    }

    public IEnumerable<BO.Test> ReadAll(Func<BO.Test, bool>? filter = null)
    {
        try
        {
            var q = from DO.Test t in _dal.Test.ReadAll()
                    select t.ToBO();
            return filter is null ? q.ToList() : q.Where(filter).ToList();
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException("Error reading tests", ex);
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException("Error reading tests", ex);
        }
        catch (DO.DalException ex)
        {
            throw new BO.BlDataCorruptionException("General DAL error", ex);
        }
    }

    public void Update(BO.Test item)
    {
        try
        {
            _dal.Test.Update(item.ToDO());
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Test {item.Id} does not exist", ex);
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException($"Test {item.Id} already exists", ex);
        }
        catch (DO.DalException ex)
        {
            throw new BO.BlDataCorruptionException("General DAL error", ex);
        }
    }

    public void Delete(int id)
    {
        try
        {
            _dal.Test.Delete(id);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Test {id} does not exist", ex);
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException($"Test {id} already exists", ex);
        }
        catch (DO.DalException ex)
        {
            throw new BO.BlDataCorruptionException("General DAL error", ex);
        }
    }

    public BO.Test? Read(Func<BO.Test, bool> filter)
    {
        try
        {
            return _dal.Test.ReadAll().Select(t => t.ToBO()).FirstOrDefault(filter);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException("Error searching for test", ex);
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException("Error searching for test", ex);
        }
        catch (DO.DalException ex)
        {
            throw new BO.BlDataCorruptionException("General DAL error", ex);
        }
    }
}
