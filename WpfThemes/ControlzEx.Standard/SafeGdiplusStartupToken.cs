using System;
using System.Runtime.ConstrainedExecution;
using Microsoft.Win32.SafeHandles;

namespace ControlzEx.Standard
{
	internal sealed class SafeGdiplusStartupToken : SafeHandleZeroOrMinusOneIsInvalid
	{
		private SafeGdiplusStartupToken(IntPtr ptr)
			: base(true)
		{
			handle = ptr;
		}

		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		protected override bool ReleaseHandle()
		{
			Status status = NativeMethods.GdiplusShutdown(handle);
			return status == Status.Ok;
		}

		public static SafeGdiplusStartupToken Startup()
		{
			IntPtr token;
			StartupOutput output;
			if (NativeMethods.GdiplusStartup(out token, new StartupInput(), out output) == Status.Ok)
			{
				return new SafeGdiplusStartupToken(token);
			}
			throw new Exception("Unable to initialize GDI+");
		}
	}
}
