
// c128ks_v2
// replacement to the batch script which has inefficient I/O speed

using System;
using System.IO;
using System.Threading;
using System.Diagnostics;
partial class _
{
#if false
	static int brs(int _)
	{
		if (_ < 1) return 0;
		if (_ < 15)
			return (32 + ((--_ & 3) << 3) << (_ >> 2)); // version 1 layer 3
		return -1; // bad
	}
#endif
#if !desperate // FIX INDEXES OF PRINTING STRINGS, low priority again
	string td(bool enc) // done text
	{
		// \ncoder done
		return string.Format(T[3]+T[4],T[enc?5:6]);
	}
#endif
	Process d, e; // sox/ffmpeg, helix
	Thread D, E; // decoder thread, encoder thread
	// bounded ring: keeps d/e CPU independent without unbounded Clone/List growth
	//const int a = 1 << 17; // decoder reading doesn't surpass this (128k) in a singular call, typically reads ~1800 bytes
	//const int N = 10; // pooled blocks (backpressure when full) // WHY ISN'T THIS COMPILED LIKE A LITERAL CONST/PREPROCESSOR VALUE
	byte[][] P; // pool
	int[] L; // valid length per queued slot
	int h, t, n; // head, tail, count
	object G = new object(); // gate for Monitor
	public int[] B = new int[2]; // current block
	public int[] X = new int[2]; // process exit codes
	bool[] f = new bool[2]; // decoder and encoder statuses
	bool C = false; // cancel task

	bool F; // has ffmpeg

	public bool c = false, S = false; // force channel parameter, is stereo
	public byte m = 1; // mode (0 = stereo, 1 = joint, 2 = dual, 3 = single)
	private ushort R = 96; // bitrate
	public ushort r = 32000; // sample rate
	public bool
#if VBR
		v = false, // variable bitrate (don't use)
#endif
		Z = false; // force rate
#if !desperate
	public bool l = true, i = false; // log processes, verbose thread info
#endif
	public string I, O; // file names
	
	public static Process x(string _)
	{
		return new Process()
		{
			StartInfo = new ProcessStartInfo()
			{
				FileName = _,
				// the only instance I can see string.Format being useful here
				RedirectStandardOutput = true,
				RedirectStandardInput = true,
				//RedirectStandardError = true,
				CreateNoWindow = false,
				UseShellExecute = false
			}
		};
	}

	//public _(string i) : this(i, null) { }
	public _(string I, string O)
	{
		if (O == null)
			O = I + T[0];
		string ffp = w(T[7]);
		F = ffp != null;
		this.I = I;
		this.O = O;
		// create processes for sox/ffmpeg and helix
		d = x(!F ? p + T[1] : ffp);
		e = x(p + T[2]);
		// thread to asynchronously read bytes from decoder
		D = new Thread(() => {
			if (C)
				return;
			int bi = 0;
			int ret = 0;
			Stream OUT = d.StandardOutput.BaseStream;
			while (true)
			{
				if (C)
					break;
				int slot;
				lock (G)
				{
					while (n == (((10))) && !C)
						Monitor.Wait(G);
					if (C)
						break;
					slot = h;
				}
				byte[] buf = P[slot];
				int c = 0;
				while (c < (1 << 17))
				{
					if (C)
						break;
					ret = OUT.Read(buf, c, (1 << 17) - c);
					if (ret <= 0)
						break;
					c += ret;
				}
				if (C)
					break;
				if (c == 0)
					break; // EOF, nothing left
				lock (G)
				{
					L[slot] = c;
					h = (h + 1) % (((10)));
					n++;
					B[0] = bi++;
					Monitor.Pulse(G);
				}
				if (ret <= 0)
					break; // short block was EOF tail
			}
#if !desperate
			if (this.i && !l)
				Console.WriteLine(T[3]+T[4], T[6]);
#endif
			f[0] = true;
			if (d.HasExited)
				X[0] = d.ExitCode;
			lock (G)
				Monitor.PulseAll(G);
		});
		// thread to asynchronously encode data queued by above thread
		E = new Thread(() => {
			int bi = 0;
			Stream IN = e.StandardInput.BaseStream;
			while (true)
			{
				int slot, len;
				lock (G)
				{
					while (n == 0 && !f[0] && !C)
						Monitor.Wait(G);
					if (C)
						break;
					if (n == 0)
						break; // decoder done, queue drained
					slot = t;
					len = L[slot];
				}
				if (e.HasExited)
				{
					X[1] = e.ExitCode;
					break;
				}
				IN.Write(P[slot], 0, len);
				lock (G)
				{
					t = (t + 1) % (((10)));
					n--;
					B[1] = bi++;
					Monitor.Pulse(G);
				}
			}
			//try // what instance would cause an exception here
			//{
				IN.Flush();
				e.StandardInput.Close(); // EOF so helix finalizes
			//}
			//catch
			//{
			//}
#if !desperate
			if (this.i && !l)
				Console.WriteLine(T[3]+T[4], T[5]);
#endif
			f[1] = true;
		});
	}

#if !desperate
	DateTime st;
	public TimeSpan t = new TimeSpan(0);
#endif

