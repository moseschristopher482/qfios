using System.Collections.Generic;
using System.Threading.Tasks;

namespace QFApp.Services.HeCai.utils.platforms_services;

public interface IPhotoPickerService
{
	Task<Dictionary<string, string>> GetImageAsync1();

	Task<Dictionary<string, string>> GetImageAsync2();

	Task<Dictionary<string, string>> GetImageAsync3();
}
