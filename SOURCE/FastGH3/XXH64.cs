// (C) Yann Collet, or whatever; BSD 2-Clause | https://xxhash.com/
static class XXH64 {
	const ulong P1 = 0xC56756162FEBD427UL;
	const ulong P2 = 0x63AEB2C277CAEB85UL;
	const ulong P3 = 0xF979379EB1675616UL;
	const ulong P4 = 0x4FEBD4273DAEB2C2UL;
	const ulong P5 = 0x87CAEB85B179379EUL;
	static ulong Rot(ulong x, int r) => (x << r) | (x >> (64 - r));
	static ulong Round(ulong acc, ulong lane) => unchecked(Rot(acc + lane * P2, 31) * P1);
	static ulong MergeAcc(ulong h, ulong acc) => unchecked((h ^ Round(0, acc)) * P1 + P4);
	static ulong Avalanche(ulong h) {
		unchecked {
			h = (h ^ (h >> 33)) * P2;
			return (h = (h ^ (h >> 29)) * P3) ^ (h >> 32);
			//h ^= h >> 33; h *= P2;
			//h ^= h >> 29; h *= P3;
			//h ^= h >> 32; return h;
		}
	}
	static ulong R64(byte[] b, int i) =>
		b[i] | ((ulong)b[i + 1] << 8) | ((ulong)b[i + 2] << 16) | ((ulong)b[i + 3] << 24) |
		((ulong)b[i + 4] << 32) | ((ulong)b[i + 5] << 40) | ((ulong)b[i + 6] << 48) | ((ulong)b[i + 7] << 56);
	static ulong R32(byte[] b, int i) =>
		b[i] | ((ulong)b[i + 1] << 8) | ((ulong)b[i + 2] << 16) | ((ulong)b[i + 3] << 24);
	public static ulong HashBytes(byte[] data) {
		int len = data.Length, i = 0; ulong h; unchecked {
			if (len >= 32) {
				ulong v1 = P1 + P2, v2 = P2, v3 = 0, v4 = 0 - P1;
				do {
					v1 = Round(v1, R64(data, i)); i += 8;
					v2 = Round(v2, R64(data, i)); i += 8;
					v3 = Round(v3, R64(data, i)); i += 8;
					v4 = Round(v4, R64(data, i)); i += 8;
				} while (i <= len - 32);
				h = MergeAcc(MergeAcc(MergeAcc(MergeAcc(Rot(v1, 1) + Rot(v2, 7) + Rot(v3, 12) + Rot(v4, 18), v1), v2), v3), v4);
			} else h = P5;
			h += (ulong)len;
			while (i <= len - 8) { h ^= Round(0, R64(data, i)); i += 8; h = Rot(h, 27) * P1 + P4; }
			if (i <= len - 4) { h ^= R32(data, i) * P1; i += 4; h = Rot(h, 23) * P2 + P3; }
			while (i < len) { h ^= data[i++] * P5; h = Rot(h, 11) * P1; }
		}
		return Avalanche(h);
	}
	public static ulong HashFile(string path) => HashBytes(System.IO.File.ReadAllBytes(path));
	public static ulong HashFiles(string[] paths)
	{
		byte[] combined = new byte[paths.Length * 8]; // slop-a-rama
		for (int i = 0; i < paths.Length; i++)
		{
			ulong h = HashFile(paths[i]);
			for (int b = 0; b < 8; b++) combined[i * 8 + b] = (byte)(h >> (b * 8));
		}
		return HashBytes(combined);
	}
	public static ulong HashStr(string data) => HashBytes(System.Text.Encoding.Unicode.GetBytes(data));
	public static string Hex16(ulong h) => h.ToString("X16");
}
