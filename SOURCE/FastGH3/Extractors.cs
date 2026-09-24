
#if !USE_SZL
using Ionic.Zip;
using Ionic.Zlib;
#else
using ICSharpCode.SharpZipLib.Zip;
using ICSharpCode.SharpZipLib.GZip;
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
		if (p.HasExited)
			if (p.ExitCode != 0)
				throw new Exception(stderr);
		Launcher.vl(stderr);
	}
	public string[] List()
	{
		return List("*");
	}
	public string[] List(string filt)
	{
		string[] filts = SubstrExt.xf(filt);
		filts = filts.Map<string>(norm);
		Process t = xP(exe, insertFilts(tA, filts));
		t.Start();
		//t.BeginErrorReadLine();
		string[] list = t.StandardOutput.ReadToEnd().Replace("\r", "").Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
		if (Path.GetFileName(exe).StartsWith("7z"))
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
#if false
		Launcher.vl(x.StartInfo.FileName);
		Launcher.vl(x.StartInfo.Arguments);
#endif
		return x;
	}
	public void Extract(string outdir, params string[] files)
	{
		Process x = xP(exe, insertFilts(xA, files.Map<string>(norm)));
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
		this.tA = tA.ReplaceWith("<a>", i); this.xA = xA.ReplaceWith("<a>", i); this.pA = pA.ReplaceWith("<a>", i);
		Launcher.vl("initiating external extractor: <" + exe + ">");
		foreach (string[] a in new string[][] { tA, xA, pA })
			Launcher.vl(" >> "+SubstrExt.argify(a));
		if (List().Length < 1)
			throw new InvalidDataException("No files found in zip: " + i);
	}
	public string Password
	{
		set
		{
			foreach (string[] _ in new string[][] { tA, xA, pA })
			{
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
		}
	}
	public static string pblank = "-p\"\"";
	public static readonly string[] // graciously, 7z and unrar prompts for/requires the password even when listing files and names aren't encrypted
		z7_tA = new string[] { "l", pblank, "-ba", "--", "<a>", "<f>" }, // also HACK: .ReplaceWith(pblank, ...)
		z7_xA = new string[] { "x", pblank, "-oao", "--", "<a>", "<f>" },
		z7_pA = new string[] { "x", pblank, "-so", "--", "<a>", "<f>" },
		// -- i was having an aneurysm because cygwin and gnuwin32 were placed in front of system32 where i cant use windows tar, and i was using literal bsdtar.exe, kill me
		bt_tA = new string[] { "-tf", "<a>", "--", "<f>" },
		bt_xA = new string[] { "-xvf", "<a>", "--", "<f>" },
		bt_pA = new string[] { "-xOf", "<a>", "--", "<f>" },
		// --
		ur_tA = new string[] { "lb",   pblank, "--", "<a>", "<f>" },
		ur_xA = new string[] { "-xvf", pblank, "--", "<a>", "<f>" },
		ur_pA = new string[] { "p",    pblank, "-c-", "-ierr", "--", "<a>", "<f>" } // euuuuuughhhhhh //,
		//uz_tA = new string[] {  }, // zipinfo?, why even // because crazy
		//uz_xA = new string[] {  },
		//uz_pA = new string[] {  }
		;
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
		{
			foreach (Regex fi in filts)
				if (fi.IsMatch(f.n))
				{
					cb(f);
					break;
				}
		}
	}
	public void Extract(string outdir, string[] files)
	{
		ForEach(new string[] { "*" }, fn => {
			if (Array.IndexOf(files, fn) < 0)
				return;
			File.WriteAllBytes(outdir + '\\' + fn, fn.d);
		});
	}
	public byte[] Extract(string file)
	{
		foreach (Sng.File f in sng.fl)
			if (f.n == file)
				return f.d;
		return null;
	}
	public string Password { set { } }
	public SngExt(string f)
	{
		sng = Sng.Load(f);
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
		ForEach(SubstrExt.xf(filt), fn => files.Add(fn.Name));
		return files.ToArray();
	}
	public void ForEach(string[] filt, Action<ZipEntry> cb)
	{
		Regex[] filts = SubstrExt.xw(filt);
		foreach (ZipEntry f in zip)
		{
			foreach (Regex fi in filts)
				if (fi.IsMatch(f.Name))
				{
					cb(f);
					break;
				}
		}
	}
	public void Extract(string outdir, string[] files)
	{
		ForEach(files, fn => {
			string isol = Path.Combine(outdir, Path.GetDirectoryName(fn.Name)); Directory.CreateDirectory(isol);
			Stream s = zip.GetInputStream(fn), o = File.Open(Path.Combine(isol, Path.GetFileName(fn.Name)), FileMode.Create);
			s.CopyTo(o);
			o.Dispose();
			s.Dispose();
		});
	}
	public byte[] Extract(string file)
	{
		Stream s = zip.GetInputStream(zip.GetEntry(file.Replace('/', '\\'/*concerned about this*/)));
		MemoryStream o = new MemoryStream(); s.CopyTo(o); s.Dispose(); return o.ToArray();
	}
	public string Password
	{
		set
		{
			bool locked = false;
			foreach (ZipEntry e in zip) {
				if (!(locked = e.IsCrypted))
					continue; // the real question now about which is faster: `continue` short circuit or run to the very end of the block
				break;
			}
			if (!locked)
				return;
			zip.Password = value;
			Stream dummy = zip.GetInputStream(0);
			// guessing index zero is the first file available :/
			// and that it throws if password is incorrect
			dummy.Close();
			// Contains("decrypt")
		}
	}
	public ZipExt(string input) : this(input, null) { }
	public ZipExt(string i, string p)
	{
		zip =
#if !USE_SZL
			ZipFile.Read
#else
			new ZipFile
#endif
		(i);
		Launcher.vl("log.zip: " + i);
		bool unlocked = false;
#if !USE_SZL
		// DO LATER, DNZ SOURCE ISN'T LOADING IN RIGHT NOW FOR SOME REASON
#else
		unlocked = true;
		
		// should handle this pseudo brute force somewhat externally
#if false
		string pass = "";
		if (locked)
		{
			Launcher.vl("Password protected, testing GHTCP passwords");
			for (int pi = -1; pi < 2 /*passwords.Length*/; pi++)
			{
				try
				{
					if (p == null && pi == -1)
						continue;
					pass = zip.Password = pi == -1 ? p : passwords[pi];
					//Launcher.vl("-- "+pass);
					Stream dummy = zip.GetInputStream(0);
					// guessing index zero is the first file available :/
					// and that it throws if password is incorrect
					dummy.Close();
					unlocked = true;
					break; // breaking through try, perturbing... // LOL banger comment - t. future me
				}
				catch { }
			}
			if (!unlocked)
			{
				throw new Exception("Couldn't unlock ZIP using GHTCP passwords");
				// TODO: password dialog
			}
		}
		else
			Launcher.vl("No password");
#endif

		if (unlocked)
#endif
		{
#if !USE_SZL
#else
			// forgot/dont know what to do here
#endif
		}
	}
}


