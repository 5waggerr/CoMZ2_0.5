public abstract class ObjectState
{
	public abstract void DoStateLogic(float deltaTime);

	public abstract void OnEnterState();

	public abstract void OnExitState();
}
