using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace CameraCollector2
{
	// Token: 0x02000004 RID: 4
	internal class DigestData
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002135 File Offset: 0x00000335
		// (set) Token: 0x06000022 RID: 34 RVA: 0x0000213D File Offset: 0x0000033D
		public string Realm { get; set; } = "";

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002146 File Offset: 0x00000346
		// (set) Token: 0x06000024 RID: 36 RVA: 0x0000214E File Offset: 0x0000034E
		public string Domain { get; set; } = "";

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002157 File Offset: 0x00000357
		// (set) Token: 0x06000026 RID: 38 RVA: 0x0000215F File Offset: 0x0000035F
		public string QOP { get; set; } = "";

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002168 File Offset: 0x00000368
		// (set) Token: 0x06000028 RID: 40 RVA: 0x00002170 File Offset: 0x00000370
		public string Nonce { get; set; } = "";

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002179 File Offset: 0x00000379
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00002181 File Offset: 0x00000381
		public string Opaque { get; set; } = "";

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600002B RID: 43 RVA: 0x0000218A File Offset: 0x0000038A
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00002192 File Offset: 0x00000392
		public string Algorithm { get; set; } = "";

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600002D RID: 45 RVA: 0x0000219B File Offset: 0x0000039B
		// (set) Token: 0x0600002E RID: 46 RVA: 0x000021A3 File Offset: 0x000003A3
		public string Stale { get; set; } = "";

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000021AC File Offset: 0x000003AC
		// (set) Token: 0x06000030 RID: 48 RVA: 0x000021B4 File Offset: 0x000003B4
		public int nc { get; set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000031 RID: 49 RVA: 0x000021BD File Offset: 0x000003BD
		// (set) Token: 0x06000032 RID: 50 RVA: 0x000021C5 File Offset: 0x000003C5
		public bool ready { get; set; }

		// Token: 0x06000033 RID: 51 RVA: 0x000031A4 File Offset: 0x000013A4
		public DigestData(string AuthHeader)
		{
			this.setHeader(AuthHeader);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00003218 File Offset: 0x00001418
		public DigestData()
		{
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00003284 File Offset: 0x00001484
		public void setHeader(string AuthHeader)
		{
			if (!AuthHeader.StartsWith("Digest"))
			{
				throw new Exception("Invalid Header");
			}
			this.Realm = Regex.Match(AuthHeader, "(?<=realm=\").+?(?=\")").Value;
			if (AuthHeader.Contains("qop=") && !AuthHeader.Contains("qop=\"\""))
			{
				this.QOP = Regex.Match(AuthHeader, "(?<=qop=\").+?(?=\")").Value;
			}
			this.Nonce = Regex.Match(AuthHeader, "(?<=nonce=\").+?(?=\")").Value;
			if (AuthHeader.Contains("opaque=\"\""))
			{
				this.Opaque = string.Empty;
			}
			else
			{
				this.Opaque = Regex.Match(AuthHeader, "(?<=opaque=\").+?(?=\")").Value;
			}
			this.Algorithm = Regex.Match(AuthHeader, "(?<=algorithm=\").+?(?=\")").Value;
			if (AuthHeader.Contains("stale="))
			{
				this.Stale = Regex.Match(AuthHeader, "(?<=stale=\").+?(?=\")").Value;
			}
			this.ready = true;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003378 File Offset: 0x00001578
		public string getAuthHeader(string Username, string Password, string Method, string digestURI, string entityBody = "")
		{
			this.ready = false;
			string HA = string.Empty;
			string HA2 = string.Empty;
			string Response = string.Empty;
			string cnonce = Guid.NewGuid().ToString("N");
			HA = this.getMD5Hash(string.Format("{0}:{1}:{2}", Username, this.Realm, Password));
			if (this.QOP.Contains("auth-int") && Method == "POST")
			{
				this.QOP = "auth-int";
				HA2 = this.getMD5Hash(string.Format("{0}:{1}:{2}", Method, digestURI, entityBody));
			}
			else
			{
				this.QOP = "auth";
				HA2 = this.getMD5Hash(string.Format("{0}:{1}", Method, digestURI));
			}
			string nc = this.getNC();
			if (this.QOP.Contains("auth"))
			{
				Response = string.Format("{0}:{1}:{2}:{3}:{4}:{5}", new object[]
				{
					HA,
					this.Nonce,
					nc,
					cnonce,
					this.QOP,
					HA2
				});
				Response = this.getMD5Hash(Response);
			}
			else
			{
				Response = string.Format("{0}:{1}:{2}", HA, this.Nonce, HA2);
				Response = this.getMD5Hash(Response);
			}
			return string.Format("Digest username=\"{0}\", realm=\"{1}\", nonce=\"{2}\", uri=\"{3}\", qop={4}, nc={5}, cnonce=\"{6}\", response=\"{7}\", opaque=\"{8}\"", new object[]
			{
				Username,
				this.Realm,
				this.Nonce,
				digestURI,
				this.QOP,
				nc,
				cnonce,
				Response.ToLower(),
				this.Opaque
			});
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000034F4 File Offset: 0x000016F4
		private string getNC()
		{
			int nc = this.nc;
			this.nc = nc + 1;
			string NonceCount = this.nc.ToString();
			while (NonceCount.Length < 8)
			{
				NonceCount = "0" + NonceCount;
			}
			return NonceCount;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00003538 File Offset: 0x00001738
		private string getMD5Hash(string Text)
		{
			byte[] array = MD5.Create().ComputeHash(Encoding.ASCII.GetBytes(Text));
			this._sb.Clear();
			foreach (byte s in array)
			{
				this._sb.Append(s.ToString("x2"));
			}
			return this._sb.ToString();
		}

		// Token: 0x04000022 RID: 34
		private StringBuilder _sb = new StringBuilder();
	}
}
