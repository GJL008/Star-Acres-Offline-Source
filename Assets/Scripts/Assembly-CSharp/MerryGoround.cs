using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MerryGoround : DecopartsManager
{
	public class RoutineParam
	{
		public MerryGoroundHorse horse;
	}

	[Serializable]
	public class RotateDef
	{
		public float angle;

		public int spriteIndex;

		public bool turn;

		public Character.DIRECTION charaDirection;

		public CharaAnime charaAnime;

		public Vector3 charaOffset;
	}

	[SerializeField]
	public Vector3 situpOffset;

	[SerializeField]
	public Vector3[] exitPoints;

	[SerializeField]
	private float[] foundationPointAngle;

	private Vector3[] foundationPointOffset;

	[SerializeField]
	public Vector3[] foundationEntryPoints;

	[SerializeField]
	private Vector3 foundationCheckPoint;

	private QueueSystem queue;

	private MerryGoroundHorse[] horses;

	private bool acceptable;

	[SerializeField]
	public Vector3 rotateCenter = Vector3.zero;

	public float angularForce = 3f;

	public float maxAngularVelocity = 50f;

	[SerializeField]
	private float minRotateTime = 30f;

	[SerializeField]
	private float maxRotateTime = 50f;

	[HideInInspector]
	public float Angle;

	private Quaternion eyeRotate = Quaternion.Euler(-30f, 0f, 0f);

	private Quaternion rotateTransform = Quaternion.identity;

	private List<CharacterState_Decoparts_MerryGoround> charas = new List<CharacterState_Decoparts_MerryGoround>();

	private long acceptLimit;

	[SerializeField]
	private int maxAcceptCharas = 3;

	[SerializeField]
	public Vector3 housePositionScale = new Vector3(1f, 1f, 0.25f);

	[SerializeField]
	public float houseMoveRadius = 2f;

	[SerializeField]
	private RotateDef[] rotateDefs;

	public float VelocityPersent { get; private set; }

	public override Vector3[] GetEntryPoints()
	{
		return queue.GetEntryPoints();
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return queue.IsBusyByEntryPoint(entryPointIndex);
	}

	public override bool UsedQueueSystem()
	{
		return true;
	}

	protected override Param IsUsable(Character chara)
	{
		return queue.IsUsable(chara);
	}

	public override bool AcceptableFromQueue()
	{
		return acceptable && charas.Count < maxAcceptCharas;
	}

	public override bool IsBusy()
	{
		return false;
	}

	public override bool IsAllBusy()
	{
		return false;
	}

	public override bool IsPlayingAnimation()
	{
		return false;
	}

	public override bool IsAnimationEnable()
	{
		return charas.Count == 0;
	}

	protected override void Awake()
	{
		base.Awake();
		queue = GetComponent<QueueSystem>();
		horses = GetComponentsInChildren<MerryGoroundHorse>();
		_SetFoundationPointOffset();
	}

	private void _SetFoundationPointOffset()
	{
		foundationPointOffset = foundationPointAngle.Select((float angle) =>
		{
			float f = (0f - angle) * ((float)Math.PI / 180f);
			return new Vector3(Mathf.Cos(f) * houseMoveRadius, 0f, Mathf.Sin(f) * houseMoveRadius);
		}).ToArray();
	}

	private void Start()
	{
		StartCoroutine(Routine());
	}

	public RoutineParam Assign(CharacterState_Decoparts_MerryGoround chara)
	{
		if (charas.Count >= maxAcceptCharas)
		{
			return null;
		}
		RoutineParam routineParam = new RoutineParam();
		routineParam.horse = _GetFreeHorse();
		charas.Add(chara);
		acceptLimit = GameController.GetAfterTime(7f);
		return routineParam;
	}

	private MerryGoroundHorse _GetFreeHorse()
	{
		MerryGoroundHorse merryGoroundHorse = null;
		Vector3 vector = RevisionTurn(foundationCheckPoint);
		float num = float.MaxValue;
		for (int i = 0; i < horses.Length; i++)
		{
			MerryGoroundHorse horse = horses[i];
			if (!charas.Any((CharacterState_Decoparts_MerryGoround chara) => chara.GetHorse() == horse))
			{
				float sqrMagnitude = (horse.transform.localPosition - vector).sqrMagnitude;
				if (!(sqrMagnitude >= num))
				{
					num = sqrMagnitude;
					merryGoroundHorse = horse;
				}
			}
		}
		if (merryGoroundHorse == null)
		{
			Debug.Break();
		}
		return merryGoroundHorse;
	}

	public void Release(CharacterState_Decoparts_MerryGoround state)
	{
		charas.Remove(state);
	}

	private void _SetAngle(float angle)
	{
		Angle = angle % 360f;
		rotateTransform = eyeRotate * Quaternion.AngleAxis(Angle, Vector3.up);
		MerryGoroundHorse[] array = horses;
		foreach (MerryGoroundHorse merryGoroundHorse in array)
		{
			merryGoroundHorse.UpdateTransform();
		}
	}

	protected override void Update()
	{
		base.Update();
		_SetAngle(Angle);
		if (objManager != null && !objManager.IsFixed())
		{
			StopBGM();
		}
	}

	protected IEnumerator Routine()
	{
		_SetAngle(0f);
		VelocityPersent = 0f;
		while (true)
		{
			acceptable = true;
			while ((charas.Count <= 0 || GameController.GetDiffTime(acceptLimit) <= 0) && charas.Count != maxAcceptCharas)
			{
				yield return null;
			}
			acceptable = false;
			while (!charas.All((CharacterState_Decoparts_MerryGoround characterState_Decoparts_MerryGoround) => characterState_Decoparts_MerryGoround.DoesGetOn))
			{
				yield return null;
			}
			float angularVelocity = 0f;
			float rotateTime = UnityEngine.Random.Range(minRotateTime, maxRotateTime);
			Working = true;
			PlayBGM();
			while (rotateTime > 0f && charas.Count > 0)
			{
				float dt = Time.deltaTime;
				if (angularVelocity < maxAngularVelocity)
				{
					angularVelocity = Mathf.Min(angularVelocity + angularForce * dt, maxAngularVelocity);
				}
				VelocityPersent = angularVelocity / maxAngularVelocity;
				Angle += angularVelocity * dt;
				rotateTime -= dt;
				yield return null;
			}
			Working = false;
			while (angularVelocity > 0f)
			{
				float dt2 = Time.deltaTime;
				angularVelocity = Mathf.Max(0f, angularVelocity - angularForce * dt2);
				VelocityPersent = angularVelocity / maxAngularVelocity;
				Angle += angularVelocity * dt2;
				yield return null;
			}
			StopBGM();
			foreach (CharacterState_Decoparts_MerryGoround chara in charas)
			{
				chara.GetOff();
			}
			while (charas.Count > 0)
			{
				yield return null;
			}
		}
	}

	public Vector3 GetHorsePosition(MerryGoroundHorse horse)
	{
		return _GetHorsePosition(horse.PositionOffset);
	}

	public Vector3 _GetHorsePosition(Vector3 p)
	{
		p = rotateTransform * p;
		return RevisionTurn(Vector3.Scale(p, housePositionScale) + rotateCenter);
	}

	public RotateDef GetRotateDef(float angle)
	{
		RotateDef result = rotateDefs[0];
		angle %= 360f;
		if (angle <= rotateDefs[0].angle)
		{
			result = rotateDefs[0];
		}
		else if (rotateDefs[rotateDefs.Length - 1].angle <= angle)
		{
			result = rotateDefs[rotateDefs.Length - 1];
		}
		else
		{
			for (int i = 1; i < rotateDefs.Length; i++)
			{
				float angle2 = rotateDefs[i - 1].angle;
				float angle3 = rotateDefs[i].angle;
				if (!(angle < angle2) && !(angle3 < angle))
				{
					result = ((!(angle2 + angle3 < angle + angle)) ? rotateDefs[i - 1] : rotateDefs[i]);
					break;
				}
			}
		}
		return result;
	}

	public MovePath GetGetOnPath(MerryGoroundHorse targetHorse)
	{
		List<MovePath.Point> list = new List<MovePath.Point>();
		Vector3 nearPoint = Util.GetNearPoint(foundationCheckPoint, foundationPointOffset.Select((Vector3 offset) => Vector3.Scale(rotateTransform * offset + rotateCenter, housePositionScale)).ToArray());
		int nearPointIndex = Util.GetNearPointIndex(nearPoint, foundationEntryPoints);
		for (int num = 0; num <= nearPointIndex; num++)
		{
			Vector3 p = TransformPoint(foundationEntryPoints[num]);
			list.Add(new MovePath.Point(p, MovePath.Type.Running));
		}
		list.Add(new MovePath.Point(TransformPoint(nearPoint), MovePath.Type.Jump));
		list.Add(new MovePath.Point(base.transform.localPosition + _GetHorsePosition(targetHorse.PositionOffset * 0.5f), MovePath.Type.Running));
		MovePath movePath = new MovePath();
		movePath.points = list.ToArray();
		return movePath;
	}
}
