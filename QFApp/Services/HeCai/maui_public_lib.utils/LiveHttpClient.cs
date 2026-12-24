using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using QFApp.Services.HeCai.MiniJSON;

namespace QFApp.Services.HeCai.utils;

public class LiveHttpClient
{
	public enum ServerProtocol
	{
		HTTP,
		HTTPS_SINGLE,
		HTTPS_DOUBLE
	}

	public class ServerConfigBean
	{
		private string _host;

		private int _port;

		private ServerProtocol _protocol;

		private double _ConnectTimeout = 5000.0;

		private int _receiveTimeout;

		private int _sendTimeout;

		private bool _avariable;

		private string _digest;

		private string _appid;

		private string _sk;

		private int poolSizeInit = 10;

		private string _mediaType = "application/x-www-form-urlencoded";

		private int _retryTime = 6;

		public double ConnectTimeout
		{
			get
			{
				return _ConnectTimeout;
			}
			set
			{
				_ConnectTimeout = value;
			}
		}

		public int PoolSizeInit
		{
			get
			{
				return poolSizeInit;
			}
			set
			{
				poolSizeInit = value;
			}
		}

		public bool Avariable
		{
			get
			{
				return _avariable;
			}
			set
			{
				_avariable = value;
			}
		}
	}

	public class Result
	{
		public int code = -1;

		public object result;

		public string message;

		public string jsonRaw;
	}

	private ServerConfigBean _configBean;

	private HttpClientHandler handler = new HttpClientHandler();

	public static string Token = string.Empty;

	public LiveHttpClient(ServerConfigBean bean)
	{
		handler.AllowAutoRedirect = true;
		handler.ClientCertificateOptions = ClientCertificateOption.Automatic;
		handler.ServerCertificateCustomValidationCallback = (HttpRequestMessage message, X509Certificate2? cert, X509Chain? chain, SslPolicyErrors errors) => true;
		_configBean = bean;
	}

	public async Task<Result> Get(string url)
	{
		Result result = new Result();
		HttpClient _client = new HttpClient(handler);
		_client.Timeout = TimeSpan.FromSeconds(_configBean.ConnectTimeout);
		_client.DefaultRequestHeaders.ConnectionClose = false;
		if (!string.IsNullOrEmpty(Token))
		{
			_client.DefaultRequestHeaders.Add("Token", Token);
		}
		ServicePointManager.DefaultConnectionLimit = _configBean.PoolSizeInit;
		_configBean.Avariable = true;
		try
		{
			HttpResponseMessage httpResponseMessage = await _client.GetAsync(url);
			if (httpResponseMessage.IsSuccessStatusCode)
			{
				Dictionary<string, object> dictionary = Json.Deserialize(result.jsonRaw = await httpResponseMessage.Content.ReadAsStringAsync()) as Dictionary<string, object>;
				if (dictionary.ContainsKey("code"))
				{
					int.TryParse(dictionary["code"].ToString(), out result.code);
					result.message = dictionary["message"].ToString();
					if (dictionary.ContainsKey("result"))
					{
						result.result = dictionary["result"];
					}
				}
			}
		}
		catch (Exception ex)
		{
			_ = ex;
			return await retryGet(_client, url);
		}
		return result;
	}

	private async Task<Result> retryGet(HttpClient _client, string url)
	{
		long start = DateTimeOffset.Now.ToUnixTimeMilliseconds();
		Result result = new Result();
		do
		{
			try
			{
				HttpResponseMessage httpResponseMessage = await _client.GetAsync(url);
				if (httpResponseMessage.IsSuccessStatusCode)
				{
					Dictionary<string, object> dictionary = Json.Deserialize(result.jsonRaw = await httpResponseMessage.Content.ReadAsStringAsync()) as Dictionary<string, object>;
					if (dictionary.ContainsKey("code"))
					{
						int.TryParse(dictionary["code"].ToString(), out result.code);
						result.message = dictionary["message"].ToString();
						result.result = dictionary["result"];
					}
				}
				return result;
			}
			catch (Exception)
			{
			}
		}
		while ((DateTimeOffset.Now.ToUnixTimeMilliseconds() - start) / 1000 < 6);
		result.code = 404;
		return result;
	}

