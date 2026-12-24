using System.IO;
using Microsoft.Maui.Storage;
using SQLite;

namespace QFApp.Services.HeCai.mvcs.controller;

public class Constants
{
	public static string Company = "";

	public static string Product = "";

	public const string DatabaseFilename = "m.db3";

	public const SQLiteOpenFlags Flags = (SQLiteOpenFlags)131078;

	public static string DatabasePath => Path.Combine(FileSystem.AppDataDirectory, "m.db3");
}