	public void s()
	{
		if (!File.Exists(I))
			throw new /*FileNotFound*/Exception(
#if !desperate
				T[7]
#endif
			);
		e.StartInfo.Arguments = "- \"" + O + T[11] + ((int)m) +
#if VBR
			" -" + (v ? 'V' : 'B')
#else
			" -B"
#endif
			+ R.ToString();
		d.StartInfo.Arguments = string.Format(T[4]+(c ? T[5] : " ")+(Z ? T[6] : ""),
			/* 0 */ I,
			/* 1 */ F ? "a" : "" /* audio switch labels */,
			/* 2 */ T[F ? 8 : 9] /* program specific switches */,
			/* 3 */ r,
			/* 4 */ S ? 2 : 1) + " -" + (F ? 'f' : 't') + T[10];
		P = new byte[(((10)))][];
		L = new int[(((10)))];
		for (int i = 0; i < (((10))); i++)
			P[i] = new byte[1 << 17];
		f[0] = f[1] = C = (h = t = n = B[0] = B[1] = X[0] = X[1] = 0) == 1;
#if !desperate
		d.StartInfo.RedirectStandardError = e.StartInfo.RedirectStandardError = !l;
		if (i)
		{
			// print process args
			Console.WriteLine(T[12],
				T[5], T[6], T[3]+' ', T[13], T[14],
				d.StartInfo.FileName, d.StartInfo.Arguments,
				e.StartInfo.FileName, e.StartInfo.Arguments);
			// Reading/writing %dkb per block, blocks processed:
			Console.WriteLine(T[15] + (BS >> 10).ToString() + T[16]);
		}
		st = DateTime.Now;
#endif
		d.Start(); D.Start();
		// for maximized CPU time, save bytes from decoder
		// and asynchronously write the bytes at the
		// separate speed that encoder can do
		e.Start(); E.Start();
#if !desperate
		if (i && !l)
		{
			while (!done[0] || !done[1])
			{
				Console.Write(T[14]
					+(B[0]).ToString().PadLeft(6)+'/'
					+(B[1]).ToString().PadLeft(6)+'\r');
				Thread.Sleep(4);
			}
			Console.WriteLine();
		}
#else
		while (!f[0] || !f[1])
			Thread.Sleep(4);
#endif
		Q(false);
	}

	//public void Q()
	//{
	//	Q(true);
	//}
	public void Q(bool _)
	{
		C = _;
		if (_)
		{
			if (D.ThreadState != 0 && E.ThreadState != 0)
				return;
			lock (G)
				Monitor.PulseAll(G);
		}
		D.Join();
		E.Join();
		if (_)
		{
			if (!d.HasExited)
				d.Kill();
			if (!e.HasExited)
				e.Kill();
			C = false;
		}
		else
		{
			// wait for children after EOF so MP3 is fully finalized
			if (!d.HasExited)
				d.WaitForExit();
			X[0] = d.ExitCode;
			if (!e.HasExited)
				e.WaitForExit();
			X[1] = e.ExitCode;
		}
		for (int i = 0; i < 2; i++)
			if (X[i] != 0)
				throw new Exception(
#if !desperate
					T[i==1?5:6] + T[3] + T[17] + X[i].ToString()
#endif
				);
#if !desperate
		t = DateTime.Now - st;
#endif
		P = null;
		L = null;
	}
	static string p = Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName) + '\\';

