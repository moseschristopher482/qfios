using SQLite;

namespace QFApp.Services.HeCai.mvcs.model.tm_tool;

[Table("memo")]
public class TiaoMaGroupOptionItem : DbBaseViewModel
{
	[Column("title")]
	public string Title { get; set; }

	[Column("content")]
	public string Content { get; set; }
}
