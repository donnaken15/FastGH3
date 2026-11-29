// FastGH3 stand-in for SharpZipLib compress streams.
// Inflater, InflaterInputStream, and GZipInputStream stay the real decompressors.
// Writing a deflate or gzip stream throws NotImplementedException.

using System;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;

namespace ICSharpCode.SharpZipLib.Zip.Compression
{
	public enum DeflateStrategy
	{
		Default = 0,
		Filtered = 1,
		HuffmanOnly = 2
	}

	public class Deflater
	{
		public const int BEST_COMPRESSION = 9;
		public const int BEST_SPEED = 1;
		public const int DEFAULT_COMPRESSION = -1;
		public const int NO_COMPRESSION = 0;
		public const int DEFLATED = 8;

		public Deflater()
		{
		}

		public Deflater(int level)
		{
		}

		public Deflater(int level, bool noZlibHeaderOrFooter)
		{
		}

		public void Reset()
		{
			throw new NotImplementedException();
		}

		public long TotalIn
		{
			get { throw new NotImplementedException(); }
		}

		public long TotalOut
		{
			get { throw new NotImplementedException(); }
		}

		public void Flush()
		{
			throw new NotImplementedException();
		}

		public void Finish()
		{
			throw new NotImplementedException();
		}

		public bool IsFinished
		{
			get { throw new NotImplementedException(); }
		}

		public bool IsNeedingInput
		{
			get { throw new NotImplementedException(); }
		}

		public void SetInput(byte[] input)
		{
			throw new NotImplementedException();
		}

		public void SetInput(byte[] input, int offset, int count)
		{
			throw new NotImplementedException();
		}

		public void SetLevel(int level)
		{
			throw new NotImplementedException();
		}

		public int GetLevel()
		{
			throw new NotImplementedException();
		}

		public void SetStrategy(DeflateStrategy strategy)
		{
			throw new NotImplementedException();
		}

		public int Deflate(byte[] output)
		{
			throw new NotImplementedException();
		}

		public int Deflate(byte[] output, int offset, int length)
		{
			throw new NotImplementedException();
		}

		public void SetDictionary(byte[] dictionary)
		{
			throw new NotImplementedException();
		}

		public void SetDictionary(byte[] dictionary, int index, int count)
		{
			throw new NotImplementedException();
		}
	}
}

namespace ICSharpCode.SharpZipLib.Zip.Compression.Streams
{
	using ICSharpCode.SharpZipLib.Zip.Compression;

	public class DeflaterOutputStream : Stream
	{
		protected Deflater deflater_;
		protected Stream baseOutputStream_;
		protected byte[] AESAuthCode;
		bool isStreamOwner = true;
		bool isClosed;
		string password;

		public DeflaterOutputStream(Stream baseOutputStream)
			: this(baseOutputStream, new Deflater(), 512)
		{
		}

		public DeflaterOutputStream(Stream baseOutputStream, Deflater deflater)
			: this(baseOutputStream, deflater, 512)
		{
		}

		public DeflaterOutputStream(Stream baseOutputStream, Deflater deflater, int bufferSize)
		{
			if (baseOutputStream == null)
				throw new ArgumentNullException("baseOutputStream");
			if (deflater == null)
				throw new ArgumentNullException("deflater");
			if (bufferSize < 512)
				throw new ArgumentOutOfRangeException("bufferSize");
			baseOutputStream_ = baseOutputStream;
			deflater_ = deflater;
		}

		public virtual void Finish()
		{
			throw new NotImplementedException();
		}

		public bool IsStreamOwner
		{
			get { return isStreamOwner; }
			set { isStreamOwner = value; }
		}

		public bool CanPatchEntries
		{
			get { return baseOutputStream_.CanSeek; }
		}

		public string Password
		{
			get { return password; }
			set { password = (value != null && value.Length == 0) ? null : value; }
		}

		protected void EncryptBlock(byte[] buffer, int offset, int length)
		{
			throw new NotImplementedException();
		}

		protected void InitializePassword(string password)
		{
			throw new NotImplementedException();
		}

		protected void InitializeAESPassword(ZipEntry entry, string rawPassword, out byte[] salt, out byte[] pwdVerifier)
		{
			throw new NotImplementedException();
		}

		protected void Deflate()
		{
			throw new NotImplementedException();
		}

		public override bool CanRead { get { return false; } }
		public override bool CanSeek { get { return false; } }
		public override bool CanWrite { get { return true; } }
		public override long Length { get { throw new NotSupportedException(); } }
		public override long Position
		{
			get { throw new NotSupportedException(); }
			set { throw new NotSupportedException(); }
		}

		public override void Flush()
		{
			throw new NotImplementedException();
		}

		public override void Close()
		{
			if (!isClosed)
			{
				isClosed = true;
				try
				{
					Finish();
				}
				finally
				{
					if (isStreamOwner)
						baseOutputStream_.Close();
				}
			}
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		public override void WriteByte(byte value)
		{
			throw new NotImplementedException();
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}
	}
}

#if false
namespace ICSharpCode.SharpZipLib.GZip
{
	public class GZipOutputStream : Stream
	{
		public GZipOutputStream(Stream baseOutputStream)
			: this(baseOutputStream, 4096)
		{
		}

		public GZipOutputStream(Stream baseOutputStream, int size)
		{
			if (baseOutputStream == null)
				throw new ArgumentNullException("baseOutputStream");
			if (size < 512)
				throw new ArgumentOutOfRangeException("size");
		}

		public void SetLevel(int level)
		{
			throw new NotImplementedException();
		}

		public void Finish()
		{
			throw new NotImplementedException();
		}

		public override bool CanRead { get { return false; } }
		public override bool CanSeek { get { return false; } }
		public override bool CanWrite { get { return true; } }
		public override long Length { get { throw new NotSupportedException(); } }
		public override long Position
		{
			get { throw new NotSupportedException(); }
			set { throw new NotSupportedException(); }
		}
		public override void Flush() { throw new NotImplementedException(); }
		public override int Read(byte[] buffer, int offset, int count) { throw new NotSupportedException(); }
		public override long Seek(long offset, SeekOrigin origin) { throw new NotSupportedException(); }
		public override void SetLength(long value) { throw new NotSupportedException(); }
		public override void Write(byte[] buffer, int offset, int count) { throw new NotImplementedException(); }
	}
}
#endif
