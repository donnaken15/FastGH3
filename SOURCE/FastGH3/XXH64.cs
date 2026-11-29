// (C) Yann Collet, or whatever; BSD 2-Clause | https://xxhash.com/
// claude, dgaf, as long as its least performance overhead
static class XXH64 {
	static readonly ulong // const inflates IL OBVIOUSLY because the integers are inlined (0x4D5 vs 0x511)
		v = 0xC56756162FEBD427UL, w = 0x63AEB2C277CAEB85UL,
		x = 0xF979379EB1675616UL, y = 0x4FEBD4273DAEB2C2UL,
		z = 0x87CAEB85B179379EUL;
	static ulong rt(ulong x, int r) => (x << r) | (x >> (64 - r));
	static ulong rnd(ulong a, ulong l) => unchecked(rt(a + l * w, 31) * v);
	static ulong ma(ulong h, ulong a) => unchecked((h ^ rnd(0, a)) * v + y);
	static ulong a(ulong h) {
		unchecked {
			h = (h ^ (h >> 33)) * w;
			return (h = (h ^ (h >> 29)) * x) ^ (h >> 32);
		}
	}
	static ulong r6(byte[] b, int i) => r3(b, i) | ((ulong)b[i + 4] << 32) | ((ulong)b[i + 5] << 40) | ((ulong)b[i + 6] << 48) | ((ulong)b[i + 7] << 56);
	static ulong r3(byte[] b, int i) => b[i] | ((ulong)b[i + 1] << 8) | ((ulong)b[i + 2] << 16) | ((ulong)b[i + 3] << 24);
	public static ulong bytes(byte[] _) {
		int len = _.Length, i = 0; ulong h; unchecked {
			if (len < 32)
				h = z;
			else { // compiler (or at least dnspy) auto-optimizes `goto` to `else`
				ulong v2 = w, v1 = v + v2, v3 = 0, v4 = 0 - v;
				do {
					v1 = rnd(v1, r6(_, i)); i += 8;
					v2 = rnd(v2, r6(_, i)); i += 8;
					v3 = rnd(v3, r6(_, i)); i += 8;
					v4 = rnd(v4, r6(_, i)); i += 8;
				} while (i <= len - 32);
				h = ma(ma(ma(ma(rt(v1, 1) + rt(v2, 7) + rt(v3, 12) + rt(v4, 18), v1), v2), v3), v4);
			}
			h += (ulong)len;
			while (i <= len - 8) { h ^= rnd(0, r6(_, i)); i += 8; h = rt(h, 27) * v + y; }
			if (i <= len - 4) { h ^= r3(_, i) * v; i += 4; h = rt(h, 23) * w + x; }
			while (i < len) { h ^= _[i++] * z; h = rt(h, 11) * v; }
		}
		return a(h);
	}
	public static ulong file(string p) => bytes(System.IO.File.ReadAllBytes(p));
	public static ulong files(string[] p)
	{
		byte[] combined = new byte[p.Length * 8]; // slop-a-rama
		for (int i = 0; i < p.Length; i++)
		{
			ulong h = file(p[i]);
			for (int b = 0; b < 8; b++) combined[i * 8 + b] = (byte)(h >> (b * 8));
		}
		return bytes(combined);
	}
	public static ulong str(string _) => bytes(System.Text.Encoding.Unicode.GetBytes(_));
}
