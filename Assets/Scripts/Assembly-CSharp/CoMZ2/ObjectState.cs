namespace CoMZ2
{
	public abstract class ObjectState
	{
		// 0x109f34
		public virtual void DoStateLogic(float deltaTime)
		{
		}

		// 0x109f64
		public virtual void OnEnterState()
		{
		}

		// 0x109f90
		public virtual void OnExitState()
		{
		}
	}
}
