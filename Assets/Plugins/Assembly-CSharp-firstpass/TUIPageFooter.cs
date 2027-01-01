public abstract class TUIPageFooter : TUIControl
{
	public TUIPageFrame frame;

	protected abstract void HandlePageFrameChange(TUIPageFrame pageFrame);

	// 0x1a0c4
	protected virtual void ConcernFrame(TUIPageFrame frame)
	{
		if (null != this.frame)
		{
			this.frame.RemoveHandler(HandlePageFrameChange);
		}
		this.frame = frame;
		if (null != frame)
		{
			this.frame.AddHandler(HandlePageFrameChange);
		}
	}

	// 0x1a1dc
	protected virtual void Awake()
	{
		ConcernFrame(frame);
	}
}
