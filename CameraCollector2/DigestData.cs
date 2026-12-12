using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace CameraCollector2;

internal class DigestData
{
	private StringBuilder _sb = new StringBuilder();

	public string Realm { get; set; } = "";

	public string Domain { get; set; } = "";

	public string QOP { get; set; } = "";

	public string Nonce { get; set; } = "";

	public string Opaque { get; set; } = "";

	public string Algorithm { get; set; } = "";

	public string Stale { get; set; } = "";

	public int nc { get; set; }

	public bool ready { get; set; }

	public DigestData(string AuthHeader)
	{
		setHeader(AuthHeader);
	}

	public DigestData()
	{
	}

	public void setHeader(string AuthHeader)
	{
		if (!AuthHeader.StartsWith("Digest"))
		{
			throw new Exception("Invalid Header");
		}
		Realm = Regex.Match(AuthHeader, "(?<=realm=\").+?(?=\")").Value;
		if (AuthHeader.Contains("qop=") && !AuthHeader.Contains("qop=\"\""))
		{
			QOP = Regex.Match(AuthHeader, "(?<=qop=\").+?(?=\")").Value;
		}
		Nonce = Regex.Match(AuthHeader, "(?<=nonce=\").+?(?=\")").Value;
		if (AuthHeader.Contains("opaque=\"\""))
		{
			Opaque = string.Empty;
		}
		else
		{
			Opaque = Regex.Match(AuthHeader, "(?<=opaque=\").+?(?=\")").Value;
		}
		Algorithm = Regex.Match(AuthHeader, "(?<=algorithm=\").+?(?=\")").Value;
		if (AuthHeader.Contains("stale="))
		{
			Stale = Regex.Match(AuthHeader, "(?<=stale=\").+?(?=\")").Value;
		}
		ready = true;
	}

	public string getAuthHeader(string Username, string Password, string Method, string digestURI, string entityBody = "")
	{
		ready = false;
		string HA1 = string.Empty;
		string HA2 = string.Empty;
		string Response = string.Empty;
		string cnonce = Guid.NewGuid().ToString("N");
		HA1 = getMD5Hash($"{Username}:{Realm}:{Password}");
		if (QOP.Contains("auth-int") && Method == "POST")
		{
			QOP = "auth-int";
			HA2 = getMD5Hash($"{Method}:{digestURI}:{entityBody}");
		}
		else
		{
			QOP = "auth";
			HA2 = getMD5Hash($"{Method}:{digestURI}");
		}
		string nc = getNC();
		if (QOP.Contains("auth"))
		{
			Response = $"{HA1}:{Nonce}:{nc}:{cnonce}:{QOP}:{HA2}";
			Response = getMD5Hash(Response);
		}
		else
		{
			Response = $"{HA1}:{Nonce}:{HA2}";
			Response = getMD5Hash(Response);
		}
		return $"Digest username=\"{Username}\", realm=\"{Realm}\", nonce=\"{Nonce}\", uri=\"{digestURI}\", qop={QOP}, nc={nc}, cnonce=\"{cnonce}\", response=\"{Response.ToLower()}\", opaque=\"{Opaque}\"";
	}

	private string getNC()
	{
		nc++;
		string NonceCount = nc.ToString();
		while (NonceCount.Length < 8)
		{
			NonceCount = "0" + NonceCount;
		}
		return NonceCount;
	}

	private string getMD5Hash(string Text)
	{
		byte[] array = MD5.Create().ComputeHash(Encoding.ASCII.GetBytes(Text));
		_sb.Clear();
		byte[] array2 = array;
		foreach (byte s in array2)
		{
			_sb.Append(s.ToString("x2"));
		}
		return _sb.ToString();
	}
}