	public async Task<Result> Post(string url, Dictionary<string, object> form)
	{
		Result result = new Result();
		try
		{
			HttpClient httpClient = new HttpClient(handler);
			httpClient.Timeout = TimeSpan.FromSeconds(_configBean.ConnectTimeout);
			httpClient.DefaultRequestHeaders.ConnectionClose = false;
			if (!string.IsNullOrEmpty(Token))
			{
				httpClient.DefaultRequestHeaders.Add("Token", Token);
			}
			ServicePointManager.DefaultConnectionLimit = _configBean.PoolSizeInit;
			_configBean.Avariable = true;
			StringContent content = new StringContent((form != null) ? Json.Serialize(form) : Json.Serialize(new object()), Encoding.UTF8, "application/json");
			HttpResponseMessage httpResponseMessage = await httpClient.PostAsync(url, content);
			httpResponseMessage.EnsureSuccessStatusCode();
			if (httpResponseMessage.IsSuccessStatusCode)
			{
				Dictionary<string, object> dictionary = Json.Deserialize(result.jsonRaw = await httpResponseMessage.Content.ReadAsStringAsync()) as Dictionary<string, object>;
				if (dictionary.ContainsKey("code"))
				{
					int.TryParse(dictionary["code"].ToString(), out result.code);
					result.message = dictionary["message"].ToString();
					if (dictionary.ContainsKey("result"))
					{
						result.result = dictionary["result"];
					}
				}
			}
		}
		catch (Exception ex)
		{
			result.code = 500;
			result.message = ex.Message;
		}
		return result;
	}

	private async Task<Result> retryPost(HttpClient _client, string url, Dictionary<string, object> form)
	{
		long start = DateTimeOffset.Now.ToUnixTimeMilliseconds();
		Result result = new Result();
		try
		{
			HttpResponseMessage httpResponseMessage = await _client.PostAsJsonAsync(url, form);
			if (httpResponseMessage.IsSuccessStatusCode)
			{
				Dictionary<string, object> dictionary = Json.Deserialize(result.jsonRaw = await httpResponseMessage.Content.ReadAsStringAsync()) as Dictionary<string, object>;
				if (dictionary.ContainsKey("code"))
				{
					int.TryParse(dictionary["code"].ToString(), out result.code);
					result.message = dictionary["message"].ToString();
					if (dictionary.ContainsKey("result"))
					{
						result.result = dictionary["result"];
					}
				}
			}
			else
			{
				result.code = 404;
			}
			return result;
		}
		catch (Exception)
		{
		}
		await Task.Delay(300);
		if ((DateTimeOffset.Now.ToUnixTimeMilliseconds() - start) / 1000 >= 2)
		{
			result.message = "超时";
		}
		return result;
	}

	private ByteArrayContent createByteArrayContent(string key, string fileName, string fileContent, byte[] fileBytes)
	{
		ByteArrayContent byteArrayContent = new ByteArrayContent(fileBytes);
		byteArrayContent.Headers.ContentType = new MediaTypeHeaderValue(fileContent);
		byteArrayContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
		{
			Name = key,
			FileName = fileName
		};
		return byteArrayContent;
	}

	private List<ByteArrayContent> createParamsByteArrayContent(IDictionary<string, object> dic)
	{
		List<ByteArrayContent> list = new List<ByteArrayContent>();
		if (dic == null || dic.Count == 0)
		{
			return list;
		}
		foreach (var (name, obj2) in dic)
		{
			obj2.GetType();
			ByteArrayContent byteArrayContent = new ByteArrayContent(Encoding.UTF8.GetBytes(obj2.ToString()));
			byteArrayContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
			{
				Name = name
			};
			list.Add(byteArrayContent);
		}
		return list;
	}

	private MultipartFormDataContent createContent(List<ByteArrayContent> fileContes, IDictionary<string, object> dic)
	{
		string boundary = DateTime.Now.Ticks.ToString("x");
		MultipartFormDataContent resultContent = new MultipartFormDataContent(boundary);
		for (int i = 0; i < fileContes.Count; i++)
		{
			resultContent.Add(fileContes[i]);
		}
		createParamsByteArrayContent(dic).ForEach((ByteArrayContent el) =>
		{
			resultContent.Add(el);
		});
		return resultContent;
	}

	private MultipartFormDataContent createContent(byte[] bytes, string fileKey, string fileName, string fileContent, IDictionary<string, object> dic)
	{
		string boundary = DateTime.Now.Ticks.ToString("x");
		MultipartFormDataContent resultContent = new MultipartFormDataContent(boundary);
		ByteArrayContent content = createByteArrayContent(fileKey, fileName, fileContent, bytes);
		resultContent.Add(content);
		createParamsByteArrayContent(dic).ForEach((ByteArrayContent el) =>
		{
			resultContent.Add(el);
		});
		return resultContent;
	}

