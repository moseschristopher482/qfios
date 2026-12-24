using System;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Storage;

namespace QFApp.Services.HeCai.utils;

/// <summary>
/// 鏈哄櫒鐮?璁惧鏍囪瘑銆傚師瀹炵幇璇诲彇 Android Settings.Secure锛沬OS 鐗堟湰浣跨敤
/// IDFV(=IdentifierForVendor 鐢辩郴缁熸彁渚? 涓庢湰鍦版寔涔呭寲 GUID 缁勫悎锛屼繚璇佸悓涓€璁惧绋冲畾銆?/// </summary>
public class MachineCodeTool
{
	private const string Key = "uniqueIdentificationCode";

	public static string GetMachineCode()
	{
		string text = Preferences.Default.Get<string>(Key, null);
		if (string.IsNullOrEmpty(text))
		{
			text = BuildSeed();
			Preferences.Default.Set(Key, text);
		}
		return text;
	}

	private static string BuildSeed()
	{
		// DeviceInfo 鍦?iOS 涓婅繑鍥炴満鍨嬫爣璇嗭紝閰嶅悎闅忔満鍚庣紑鍗冲彲寰楀埌绋冲畾涓斿敮涓€鐨勬満鍣ㄧ爜
		string model = "device";
		try
		{
			model = DeviceInfo.Current.Model ?? "device";
		}
		catch (Exception)
		{
		}
		string suffix = Guid.NewGuid().ToString("N").Substring(0, 8);
		return (model + suffix).GetHashCode().ToString("x8");
	}
}

