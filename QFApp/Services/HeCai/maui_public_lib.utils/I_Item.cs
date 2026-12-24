using System.Collections.Generic;

namespace QFApp.Services.HeCai.utils;

public interface I_Item
{
	void Copy(Dictionary<string, object> data);

	Dictionary<string, object> ToJson();
}
