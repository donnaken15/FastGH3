// FastGH3 stand-in for the DotNetZip Zlib sources.
// Unzip reads deflated entries through DeflateStream in Decompress mode.
// Compression entry points throw NotImplementedException.

using System;
using System.IO;

namespace Ionic.Zlib
{
	public enum CompressionLevel
	{
		None = 0,
		Level0 = 0,
		BestSpeed = 1,
		Level1 = 1,
		Level2 = 2,
		Level3 = 3,
		Level4 = 4,
		Level5 = 5,
		Default = 6,
		Level6 = 6,
		Level7 = 7,
		Level8 = 8,
		BestCompression = 9,
		Level9 = 9,
	}

	public enum CompressionStrategy
	{
		Default = 0,
		Filtered = 1,
		HuffmanOnly = 2,
	}

	public enum CompressionMode
	{
		Compress = 0,
		Decompress = 1,
	}

	public class ZlibException : Exception
	{
		public ZlibException()
		{
		}

		public ZlibException(string message)
			: base(message)
		{
		}
	}

	public class DeflateStream : Stream
	{
		Stream inner;
		OneByteRead feed;
		System.IO.Compression.DeflateStream raw;
		bool leaveOpen;
		bool disposed;

		public DeflateStream(Stream stream, CompressionMode mode)
			: this(stream, mode, CompressionLevel.Default, false)
		{
		}

		public DeflateStream(Stream stream, CompressionMode mode, CompressionLevel level)
			: this(stream, mode, level, false)
		{
		}

		public DeflateStream(Stream stream, CompressionMode mode, bool leaveOpen)
			: this(stream, mode, CompressionLevel.Default, leaveOpen)
		{
		}

		public DeflateStream(Stream stream, CompressionMode mode, CompressionLevel level, bool leaveOpen)
		{
			if (stream == null)
				throw new ArgumentNullException("stream");
			if (mode == CompressionMode.Compress)
				throw new NotImplementedException();
			if (mode != CompressionMode.Decompress)
				throw new ArgumentException("mode");
			this.leaveOpen = leaveOpen;
			inner = stream;
			feed = new OneByteRead(stream);
			// Zip method 8 is raw deflate. A 1-byte feed stops the BCL stream
			// on the member boundary so the next zip header stays put.
			raw = new System.IO.Compression.DeflateStream(
				feed,
				System.IO.Compression.CompressionMode.Decompress,
				true);
		}

		public int BufferSize { get; set; }

		public CompressionStrategy Strategy { get; set; }

		public override bool CanRead
		{
			get { return !disposed; }
		}

		public override bool CanSeek
		{
			get { return false; }
		}

		public override bool CanWrite
		{
			get { return false; }
		}

		public override long Length
		{
			get { throw new NotSupportedException(); }
		}

		public override long Position
		{
			get { throw new NotSupportedException(); }
			set { throw new NotSupportedException(); }
		}

		public override void Flush()
		{
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			if (disposed)
				throw new ObjectDisposedException("DeflateStream");
			try
			{
				return raw.Read(buffer, offset, count);
			}
			catch (InvalidDataException ex)
			{
				throw new ZlibException(ex.Message);
			}
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		protected override void Dispose(bool disposing)
		{
			if (!disposed)
			{
				if (disposing)
				{
					if (raw != null)
						raw.Dispose();
					if (feed != null)
						feed.Dispose();
					if (!leaveOpen && inner != null)
						inner.Close();
				}
				disposed = true;
			}
			base.Dispose(disposing);
		}

		sealed class OneByteRead : Stream
		{
			readonly Stream source;

			public OneByteRead(Stream source)
			{
				this.source = source;
			}

			public override bool CanRead { get { return true; } }
			public override bool CanSeek { get { return false; } }
			public override bool CanWrite { get { return false; } }
			public override long Length { get { throw new NotSupportedException(); } }
			public override long Position
			{
				get { throw new NotSupportedException(); }
				set { throw new NotSupportedException(); }
			}

			public override void Flush()
			{
			}

			public override int Read(byte[] buffer, int offset, int count)
			{
				if (count <= 0)
					return 0;
				return source.Read(buffer, offset, 1);
			}

			public override long Seek(long offset, SeekOrigin origin)
			{
				throw new NotSupportedException();
			}

			public override void SetLength(long value)
			{
				throw new NotSupportedException();
			}

			public override void Write(byte[] buffer, int offset, int count)
			{
				throw new NotSupportedException();
			}
		}
	}

	public class ParallelDeflateOutputStream : Stream
	{
		public ParallelDeflateOutputStream(Stream stream, CompressionLevel level, CompressionStrategy strategy, bool leaveOpen)
		{
			throw new NotImplementedException();
		}

		public int BufferSize { get; set; }
		public int MaxBufferPairs { get; set; }

		public void Reset(Stream stream)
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
		public override int Read(byte[] buffer, int offset, int count) { throw new NotImplementedException(); }
		public override long Seek(long offset, SeekOrigin origin) { throw new NotImplementedException(); }
		public override void SetLength(long value) { throw new NotImplementedException(); }
		public override void Write(byte[] buffer, int offset, int count) { throw new NotImplementedException(); }
	}

	public class GZipStream
	{
		public static byte[] CompressBuffer(byte[] b)
		{
			throw new NotImplementedException();
		}
	}
}
