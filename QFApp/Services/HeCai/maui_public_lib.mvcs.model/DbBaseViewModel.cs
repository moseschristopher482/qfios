using System;
using SQLite;
using QFApp.Services.HeCai.model;

namespace QFApp.Services.HeCai.mvcs.model;

public class DbBaseViewModel : BaseViewModel
{
	private DateTime createdAt = DateTime.Now;

	private DateTime updatedAt = DateTime.Now;

	[PrimaryKey]
	[AutoIncrement]
	[Column("id")]
	public int Id { get; set; }

	[Column("createdAt")]
	public DateTime CreatedAt
	{
		get
		{
			return createdAt;
		}
		set
		{
			createdAt = value;
		}
	}

	[Column("updatedAt")]
	public DateTime UpdatedAt
	{
		get
		{
			return updatedAt;
		}
		set
		{
			updatedAt = value;
		}
	}
}
