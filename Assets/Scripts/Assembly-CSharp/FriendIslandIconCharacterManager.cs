using UnityEngine;

public class FriendIslandIconCharacterManager : MonoBehaviour
{
	[SerializeField]
	private GameObject nyankoPrefab;

	[SerializeField]
	private int CatCount;

	[SerializeField]
	public Vector3[] MovePoint;

	[SerializeField]
	private Vector3 MovePointOffset;

	[SerializeField]
	private Vector3 CatScale = Vector3.one;

	private Character[] characters;

	private void Start()
	{
		for (int i = 0; i < MovePoint.Length; i++)
		{
			MovePoint[i] += MovePointOffset;
		}
		characters = new Character[CatCount];
		for (int j = 0; j < CatCount; j++)
		{
			GameObject gameObject = Object.Instantiate(nyankoPrefab);
			Character component = gameObject.GetComponent<Character>();
			CharacterState_IslandIcon.RoutineParam routineParam = new CharacterState_IslandIcon.RoutineParam();
			routineParam.MovePoint = MovePoint;
			routineParam.BeginPointIndex = Random.Range(0, MovePoint.Length);
			component.transform.parent = base.transform;
			component.transform.localScale = Vector3.Scale(new Vector3(0.3f, 0.3f, 1f), CatScale);
			component.transform.localPosition = Vector3.zero;
			component.WalkSpeed *= CatScale.x;
			component.RunningSpeed *= CatScale.x;
			component.SetStartState(CharacterState.IslandIcon, routineParam);
			characters[j] = component;
		}
	}

	private void _SetActive(bool enable)
	{
		if (characters == null)
		{
			return;
		}
		Character[] array = characters;
		foreach (Character character in array)
		{
			if (enable)
			{
				character.Restart();
			}
			else
			{
				character.Stop();
			}
		}
	}

	private void OnEnable()
	{
		_SetActive(true);
	}

	private void OnDisable()
	{
		_SetActive(false);
	}
}
