using System;
using System.Diagnostics;
using System.Windows.Forms;

using System.IO;
using System.Text.RegularExpressions;

public static partial class Launcher
{
	public static void vl(object t)
	{
		Console.WriteLine(t);
	}

	//http://csharptest.net/526/how-to-search-the-environments-path-for-an-exe-or-dll/index.html
	/// <summary>
	/// Expands environment variables and, if unqualified, locates the exe in the working directory
	/// or the evironment's path.
	/// </summary>
	/// <param name="exe">The name of the executable file</param>
	/// <returns>The fully-qualified path to the file</returns>
	// <exception cref="System.IO.FileNotFoundException">Raised when the exe was not found</exception>
	public static string where(string e)
	{
		e = Environment.ExpandEnvironmentVariables(e);
		if (File.Exists(e))
			return Path.GetFullPath(e);
		if (string.IsNullOrEmpty(Path.GetExtension(e)) && File.Exists(e+".exe"))
			return Path.GetFullPath(e);
		if (Path.GetDirectoryName(e) == string.Empty)
			foreach (string v in (
				Regex.Replace( // hate, nothing but hate, just hate, a lot of it, hate, hatred, many feelings, all unifying hate
					Environment.GetEnvironmentVariable("PATH") ?? "",
						'[' + new string(Path.GetInvalidPathChars()) + ']', "")).Split(';'))
			{
				string p = Path.Combine(v.Trim(), e);
				for (int i = 0; i < 2; i++)
				{
					if (!string.IsNullOrEmpty(p) && File.Exists(p))
						return Path.GetFullPath(p);
					if (string.IsNullOrEmpty(Path.GetExtension(p)))
						p += ".exe";
					else break;
				}
			}
		return "";
		//throw new FileNotFoundException(new FileNotFoundException().Message, exe);
	}
}

// tried doing unit testing, it sucks
class Test
{
	static string[] files = {
		@"E:\208111\junk\Crypttestpass0.zip",
		@"E:\GH3DefaultPortable\Download.sgh",
		@"E:\charting\songs\3999_Remaster.zip",
		@"E:\charting\songs\FOF MENU.7z",
		@"E:\Lightning Bolt - Dream Genie (RB4 Convert).rar",
		@"C:\Program Files (x86)\FastGH3\SOURCE\FastGH3\Ziptest\bin\Release\test.zip",
		@"E:\chartmisc\customs\Paganini No.24\test.rar",
		@"E:\chartmisc\customs\Paganini No.24\test2.rar",
		@"E:\chartmisc\customs\Paganini No.24\test2.zip",
	};
	struct proctest
	{
		public string exe;
		public string[] tA;
		public string[] xA;
		public string[] pA;
	}
	static void Main(string[] args)
	{
		IExtractor test; string[] list;
		//IExtractor test = new ZipExt(files[1]);
		//string[] list = test.List("d*_song.pak.xen");
		//foreach (string fn in list)
		//	Console.WriteLine(fn);
		
		proctest[] pt = {
			new proctest() { exe = "7z", tA = ExtExt.z7_tA, xA = ExtExt.z7_xA, pA = ExtExt.z7_pA, },
			new proctest() { exe = @"C:\Program Files (x86)\UniExtract\bin\x64\UnRAR", tA = ExtExt.ur_tA, xA = ExtExt.ur_xA, pA = ExtExt.ur_pA, },
			//new proctest() { exe = "tar", tA = ExtExt.bt_tA, xA = ExtExt.bt_xA, pA = ExtExt.bt_pA, },
		};

		foreach (proctest x in pt)
		{
			test = new ExtExt(files[7], x.exe, x.tA, x.xA, x.pA);
			test.Password = "123";
			list = test.List("*.opus");

			Console.WriteLine("----------------");
			foreach (string fn in list)
				Console.WriteLine("<< {0} >>", fn);
			Console.WriteLine("----------------");

			foreach (string fn in list)
			{
				Console.WriteLine("{0}: {1}", fn, test.Extract(fn).Length);
				GC.Collect();
			}
		}

		Console.WriteLine("----- SNG -----");
		test = new SngExt(@"E:\chartmisc\rootmess\Filter - Hey Man Nice Shot (Harmonix).sng");
		list = test.List("*.mid;*.chart");

		Console.WriteLine("----------------");
		foreach (string fn in list)
			Console.WriteLine("<< {0} >>", fn);
		Console.WriteLine("----------------");

		foreach (string fn in list)
		{
			Console.WriteLine("{0}: {1}", fn, test.Extract(fn).Length);
			GC.Collect();
		}


#if false
		string pass = null;
		IExtractor test2;
		retrypass:
		try {
			test2 = new ZipExt(files[true ? 0 : 7], pass);
		} catch (Exception e) {
			Console.WriteLine(e);
			if (pass != null)
				if (MessageBox.Show("Invalid password", "Error", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error) == DialogResult.Cancel)
					goto giveup;
			var form = new unkpass();
			switch (form.ShowDialog())
			{
				case DialogResult.OK:
					pass = form.inp;
					goto retrypass;
				default:
					break;
			}
		}
		giveup:;
#endif
	}
}
