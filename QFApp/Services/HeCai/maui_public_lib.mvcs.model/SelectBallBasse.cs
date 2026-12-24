using System.Collections.Generic;
using QFApp.Services.HeCai.model;

namespace QFApp.Services.HeCai.mvcs.model;

public class SelectBallBasse : _SelectModelBase, I_Ball
{
	protected uint num;

	public CategoryEnum Zodiac { get; set; }

	public CategoryEnum FiveElement { get; set; }

	public string NumStr => num.ToString().PadLeft(2, '0');

	public uint Num
	{
		get
		{
			return num;
		}
		set
		{
			num = value;
		}
	}

	public CategoryEnum Rgb { get; set; }

	public List<CategoryEnum> Categorys { get; } = new List<CategoryEnum>();

	public CategoryEnum BigOrSamll { get; set; }

	public CategoryEnum SingleOrDouble { get; set; }

	public CategoryEnum MergeBigOrSamll { get; set; }

	public CategoryEnum MergeSingleOrDouble { get; set; }

	public CategoryEnum TailBigOrSamll { get; set; }
}
