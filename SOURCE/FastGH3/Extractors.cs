
#if !USE_SZL
using Ionic.Zip;
using Ionic.Zlib;
#else
using ICSharpCode.SharpZipLib.Zip;
//using ICSharpCode.SharpZipLib.GZip;
#endif

using System;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;

//public enum VFSType
//{
//	Filesystem, Zip, RAR, Zip7, SNG
//}
public interface IExtractor
{
	string[] List();
	string[] List(string filt);
	void Extract(string outdir, params string[] files);
	byte[] Extract(string file);
	string Password { set; }
	//VFSType Type { get; }
	// make for SZL/DNZ, SNG, 7z, unrar, unzip, bsdtar, FS
}
public class ExtExt : IExtractor
{
	// -------------------------------------------------------------------------------------
	// -------------------------------------------------------------------------------------
	// -------------------------------------------------------------------------------------
	// -------------------------------------------------------------------------------------
	// WINTAR ONLY ACCEPTS FORWARD SLASHES, UNRAR ONLY ACCEPTS BACKWARD SLASHES
	// -------------------------------------------------------------------------------------
	// -------------------------------------------------------------------------------------
	// -------------------------------------------------------------------------------------
	// -------------------------------------------------------------------------------------
	string exe; string[] tA, xA, pA; // view/extract/pipe args
	string i; // input
	bool fs {
		get {
			return Path.GetFileName(exe).EndsWith("tar");
		}
	}
	string norm(string s)
	{
		return s.Replace(fs ? '\\' : '/', fs ? '/' : '\\');
	}
	void test(Process p)
	{
		p.WaitForExit();
		string stderr = p.StandardError.ReadToEnd();
		Launcher.vl((stderr+"\nexit: "+p.ExitCode).Replace("\r","").Trim());
		if (p.HasExited)
			if (p.ExitCode != 0)
				throw new Exception(stderr);
	}
	public string[] List()
	{
		return List("*");
	}
	string ExeName => Path.GetFileName(exe);
	bool is7z => ExeName.StartsWith("7z"); // MIGHT AS WELL
	public string[] List(string filt)
	{
		string[] filts = SubstrExt.xf(filt);
		filts = filts.Map<string>(norm);
		Process t = xP(exe, insertFilts(tA, filts));
		t.Start();
		//t.BeginErrorReadLine();
		string[] list = t.StandardOutput.ReadToEnd().Replace("\r", "").Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
		if (is7z)
			list = list.Map<string>(s => s.Substring(53)); // 🤞
		test(t);
		return list;
	}
	static Process xP(string exe, string[] args)
	{
		var x = new Process()
		{
			StartInfo = new ProcessStartInfo()
			{
				FileName = exe, Arguments = SubstrExt.argify(args),
				RedirectStandardOutput = true, RedirectStandardError = true,
				UseShellExecute = false, CreateNoWindow = false,
			}
		};
#if true
		Launcher.vl(x.StartInfo.FileName);
		Launcher.vl(x.StartInfo.Arguments);
#endif
		return x;
	}
	public void Extract(string outdir, params string[] files)
	{
		Process x = xP(exe, insertFilts(xA, files.Map<string>(norm)).ReplaceWith("<d>" /* DOUBLE HACK */, (is7z ? "-o" : "") + outdir));
		x.Start();
		//x.BeginErrorReadLine();
		x.BeginOutputReadLine();
		test(x);
	}
	public byte[] Extract(string file)
	{
		Process x = xP(exe, pA.ReplaceWith("<f>", norm(file).Quotes()));
		x.Start();
		//x.BeginErrorReadLine();
		MemoryStream ms = new MemoryStream(new byte[0x4ffffff]); // tar messing up on dream genie rar after album.png, WTF
		x.StandardOutput.BaseStream.CopyTo(ms);
		test(x);
		ms.SetLength(ms.Position);
		return ms.ToArray();
	}
	static string[] insertFilts(string[] a, string[] b)
	{
		int why = Array.IndexOf(a, "<f>");
		if (why < 0)
			throw new Exception("why");
		return a.Spread(b, why, true);
	}
	public ExtExt(string input, string exe, string[] tA, string[] xA, string[] pA)
	{
		i = Path.GetFullPath(input);
		if (!File.Exists(i))
			throw new FileNotFoundException("File not found",i);
		if (string.IsNullOrEmpty(Launcher.where(exe)))
			throw new Exception("Program not found in PATH or current directory: "+exe);
		this.exe = exe;
		this.tA = tAb = tA.ReplaceWith("<a>", i);
		this.xA = xAb = xA.ReplaceWith("<a>", i);
		this.pA = pAb = pA.ReplaceWith("<a>", i);
		Launcher.vl("initiating external extractor: <" + exe + ">");
#if true // testing
		foreach (string[] a in new string[][] { tA, xA, pA })
			Launcher.vl(" >> " + SubstrExt.argify(a));
#endif
		if (List().Length < 1)
			throw new InvalidDataException("No files found in zip: " + i);
	}
	string[] tAb, xAb, pAb; // im so stupid
	public string Password
	{
		set
		{
			foreach (string[] _ in new string[][] {
				(tA = (string[])tAb.Clone()), // just making sure templates don't get just trashed by multi use
				(xA = (string[])xAb.Clone()), // most oblivious case: single guess from GHTCP SGH/TGH
				(pA = (string[])pAb.Clone()), // edge case: multi threaded password testing?? (already forgot where i was going with this)
			}) {
				for (int i = 0; i < _.Length; i++)
				{
					if (!_[i].StartsWith("-p")) // kind of hack
						continue;
					_[i] = string.IsNullOrEmpty(value) ? pblank : ("-p"+value);
					//Console.WriteLine(_[i]);
					//Console.WriteLine(string.Join(" ",_));
					break;
				}
			}
			Extract("*"); // 7z and unrar DO NOT PROMPT FOR THE PASSWORD!!!, unless the header itself is encrypted i guess
		}
	}
	public static string pblank = "-p\"\"";
	public static readonly string[]
		z7_tA = new string[] { "l", pblank, "-ba", "--", "<a>", "<f>" },
		z7_xA = new string[] { "x", pblank, "-y", "<d>", "--", "<a>", "<f>" },
		z7_pA = new string[] { "x", pblank, "-so", "--", "<a>", "<f>" },
		// -- i was having an aneurysm because cygwin and gnuwin32 were placed in front of system32 where i cant use windows tar, and i was using literal bsdtar.exe, kill me
		bt_tA = new string[] { "-tf", "<a>", "--", "<f>" },
		bt_xA = new string[] { "-xvf", "<a>", "-C", "<d>", "--", "<f>" },
		bt_pA = new string[] { "-xOf", "<a>", "--", "<f>" },
		// --
		ur_tA = new string[] { "lb", pblank, "--", "<a>", "<f>" },
		ur_xA = new string[] { "x",  pblank, "-ierr", "-y", "-o+", "--", "<a>", "<f>", "<d>" },
		ur_pA = new string[] { "p",  pblank, "-ierr", "-c-", "--", "<a>", "<f>" } // euuuuuughhhhhh //,
		//uz_tA = new string[] {  }, // zipinfo?, why even // because crazy
		//uz_xA = new string[] {  },
		//uz_pA = new string[] {  }
		; // t = test, x = extract, p = pipe
}
public class SngExt : IExtractor
{
	Sng sng;
	public string[] List()
	{
		return sng.fl.Map((f) => f.n);
	}
	public string[] List(string filt)
	{
		List<string> files = new List<string>();
		ForEach(SubstrExt.xf(filt), f => files.Add(f.n));
		return files.ToArray();
	}
	public void ForEach(string[] filt, Action<Sng.File> cb)
	{
		Regex[] filts = SubstrExt.xw(filt);
		foreach (Sng.File f in sng.fl)
			foreach (Regex fi in filts)
				if (fi.IsMatch(f.n))
				{
					cb(f);
					break;
				}
	}
	public void Extract(string outdir, string[] files)
	{
		ForEach(new string[] { "*" }, fn => {
			if (Array.IndexOf(files, fn.n) < 0)
				return;
			File.WriteAllBytes(Path.Combine(outdir, fn.n), fn.d);
		});
	}
	public byte[] Extract(string file)
	{
		foreach (Sng.File f in sng.fl)
			if (f.n.ToLower() == file.ToLower())
				return f.d;
		return null;
	}
	public string Password { set { } }
	public SngExt(string f)
	{
		sng = Sng.Load(f);
	}