#if C128KS_STANDALONE
	// PROGRAM

	//http://csharptest.net/526/how-to-search-the-environments-path-for-an-exe-or-dll/index.html
	/// <summary>
	/// Expands environment variables and, if unqualified, locates the exe in the working directory
	/// or the evironment's path.
	/// </summary>
	/// <param name="exe">The name of the executable file</param>
	/// <returns>The fully-qualified path to the file</returns>
	// <exception cref="System.IO.FileNotFoundException">Raised when the exe was not found</exception>
	public static string w(string _)
	{
		_ = Environment.ExpandEnvironmentVariables(_);
		if (!File.Exists(_))
		{
			if (Path.GetDirectoryName(_) == "")
			{
				string PATH = Environment.GetEnvironmentVariable(T[3]);
				if (PATH != null)
				{
					foreach (char c in Path.GetInvalidPathChars())
						PATH = PATH.Replace(c.ToString(), "");
					//foreach (string v in (System.Text.RegularExpressions.Regex.Replace(
					//	Environment.GetEnvironmentVariable(T[3]),
					//		'[' + new string(Path.GetInvalidPathChars()) + ']', "") ?? "").Split(';'))
					foreach (string v in PATH.Split(';'))
					{
						try
						{
							string p = v.Trim();
							if (!string.IsNullOrEmpty(p) && File.Exists(p = Path.Combine(p, _)))
								return Path.GetFullPath(p);
						}
						catch
						{

						}
					}
				}
			}
			return null;
			//throw new FileNotFoundException(new FileNotFoundException().Message, exe);
		}
		return Path.GetFullPath(_);
	}

#if false
	// desperate
	public static string RS(string _)
	{
		return Encoding.ASCII.GetString(Encoding.Unicode.GetBytes(_));
	}
#endif

	public static int Main(string[] _)
	{
		//c128ks - Encode constant rate audio files from custom songs
		//Console.WriteLine(RS("ㅣ㠲獫ⴠ䔠据摯⁥潣獮慴瑮爠瑡⁥畡楤⁯楦敬⁳牦浯挠獵潴⁭潳杮s"));
		if (_.Length < 1)
		{
#if false // BLOOOAAT STILLL
			Console.WriteLine(splash);
#endif
			return 1;
		}
		_ e = new _(_[0], _.Length >= 2 ? _[1] : null);
		if (_.Length > 2)
		{
			bool flag = true;
			char switch_name = '\0';
			for (int i = 2; i < _.Length; i++)
			{
				if (flag)
				{
					if (_[i].Length != 2 || _[i][0] != '-')
					{
						throw new /*Argument*/Exception(
#if !desperate
							T[18]+_[i]
#endif
						);
						//return;
					}
					char arg_name = _[i][1];
					switch (arg_name)
					{
#if !desperate
						case 'q':
							e.l = false;
							break;
						case 'p':
							e.i = true;
							break;
#endif
#if VBR
						case 'v':
							e.v = true;
							break;
#endif
						case 'c':
						case 'b':
						case 'r':
							if (i >= _.Length - 1)
								throw new /*ArgumentNull*/Exception(
#if !desperate
									_[i]
#endif
								);
							flag = false;
							switch_name = arg_name;
							break;
#if !desperate
						default:
							throw new /*Argument*/Exception(
								T[18]+_[i]
							);
#endif
					}
				}
				else
				{
					// only integer arguments right now
					ushort value = ushort.Parse(_[i], System.Globalization.CultureInfo.InvariantCulture);
					switch (switch_name)
					{
						case 'c':
							e.c = true;
							e.m = (byte)((e.S = (value != 1)) ? 1 : 3);
							break;
						case 'b':
							e.R = ((value > 48 ? value : 48) < 320 ? value : (ushort)320);
							break;
						case 'r':
							e.Z = true;
							e.r = value;
							break;
						default:
							throw new /*Argument*/Exception(
#if !desperate
								T[18]+_[i]
#endif
							);
					}
					flag = true;
				}
			}
		}
#if !desperate
		Console.CancelKeyPress += (s, d) => {
			// thinking if this is still controllable from the command prompt during launcher, because
			// if ctrl-c is hit, song conversion and overall execution should be cancelled, but also
			// now i have the game launching ahead of time
			if (d.SpecialKey != ConsoleSpecialKey.ControlC)
				return;
			Console.WriteLine(T[25]);
			d.Cancel = true;
			e.CT(true);
		};
#endif
		e.s();
#if !desperate
		Console.WriteLine(e.t);
#endif
		return 0;
	}
#endif
					}

