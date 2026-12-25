using System.Collections;

public class TapReactionContext
{
	public delegate IEnumerator RoutineDelegate();

	public delegate void ImmediateTapReactionDelegate();

	public readonly ImmediateTapReactionDelegate ImmediateTapReaction;

	public readonly RoutineDelegate Routine;

	private TapReactionContext(ImmediateTapReactionDelegate immediate)
	{
		ImmediateTapReaction = immediate;
	}

	private TapReactionContext(RoutineDelegate routine)
	{
		Routine = routine;
	}

	public static TapReactionContext CreateImmediate(ImmediateTapReactionDelegate immediate)
	{
		return new TapReactionContext(immediate);
	}

	public static TapReactionContext CreateRoutine(RoutineDelegate routine)
	{
		return new TapReactionContext(routine);
	}
}