	public void GenerateINI(Stream o) {
		StreamWriter tw = new StreamWriter(o);
		tw.WriteLine("[song]");
		foreach (string key in sng.m.Keys)
			tw.WriteLine(key + '=' + sng.m[key]);
		tw.Dispose();
	}
}
public class ZipExt : IExtractor
{
	//VFSType Type
	//{
	//	get { return VFSType.Zip; }
	//}
	ZipFile zip = null; // input
	public string[] List()
	{
		return List("*");
	}
	public string[] List(string filt)
	{
		List<string> files = new List<string>();
		ForEach(SubstrExt.xf(filt), f => files.Add(f.
#if !USE_SZL
			FileName
#else
			Name
#endif
		));
		return files.ToArray();
	}
	public void ForEach(string[] filt, Action<ZipEntry> cb)
	{
		Regex[] filts = SubstrExt.xw(filt);
		foreach (ZipEntry f in zip)
		{
			foreach (Regex fi in filts)
				if (fi.IsMatch(f.
#if !USE_SZL
					FileName
#else
					Name
#endif
				)) {
					cb(f);
					break;
				}
		}
	}
	public void Extract(string outdir, string[] files)
	{
		ForEach(files, f => {
			string isol = Path.Combine(outdir, Path.GetDirectoryName(f.
#if !USE_SZL
				FileName
#else
				Name
#endif
			)); Directory.CreateDirectory(isol);
			Stream s =
#if USE_SZL
				zip.GetInputStream(f)
#else
				f.OpenReader()
#endif
				, o = File.Open(Path.Combine(isol, Path.GetFileName(f.
#if !USE_SZL
					FileName
#else
					Name
#endif
				)), FileMode.Create);
			s.CopyTo(o);
			o.Dispose();
			s.Dispose();
		});
	}
	public byte[] Extract(string file)
	{
		Stream s =
#if USE_SZL
			zip.GetInputStream(zip.GetEntry(file.Replace('/', '\\'/*concerned about this*/)));
#else
			zip[file.Replace('\\', '/')].OpenReader();
#endif
		MemoryStream o = new MemoryStream(); s.CopyTo(o); s.Dispose(); return o.ToArray();
	}
	public string Password
	{
		set
		{
			bool locked = false;
			foreach (ZipEntry e in zip)
			{
				Launcher.vl(e.
#if !USE_SZL
					FileName
#else
					Name
#endif
				);
				if (!(locked = e.
#if !USE_SZL
					UsesEncryption
#else
					IsCrypted
#endif
				))
					continue; // the real question now about which is faster: `continue` short circuit or run to the very end of the block
				break;
			}
			if (!locked)
				return;
			zip.Password = value;
#if USE_SZL
			Stream dummy = zip.GetInputStream(0);
			// guessing index zero is the first file available :/
			// and that it throws if password is incorrect
			dummy.Close();
#else
			// ???????????????
			Stream dummy = new MemoryStream();
			zip[0].Extract(dummy);
			dummy.Close();
#endif
			// Contains("decrypt")
		}
	}
	public ZipExt(string i)
	{
		zip =
#if !USE_SZL
			ZipFile.Read
#else
			new ZipFile
#endif
		(i);
		//Launcher.vl("log.zip: " + i);
		//bool unlocked = false;
#if !USE_SZL
		zip.ExtractExistingFile = ExtractExistingFileAction.OverwriteSilently;
#endif
	}
	// kind of useless, thinking this over again
//	public ZipExt(string i, string p) : this(i)
//	{
//#if !USE_SZL
//		Password = p; // stupid DNZ doesn't gate extraction with an exception if the password is wrong or isn't supplied at all
//#endif
//	}
}
#if false
// :((((((((((
public class FSExt : IExtractor
{
	DirectoryInfo di;
	IEnumerable<FileInfo> it => di.EnumerateFiles("*", SearchOption.AllDirectories); // ...
	string rel(FileInfo f) => f.FullName.Replace(di.FullName.TrimEnd(sep) + sep, "");
	static readonly char sep = Path.DirectorySeparatorChar;
	public string[] List() => List("*");
	public string[] List(string f) => di.GetFiles(f).Map(fi => fi.Name);
	public FileInfo Find(string file)
	{
		foreach (FileInfo f in it)
			if (rel(f).ToLower() == file.ToLower()) // i dont know what im doing here now
				return f;
#if false
		throw new FileNotFoundException("File "+file+" not found in "+di.FullName);
#else
		return null;
#endif
	}
	public byte[] Extract(string file) => File.ReadAllBytes(Find(file).FullName);
	public void Extract(string outdir, string[] files)
	{
		foreach (string f in files)
		{
			string ff = f.Replace('/', '\\');
			FileInfo fi = Find(ff);
			fi.CopyTo(Path.Combine(outdir, rel(fi)));
		}
	}
	public FSExt(string d)
	{
		di = new DirectoryInfo(d);
		if (!di.Exists)
			throw new DirectoryNotFoundException();
	}
	public string Password { set { } }
}
#endif
