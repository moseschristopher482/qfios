using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace QFApp.Pages
{
	/// <summary>内置文本编辑页：读取/编辑/保存 txt、xyk、log、json、md；.fan 只读预览。</summary>
	public class TextEditorPage : ContentPage
	{
		private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
		private static readonly Color SubColor = Color.FromArgb("#8A9099");
		private static readonly Color Accent = Color.FromArgb("#2F6BFF");
		private static readonly Color PageColor = Color.FromArgb("#F2F4F7");

		private readonly string _path;
		private readonly bool _readOnly;
		private readonly Encoding _encoding;
		private readonly Editor _editor = new() { FontSize = 15, FontFamily = "Menlo", AutoSize = EditorAutoSizeOption.TextChanges, BackgroundColor = Colors.White };
		private readonly Label _status = new() { FontSize = 11, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap };

		public TextEditorPage(string path)
		{
			_path = path ?? "";
			string name = "";
			long size = 0;
			try { name = Path.GetFileName(_path); size = new FileInfo(_path).Length; } catch { }
			bool fan = _path.EndsWith(".fan", StringComparison.OrdinalIgnoreCase);
			_readOnly = fan || size > 512 * 1024;
			Title = name;
			BackgroundColor = PageColor;

			VerticalStackLayout root = new() { Padding = new Thickness(12), Spacing = 8 };
			root.Add(new Label { Text = name, FontSize = 17, FontAttributes = FontAttributes.Bold, TextColor = TitleColor });
			root.Add(new Label { Text = _path, FontSize = 10, TextColor = SubColor, LineBreakMode = LineBreakMode.MiddleTruncation });

			string text = "";
			Encoding enc = new UTF8Encoding(false);
			try
			{
				byte[] bytes = File.ReadAllBytes(_path);
				enc = DetectEncoding(bytes);
				text = enc.GetString(bytes);
			}
			catch (Exception ex)
			{
				text = "";
				_status.Text = "读取失败：" + ex.Message;
			}
			_encoding = enc;
			_editor.Text = text;
			_editor.IsReadOnly = _readOnly;
			_editor.HeightRequest = 460;
			root.Add(_editor);

			if (_readOnly)
				root.Add(new Label { Text = fan ? "方案文件只读预览（字节不允许直接改）" : "文件较大，只读", FontSize = 11, TextColor = Color.FromArgb("#E53935") });
			if (enc.WebName.IndexOf("936", StringComparison.Ordinal) >= 0)
				root.Add(new Label { Text = "编码：GBK（按原编码保存）", FontSize = 11, TextColor = SubColor });
			root.Add(_status);

			Button save = new() { Text = "保存", FontSize = 13, HeightRequest = 38, CornerRadius = 8, BackgroundColor = Accent, TextColor = Colors.White, IsEnabled = !_readOnly };
			save.Clicked += async delegate { await SaveAsync(); };
			Button saveAs = new() { Text = "另存为", FontSize = 13, HeightRequest = 38, CornerRadius = 8, BackgroundColor = Color.FromArgb("#EAF1FF"), TextColor = Color.FromArgb("#1B3A8B") };
			saveAs.Clicked += async delegate { await SaveAsAsync(); };
			Button close = new() { Text = "关闭", FontSize = 13, HeightRequest = 38, CornerRadius = 8, BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = TitleColor };
			close.Clicked += async delegate { await Navigation.PopAsync(); };
			HorizontalStackLayout row = new() { Spacing = 8 };
			row.Children.Add(save); row.Children.Add(saveAs); row.Children.Add(close);
			root.Add(row);
			Content = new ScrollView { Content = root };
		}

		/// <summary>读时判断：BOM → 对应编码；否则严格 UTF-8 能解就用 UTF-8，解不了按 GBK（936）。</summary>
		private static Encoding DetectEncoding(byte[] bytes)
		{
			if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF) return new UTF8Encoding(true);
			try
			{
				new UTF8Encoding(false, true).GetString(bytes);
				return new UTF8Encoding(false);
			}
			catch
			{
				try { return Encoding.GetEncoding(936); } catch { return new UTF8Encoding(false); }
			}
		}

		private async Task SaveAsync()
		{
			if (_readOnly) { _status.Text = "只读文件不能保存"; return; }
			try
			{
				string text = _editor.Text ?? "";
				byte[] bytes = _encoding.GetBytes(text);
				File.WriteAllBytes(_path, bytes);
				_status.Text = "已保存：" + DateTime.Now.ToString("HH:mm:ss") + "（" + _encoding.WebName + "）";
			}
			catch (Exception ex) { _status.Text = "保存失败：" + ex.Message; }
			await Task.CompletedTask;
		}

		private async Task SaveAsAsync()
		{
			try
			{
				string dir = Path.GetDirectoryName(_path) ?? "";
				string name = Path.GetFileNameWithoutExtension(_path) + "_副本" + Path.GetExtension(_path);
				string target = Path.Combine(dir, name);
				File.WriteAllBytes(target, _encoding.GetBytes(_editor.Text ?? ""));
				_status.Text = "已另存：" + target;
			}
			catch (Exception ex) { _status.Text = "另存失败：" + ex.Message; }
			await Task.CompletedTask;
		}
	}
}
