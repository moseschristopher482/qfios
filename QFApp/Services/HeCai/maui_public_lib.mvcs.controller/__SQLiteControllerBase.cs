using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using SQLite;
using SQLitePCL;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.utils;

namespace QFApp.Services.HeCai.mvcs.controller;

public class __SQLiteControllerBase<T> : SingleInstance<__SQLiteControllerBase<T>> where T : DbBaseViewModel, new()
{
	protected SQLiteAsyncConnection? Database;

	protected async Task InitAsync()
	{
		if (Database != null)
		{
			return;
		}
		Batteries.Init();
		Database = new SQLiteAsyncConnection(Constants.DatabasePath, (SQLiteOpenFlags)131078, true);
		try
		{
			await Database.CreateTableAsync<T>((CreateFlags)0);
		}
		catch (Exception ex)
		{
			Console.WriteLine("create table error ->{0}", ex.Message);
		}
	}

	protected async Task<AsyncTableQuery<T>> getTableAsync()
	{
		await InitAsync();
		if (Database == null)
		{
			return null;
		}
		try
		{
			return Database.Table<T>();
		}
		catch (Exception ex)
		{
			Console.WriteLine("getTableAsync error->{0}->{1}", typeof(T), ex.Message);
			return null;
		}
	}

	protected async Task<List<T>> getListFromPage(AsyncTableQuery<T> table, int page, int pageSize)
	{
		int num = (page - 1) * pageSize;
		return await table.Take(pageSize).Skip(num).ToListAsync();
	}

	public virtual async Task<List<T>> GetListAsync(Expression<Func<T, bool>> where)
	{
		AsyncTableQuery<T> val = await getTableAsync();
		if (val == null)
		{
			return new List<T>();
		}
		return await val.Where(where).ToListAsync();
	}

	public virtual async Task<List<T>> GetListAsync()
	{
		AsyncTableQuery<T> val = await getTableAsync();
		if (val == null)
		{
			return new List<T>();
		}
		return await val.ToListAsync();
	}

	public virtual async Task<PageResult<T>> GetPageListAsync(AsyncTableQuery<T> table, int page, int pageSize)
	{
		int total = await table.CountAsync();
		if (table == null)
		{
			return new PageResult<T>
			{
				Page = 0
			};
		}
		int totalPage = (int)Math.Ceiling((double)total / (double)pageSize);
		if (page > totalPage)
		{
			page = totalPage;
		}
		List<T> list = await getListFromPage(table, page, pageSize);
		return new PageResult<T>
		{
			List = list,
			Page = page,
			PageSize = pageSize,
			Total = total,
			TotalPage = totalPage
		};
	}

	public virtual async Task<PageResult<T>> GetPageListAsync(int page, int pageSize)
	{
		AsyncTableQuery<T> val = await getTableAsync();
		if (val == null)
		{
			return new PageResult<T>
			{
				Page = 0
			};
		}
		return await GetPageListAsync(val, page, pageSize);
	}

	public virtual async Task<T> GetItemFromIdAsync(int id)
	{
		AsyncTableQuery<T> val = await getTableAsync();
		if (val == null)
		{
			return null;
		}
		return await val.Where((Expression<Func<T, bool>>)((T i) => i.Id == id)).FirstOrDefaultAsync();
	}

	public virtual async Task<int> SaveAsync(T item)
	{
		await InitAsync();
		if (item.Id != 0)
		{
			return await Database.UpdateAsync((object)item);
		}
		return await Database.InsertAsync((object)item);
	}

	public virtual async Task<int> DeleteItemAsync(Expression<Func<T, bool>> where)
	{
		AsyncTableQuery<T> val = await getTableAsync();
		if (val == null)
		{
			return 0;
		}
		return await val.Where(where).DeleteAsync();
	}

	public virtual async Task<int> DeleteItemAsync(T item)
	{
		await InitAsync();
		return await Database.DeleteAsync((object)item);
	}

	public virtual async Task<int> DeleteFromIdAsync(int id)
	{
		Expression<Func<T, bool>> expression = (T t) => t.Id == id;
		return await DeleteItemAsync(expression);
	}

	public virtual async Task<int> ClearAsync()
	{
		AsyncTableQuery<T> val = await getTableAsync();
		Expression<Func<T, bool>> expression = (T t) => true;
		return await val.Where(expression).DeleteAsync();
	}

	public virtual async Task<int> BatchInsertItemsAsync(List<T> items)
	{
		await InitAsync();
		return await Database.InsertAllAsync((IEnumerable)items, true);
	}
}
