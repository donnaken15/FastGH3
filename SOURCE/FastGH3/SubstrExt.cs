// turns out i would need file splitting at some point like this, outside of dialogs
// rip road to 5000 line file

using System;
using System.IO;
using System.Text.RegularExpressions;

// ancient functions from dotnetperls or csharp-corner
static class SubstrExt
{
	public static string Quotes(this string v) {
		return '"' + v + '"';
	}
	public static string Parentheses(this string v) {
		return '(' + v + ')';
	}
	public static string Brackets(this string v) {
		return '[' + v + ']';
	}
	public static bool Quoted(this string v) {
		return v.StartsWith("\"") && v.EndsWith("\"");
	}
	//public static bool HasParentheses(this string v) {
	//	return v.StartsWith("(") && v.EndsWith(")");
	//}

	public static string Between(this string v, string a, string b)
	{
		int posA = v.IndexOf(a);
		int posB = v.LastIndexOf(b);
		if (posA == -1)
		{
			return "";
		}
		if (posB == -1)
		{
			return "";
		}
		int adjustedPosA = posA + a.Length;
		if (adjustedPosA >= posB)
		{
			return "";
		}
		return v.Substring(adjustedPosA, posB - adjustedPosA);
	}

	/// <summary>
	/// Get string value after [first] a.
	/// </summary>
	public static string Before(this string v, string a)
	{
		int posA = v.IndexOf(a);
		if (posA == -1)
		{
			return "";
		}
		return v.Substring(0, posA);
	}

	/// <summary>
	/// Get string value after [last] a.
	/// </summary>
	public static string After(this string v, string a)
	{
		int posA = v.LastIndexOf(a);
		if (posA == -1)
		{
			return "";
		}
		int adjustedPosA = posA + a.Length;
		if (adjustedPosA >= v.Length)
		{
			return "";
		}
		return v.Substring(adjustedPosA);
	}
	
	// new stuff
	// wrote this entirely before compiling and winged it, gadang yoloswag 420 blaze it
	// inb4 5 more errors
	static string filt_flat = "(\"(?<q>[^\"]+)\"|(?<f>[^;]+))($|;)";
	static Regex filt_whole = new Regex("^("+filt_flat+")+$", RegexOptions.Singleline | RegexOptions.Compiled);
	static Regex filt_part = new Regex(filt_flat, RegexOptions.Singleline | RegexOptions.Compiled);
	static char[] inv_chars = Path.GetInvalidPathChars(); // assuming this includes double quote
	public static bool testPath(string path) {
		return !(string.IsNullOrWhiteSpace(path) || string.IsNullOrEmpty(path) || path.IndexOfAny(inv_chars) >= 0);
	}
	public static string[] xf(string filt) {
		if (!filt_whole.IsMatch(filt))
			throw new Exception("Invalid filter list: "+filt);
		MatchCollection items = filt_part.Matches(filt);
		string[] filts = new string[items.Count];
		int i = 0;
		foreach (Match m in items) {
			string item = "";
			if (m.Groups["q"].Success)
				item = m.Groups["q"].Value;
			else if (m.Groups["f"].Success)
				item = m.Groups["f"].Value;
			else
				throw new Exception("Failed to get capture from match: (( " + m.Value + " ))");
			if (!testPath(item))
				throw new Exception("Invalid filter part: (( "+item+" ))");
			filts[i++] = item;
		}
		return filts;
	}
	// this was done afterwards, not in one go :(
	// since im writing all this convoluted condensed crap
	// probably took 5 T&E builds, because im dumb
	public static Regex[] xw(string[] filts) { // array from xf, or plain string with valid chars including asterisk for wildcard
		return filts.Map(f=>(f.Split('*').Map<string>(p=>Regex.Escape(p)))).Map(ps => { // my god
			foreach (string part in ps)
				if (part.IndexOfAny(inv_chars) >= 0)
					throw new Exception("Invalid character(s) in part of path filter: " + part + ", full: (( " + string.Join(" <|> ", ps) + " ))");
			return new Regex(string.Join(".*", ps), RegexOptions.Singleline);
		});
	}
	public static Regex[] xw(string filt) {
		return xw(new string[] { filt });
	}
	public static Regex[] xm(string filt) {
		return xw(xf(filt));
	}
	// example text: `*.txt;*.mp3;"why;this*.txt";"test test test"`
	
	public static string argify(string[] args)
	{
		return string.Join(" ", args.Map<string>(s => (s.Contains(" ") && !s.Quoted()) ? s.Quotes() : s)); // awful
	}

#region UGH
	public static T[] ReplaceWith<T>(this Array v, T replace, T with) {
		T[] n = ((T[])v.Clone());
		for (var i = 0; i < v.Length; i++)
		{
			if (!Equals(n[i],replace))
				continue;
			n[i] = with;
		}
		return n;
	}
	public static T[] Spread<T>(this T[] v, T[] i, int w, bool rplI)
	{
		int r = (rplI ? 1 : 0);
		T[] n = new T[v.Length + i.Length - r];
		w += 1 - r;
		Array.Copy(v, n, w);
		Array.Copy(i, 0, n, w, i.Length); // STUPID
		//Array.Copy(i, 0, n, w, v.Length - w + (1 - r)); // STUPID
		/***
		Console.WriteLine("----------------");
		foreach (T fn in n)
			Console.WriteLine("<< {0} >>", fn);
		Console.WriteLine("----------------");
		/**/
		return n;
	}
	public static object[] Map(this object[] v, Func<object, object> tfunc) {
		return v.Map<object>((e,i,a)=>tfunc(e));
	}
	public static object[] Map(this object[] v, Func<object, int, Array, object> tfunc) {
		return v.Map<object>(tfunc);
	}
	public static ST[] Map<ST>(this ST[] v, Func<ST, ST> tfunc) {
		return v.Map<ST,ST>((e,i,a) => tfunc(e));
	}
	public static ST[] Map<ST>(this ST[] v, Func<ST, int, Array, ST> tfunc) {
		return v.Map<ST,ST>(tfunc);
	}
	public static T2[] Map<T1,T2>(this T1[] v, Func<T1, T2> tfunc) {
		return v.Map<T1,T2>((e,i,a) => tfunc(e));
	}
	public static T2[] Map<T1,T2>(this T1[] v, Func<T1, int, Array, T2> tfunc) {
		T2[] n = new T2[v.Length]; // for T1 --> T1 ((T2[])v.Clone());
		for (var i = 0; i < v.Length; i++)
			n[i] = tfunc(v[i], i, v); // absolutely javascript brained
		return n;
	}
#endregion
}
