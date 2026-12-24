namespace QFApp.Services.HeCai.mvcs.service;

public interface I_PageForm : I_Form
{
	uint Page { get; set; }

	uint PageSize { get; set; }
}
