using System.Collections.Generic;
using UnityEngine;

public class DeptFerrisGondola : MonoBehaviour
{
	public class Seat
	{
		public Vector3 offset;

		public int index;

		public bool front;

		public bool left;
	}

	private List<CharacterState_Decoparts_DeptFerris> charas = new List<CharacterState_Decoparts_DeptFerris>();

	private DeptFerris deptFerris;

	[SerializeField]
	private float angle;

	private int useSeat;

	private bool enableGetOff;

	[SerializeField]
	private int getOffLaps = 1;

	private int laps;

	private bool beforeGetOff;

	public bool OnChara
	{
		get
		{
			return charas.Count > 0;
		}
	}

	public float Angle
	{
		get
		{
			return angle;
		}
		set
		{
			angle = value % 360f;
		}
	}

	public bool ExistGladChara { get; private set; }

	private void Awake()
	{
		deptFerris = base.transform.parent.GetComponent<DeptFerris>();
	}

	public void SetSpriteScale(Vector2 scale)
	{
		exSprite[] componentsInChildren = GetComponentsInChildren<exSprite>(true);
		foreach (exSprite exSprite2 in componentsInChildren)
		{
			exSprite2.scale = scale;
		}
	}

	public Seat AcquireSeat()
	{
		Vector3[] pointsOnGondora = deptFerris.pointsOnGondora;
		int[] array = new int[pointsOnGondora.Length];
		int num = 0;
		for (int i = 0; i < pointsOnGondora.Length; i++)
		{
			if ((useSeat & (1 << i)) == 0)
			{
				array[num++] = i;
			}
		}
		if (num <= 0)
		{
			return null;
		}
		int num2 = array[Random.Range(0, num)];
		useSeat |= 1 << num2;
		num2 = 0;
		Seat seat = new Seat();
		seat.offset = deptFerris.RevisionTurn(pointsOnGondora[num2]);
		seat.index = num2;
		seat.front = Character.IsFront(deptFerris.sitDirection[num2]);
		seat.left = Character.IsLeft(deptFerris.sitDirection[num2]) ^ deptFerris.IsTurned();
		return seat;
	}

	public void ReleaseSeat(Seat seat)
	{
		useSeat &= ~(1 << seat.index);
	}

	public void GetOn(CharacterState_Decoparts_DeptFerris chara)
	{
		laps = 0;
		charas.Add(chara);
	}

	public void GetOff(CharacterState_Decoparts_DeptFerris chara, Seat seat)
	{
		if (charas.Remove(chara) && seat != null)
		{
			ReleaseSeat(seat);
		}
	}

	private void Update()
	{
		bool flag = deptFerris.EnabledGetOff(this);
		if (flag && !beforeGetOff)
		{
			laps++;
		}
		beforeGetOff = flag;
		enableGetOff = flag && laps >= getOffLaps;
		bool flag2 = false;
		foreach (CharacterState_Decoparts_DeptFerris chara in charas)
		{
			flag2 |= chara.IsGlad;
			if (flag2)
			{
				break;
			}
		}
		ExistGladChara = flag2;
	}

	public bool EnabledGetOff()
	{
		return enableGetOff;
	}

	public void SetGetOffLaps(int getOfflaps)
	{
		getOffLaps = Mathf.Max(1, getOfflaps);
	}

	public bool IsEmpty()
	{
		return charas.Count == 0;
	}
}
