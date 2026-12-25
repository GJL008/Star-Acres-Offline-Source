using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Pier : MonoBehaviour
{
	[Serializable]
	public class Route
	{
		public Vector3[] Points;
	}

	public class Position : EqualityComparer<Position>
	{
		public Pier Pier;

		public int Index;

		public int EntryGrid;

		public Vector3[] Routes;

		public override int GetHashCode(Position position)
		{
			return position.Pier.GetHashCode() ^ position.Index.GetHashCode();
		}

		public override bool Equals(Position p0, Position p1)
		{
			return p0.Pier == p1.Pier && p0.Index == p1.Index;
		}
	}

	[SerializeField]
	public int EntryGrid;

	[SerializeField]
	public Route[] Routes;

	[SerializeField]
	public FishingCircle2 Circle;

	[SerializeField]
	private FishManager fishManager;

	public Material[] m_usedMaterial;

	private int UsedPointMask;

	private int AllUsedMask;

	private Dictionary<Position, Character> position2character = new Dictionary<Position, Character>();

	[SerializeField]
	private GameObject linePrefab;

	private Dictionary<Position, FishingLine> lineTable = new Dictionary<Position, FishingLine>();

	[SerializeField]
	private GameObject rodPrefab;

	private Dictionary<Position, FishingRod> rodTable = new Dictionary<Position, FishingRod>();

	[SerializeField]
	private GameObject bikkuriPrefab;

	[SerializeField]
	private Vector3 bikkuriOffset;

	private Dictionary<Position, Bikkuri> bikkuriTable = new Dictionary<Position, Bikkuri>();

	private void Awake()
	{
		AllUsedMask = (1 << Routes.Length) - 1;
	}

	private void Start()
	{
		Circle.pier = this;
	}

	public int AcquirePoint()
	{
		int usedPointMask = UsedPointMask;
		int num = Routes.Length;
		int num2 = 0;
		int num3 = 1;
		while (num2 < num && (usedPointMask & num3) != 0)
		{
			num2++;
			num3 += num3;
		}
		UsedPointMask |= num3;
		return num2;
	}

	public void ReleasePoint(Position position)
	{
		int index = position.Index;
		UsedPointMask ^= 1 << index;
	}

	public void CatAssign()
	{
		base.transform.Find("TutorialGameArrowParent").gameObject.SetActive(false);
		if (PlayerController.GetFreeCatCount() > 0)
		{
			if (UsedPointMask != AllUsedMask)
			{
				int num = AcquirePoint();
				Position position = new Position();
				position.Pier = this;
				position.Index = num;
				position.EntryGrid = EntryGrid;
				Vector3 basePosition = base.transform.localPosition;
				position.Routes = Array.ConvertAll(Routes[num].Points, (Vector3 p) => p + basePosition);
			}
		}
		else
		{
			UIController.OpenCatEmptyDialog();
		}
	}

	public void FishingStart(Vector3 touchPositionOnScreen)
	{
		if (position2character.Count > 0)
		{
			Position key = position2character.Keys.First();
			Character character = position2character[key];
			if (character.GetStateClass<CharacterState_Fishing>().IsWaiting())
			{
				Vector3 vector = GameCamera.Get().ScreenToWorldPoint(touchPositionOnScreen);
				Circle.SetFishingPosition(new Vector3(vector.x, vector.y, Circle.transform.position.z));
				Circle.fishingCollider.SetActive(true);
			}
			character.GetStateClass<CharacterState_Fishing>().StartFishing();
		}
	}

	public void NotifyPreStartFishingFromCat(Character character, Position position)
	{
		_ActiveFishingRod(character, position);
		base.transform.Find("FishingArea").GetComponent<Animation>().Stop("FishingAreaAnimation");
		base.transform.Find("FishingArea").GetComponent<exSprite>().color = new Color(1f, 1f, 1f, 0f);
	}

	public void NotifyArrival(Position position, Character character)
	{
		position2character.Add(position, character);
		base.transform.Find("FishingArea").GetComponent<Animation>()["FishingAreaAnimation"].time = 0f;
		base.transform.Find("FishingArea").GetComponent<Animation>().Play("FishingAreaAnimation");
	}

	public void NotifyStartFishingFromCat(Character character, Position position)
	{
		_ActiveFishingLine(character, position);
		_LoadTexture();
		Circle.transform.parent.gameObject.SetActive(true);
		FishingController.sInstance.SetDefaultUIView(false);
		Circle.SetStartCircle(character);
	}

	public void NotifyEndFishingFromCat(Character character, Position position)
	{
		_InactiveFishingLine(position);
		_InactiveFishingRod(position);
		if (FishingController.m_TargetFish != null)
		{
			FishingController.m_TargetFish.Hide();
		}
		position2character.Remove(position);
		_UnloadTexture();
		Circle.transform.Find("StartCircle").gameObject.SetActive(false);
		GameCamera.StopTracking();
		FishingController.sInstance.SetDefaultUIView(true);
	}

	public void SetTargetFish(GameObject obj)
	{
		if (!(obj == null))
		{
			Position key = lineTable.Keys.First();
			FishingLine fishingLine = lineTable[key];
			fishingLine.SetEndPoint(obj.transform, Vector3.zero);
			fishingLine.Mode = FishingLine.MODE.Tight;
			Character character = position2character[key];
			obj.GetComponent<FishFightMover>().character = character;
			obj.GetComponent<Fish>().Cat = character;
			CharacterState_Fishing stateClass = character.GetStateClass<CharacterState_Fishing>();
			stateClass.StartFight();
		}
	}

	public void HitTargetFish(GameObject obj)
	{
	}

	private void _ActiveFishingLine(Character chara, Position position)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(linePrefab);
		FishingLine component = gameObject.GetComponent<FishingLine>();
		lineTable.Add(position, component);
		component.SetBeginPoint(rodTable[position].GetTopPointTransform(), Vector3.zero);
		component.SetEndPoint(Circle.transform, Vector3.zero);
		component.Mode = FishingLine.MODE.Tight;
		component.Setup(chara);
		rodTable[position].Line = component;
	}

	private void _InactiveFishingLine(Position position)
	{
		UnityEngine.Object.Destroy(lineTable[position].gameObject);
		lineTable.Remove(position);
	}

	private void _ActiveFishingRod(Character chara, Position position)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(rodPrefab);
		FishingRod component = gameObject.GetComponent<FishingRod>();
		rodTable.Add(position, component);
		component.Setup(chara);
		chara.GetStateClass<CharacterState_Fishing>().Rod = component;
	}

	private void _InactiveFishingRod(Position position)
	{
		UnityEngine.Object.Destroy(rodTable[position].gameObject);
		rodTable.Remove(position);
	}

	private void _ActiveBikkuri(Position position)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(bikkuriPrefab);
		gameObject.transform.parent = base.transform;
		Vector3[] points = Routes[position.Index].Points;
		gameObject.transform.position = base.transform.position + points[points.Length - 1] + bikkuriOffset;
		Bikkuri component = gameObject.GetComponent<Bikkuri>();
		bikkuriTable.Add(position, component);
		component.Open(_TapBikkuri, position);
	}

	private void _TapBikkuri(object param)
	{
		Position position = (Position)param;
		Debug.Log("Bikkuri " + position.Index);
	}

	private void _InactiveBikkuri(Position position)
	{
		Bikkuri bikkuri = bikkuriTable[position];
		bikkuriTable.Remove(position);
		bikkuri.Close();
	}

	protected void _LoadTexture()
	{
		Material[] usedMaterial = m_usedMaterial;
		foreach (Material material in usedMaterial)
		{
			TextureManager.Retain(material);
		}
	}

	protected void _UnloadTexture()
	{
		Material[] usedMaterial = m_usedMaterial;
		foreach (Material material in usedMaterial)
		{
			TextureManager.Release(material);
		}
	}
}