	public async Task<Result> Post(string url, Dictionary<string, object> form, FileInfo file, string fileKey = "file", string fileContent = "image/png")
	{
		Result result = new Result();
		try
		{
			using FileStream fileStream = File.Open(file.FullName, FileMode.Open);
			byte[] array = new byte[fileStream.Length];
			fileStream.Read(array, 0, array.Length);
			using HttpClient client = new HttpClient(handler);
			HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, url);
			if (!string.IsNullOrEmpty(Token))
			{
				httpRequestMessage.Headers.Add("Token", Token);
			}
			httpRequestMessage.Content = createContent(array, fileKey, file.Name, fileContent, form);
			HttpResponseMessage httpResponseMessage = await client.SendAsync(httpRequestMessage);
			if (httpResponseMessage.IsSuccessStatusCode)
			{
				Dictionary<string, object> dictionary = Json.Deserialize(await httpResponseMessage.Content.ReadAsStringAsync()) as Dictionary<string, object>;
				if (dictionary.ContainsKey("code"))
				{
					int.TryParse(dictionary["code"].ToString(), out result.code);
					result.message = dictionary["message"].ToString();
					result.result = dictionary["result"];
				}
			}
		}
		catch (Exception)
		{
		}
		return result;
	}

	public async Task<Result> Post(string url, Dictionary<string, object> form, List<FileInfo> files, string fileKey = "files")
	{
		Result result = new Result();
		try
		{
			HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, url);
			if (!string.IsNullOrEmpty(Token))
			{
				httpRequestMessage.Headers.Add("Token", Token);
			}
			List<ByteArrayContent> list = new List<ByteArrayContent>();
			for (int i = 0; i < files.Count; i++)
			{
				FileInfo fileInfo = files[i];
				using FileStream fileStream = File.Open(fileInfo.FullName, FileMode.Open);
				byte[] array = new byte[fileStream.Length];
				fileStream.Read(array, 0, array.Length);
				string fileContent = "image/png";
				string extension = fileInfo.Extension;
				if (!(extension == ".jpg"))
				{
					if (extension == ".png")
					{
						fileContent = "image/png";
					}
				}
				else
				{
					fileContent = "image/jpg";
				}
				list.Add(createByteArrayContent(fileKey, fileInfo.Name, fileContent, array));
			}
			using HttpClient client = new HttpClient(handler);
			httpRequestMessage.Content = createContent(list, form);
			HttpResponseMessage httpResponseMessage = await client.SendAsync(httpRequestMessage);
			if (httpResponseMessage.IsSuccessStatusCode)
			{
				Dictionary<string, object> dictionary = Json.Deserialize(await httpResponseMessage.Content.ReadAsStringAsync()) as Dictionary<string, object>;
				if (dictionary.ContainsKey("code"))
				{
					int.TryParse(dictionary["code"].ToString(), out result.code);
					result.message = dictionary["message"].ToString();
					if (dictionary.ContainsKey("result") && dictionary["result"] != null)
					{
						result.result = dictionary["result"];
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return result;
	}

	public async Task<bool> DownloadFile(string url, string downFile, Action<long, long> downProgressAction)
	{
		_ = 3;
		try
		{
			new HttpRequestMessage(new HttpMethod("GET"), url);
			HttpClient httpClient = new HttpClient(handler);
			httpClient.Timeout = TimeSpan.FromSeconds(_configBean.ConnectTimeout);
			httpClient.DefaultRequestHeaders.ConnectionClose = false;
			if (!string.IsNullOrEmpty(Token))
			{
				httpClient.DefaultRequestHeaders.Add("Token", Token);
			}
			HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(url);
			if (httpResponseMessage.IsSuccessStatusCode)
			{
				long? allLength = httpResponseMessage.Content.Headers.ContentLength;
				Stream stream = httpResponseMessage.Content.ReadAsStream();
				bool result;
				await using (FileStream fileStream = new FileStream(downFile, FileMode.OpenOrCreate))
				{
					await using (stream)
					{
						byte[] buffer = new byte[10240];
						int readLength = 0;
						int num;
						while ((num = await stream.ReadAsync(buffer, 0, buffer.Length)) != 0)
						{
							readLength += num;
							downProgressAction(readLength, allLength.Value);
							fileStream.Write(buffer, 0, num);
						}
					}
					fileStream.Flush();
					result = true;
				}
				return result;
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
