namespace BlImplementation;

using BlApi;
using BO;
using DO;
using DalList;

internal class AnswerImplementation : IAnswer
{
	private readonly DalApi.IDal _dal = DalApi.Factory.Get;

	
	public int Create(BO.Answer item)
	{
		try
		{
			return _dal.Answer.Create(item.ToDO());
		}
		catch (DO.DalException ex)
		{
			throw new BO.BlDoesNotExistException("שגיאה ביצירת תשובה", ex);
		}
	}

	public BO.Answer? Read(int id)
	{
		try
		{
			return _dal.Answer.Read(id)?.ToBO();
		}
		catch (Exception ex)
		{
			throw new DalList.DalDoesNotExistException($"תשובה {id} לא נמצאה", ex);
		}
	}

	public List<BO.Answer> ReadAll(Func<BO.Answer, bool>? filter = null)
	{
		try
		{
			
			var all = _dal.Answer.ReadAll().Select(doAns => doAns.ToBO());
			return filter is null ? all.ToList() : all.Where(filter).ToList();
		}
		catch (DO.DalException ex)
		{
			throw new BO.BlDoesNotExistException("שגיאה בקריאת תשובות", ex);
		}
	}

	public void Update(BO.Answer item)
	{
		try { _dal.Answer.Update(item.ToDO()); }
		catch (DO.DalException ex)
		{
			throw new BO.BlDoesNotExistException($"תשובה {item.Id} לא נמצאה", ex);
		}
	}

	public void Delete(int id)
	{
		try { _dal.Answer.Delete(id); }
		catch (DO.DalException ex)
		{
			throw new DalList.DalDoesNotExistException($"תשובה {id} לא נמצאה", ex);
		}
	}

	public BO.Answer? Read(Func<BO.Answer, bool> filter)
	{
		try
		{
			
			var q = from doAns in _dal.Answer.ReadAll()
					let boAns = doAns.ToBO()
					where filter(boAns)
					select boAns;
			return q.FirstOrDefault();
		}
		catch (DO.DalException ex)
		{
			throw new BO.BlDoesNotExistException("שגיאה בחיפוש תשובה", ex);
		}
	}
}