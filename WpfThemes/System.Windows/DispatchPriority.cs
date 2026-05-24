namespace System.Windows
{
	internal enum DispatchPriority
	{
		Invalid = -1,
		Inactive,
		SystemIdle,
		ApplicationIdle,
		ContextIdle,
		Background,
		Input,
		Loaded,
		Render,
		DataBind,
		Normal,
		Send
	}
}
