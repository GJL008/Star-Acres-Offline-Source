using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Castle : DecopartsManager
{
	[Serializable]
	public class Route
	{
		public string routeName;

		public Action[] actions;

		public int nextRoutes;

		public bool returnRoute;

		public bool disableHistory;

		public bool usableSingle;

		public bool isUsing;

		public int relationalRoute;

		public float charaRotate;

		[NonSerialized]
		public long lastUseTime;
	}

	[Serializable]
	public class Action
	{
		public Vector3 point;

		public ActionType type;

		public Vector3 paramPoint;

		public float paramFloat1;

		public float paramFloat2;

		public float randomPosition;

		public GimikType gimik;
	}

	public enum ActionType
	{
		Walk = 1,
		Run = 2,
		Jump = 4,
		LookAround = 8,
		LookAt = 0x10,
		OpenDoor = 0x20,
		CloseDoor = 0x40,
		Wait = 0x80,
		Escape = 0x100,
		Sleep = 0x200,
		Sit = 0x400,
		Pose = 0x800,
		Slide = 0x1000
	}

	public enum GimikType
	{
		None = 0,
		Cat = 1,
		Pumpkin = 2
	}

	public class RoutineParam
	{
		public Vector3 entryPoint;

		public int index;
	}

	[SerializeField]
	public Vector3 entryPoint;

	[SerializeField]
	public Vector3 relayPoint;

	[SerializeField]
	public int relayRouteMask;

	[SerializeField]
	public Route[] routes;

	[SerializeField]
	public GameObject[] TapParticle;

	[SerializeField]
	public Transform[] TapParticlePosition;

	[SerializeField]
	public int exitParsent = 20;

	[SerializeField]
	public Vector3 sitdownOffset;

	private List<bool> isUsingIndex = new List<bool>();

	public Vector3 baseOffset = new Vector3(0f, 0f, 0.012f);

	[SerializeField]
	private GameObject[] openDoorObjects;

	[SerializeField]
	private GameObject[] openDoorParticle;

	[SerializeField]
	private GameObject[] closeDoorObjects;

	private int doorCount;

	[SerializeField]
	private GameObject[] gimikObject;

	[SerializeField]
	private AnimationClip[] astonishAnime;

	[SerializeField]
	private AnimationClip[] defaultAnime;

	[SerializeField]
	private float minAutoGimikAnimeInterval = 3f;

	[SerializeField]
	private float maxAutoGimikAnimeInterval = 8f;

	private float autoGimikAnimeInterval;

	[SerializeField]
	private int capacity = 4;

	private int catCount;

	public override Vector3[] GetEntryPoints()
	{
		return new Vector3[1] { RevisionTurn(entryPoint) };
	}

	public override bool IsBusy()
	{
		return catCount != 0;
	}

	public override bool IsAllBusy()
	{
		return capacity <= catCount;
	}

	public override bool IsPlayingAnimation()
	{
		return false;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return false;
	}

	public override bool IsAnimationEnable()
	{
		return catCount == 0;
	}

	public void SetResetIsUsingIndex()
	{
		isUsingIndex.Clear();
	}

	public void SetNotUsingIndex(int index)
	{
		if (index < isUsingIndex.Count)
		{
			isUsingIndex[index] = false;
		}
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		Vector3 localPosition = chara.transform.localPosition;
		Vector3 vector = TransformPoint(entryPoint);
		if ((vector - localPosition).sqrMagnitude > 0.2f)
		{
			return null;
		}
		int num = -1;
		int count = isUsingIndex.Count;
		for (int i = 0; i < count; i++)
		{
			if (!isUsingIndex[i])
			{
				isUsingIndex[i] = true;
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			isUsingIndex.Add(true);
			num = isUsingIndex.Count - 1;
		}
		RoutineParam routineParam = new RoutineParam();
		routineParam.entryPoint = vector;
		routineParam.index = num;
		return CreateParam(CharacterState.Decoparts_Castle, routineParam);
	}

	private void Start()
	{
		_ResetDoorState();
	}

	protected override void Update()
	{
		base.Update();
		if (!objManager.IsFixed())
		{
			_ResetDoorState();
		}
		else
		{
			_UpdateGimik();
		}
	}

	public override void TapAction()
	{
		EffectStart();
	}

	public void EffectStart()
	{
		if (TapParticle.Length <= 0)
		{
			return;
		}
		GameObject[] tapParticle = TapParticle;
		foreach (GameObject gameObject in tapParticle)
		{
			if (!(gameObject != null))
			{
				continue;
			}
			if (!IsTurned())
			{
				if (gameObject.name == "TapParticle2_L")
				{
					GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
					gameObject2.transform.parent = base.transform;
					gameObject2.transform.localPosition = new Vector3(0f, 3.5f, 1f);
				}
				else if (gameObject.name == "TapParticle2_R")
				{
					GameObject gameObject3 = UnityEngine.Object.Instantiate(gameObject);
					gameObject3.transform.parent = base.transform;
					gameObject3.transform.localPosition = new Vector3(0f, 3.5f, -1f);
				}
			}
			else if (gameObject.name == "TapParticle2_L___turn")
			{
				GameObject gameObject4 = UnityEngine.Object.Instantiate(gameObject);
				gameObject4.transform.parent = base.transform;
				gameObject4.transform.localPosition = new Vector3(0f, 3.5f, 1f);
			}
			else if (gameObject.name == "TapParticle2_R___turn")
			{
				GameObject gameObject5 = UnityEngine.Object.Instantiate(gameObject);
				gameObject5.transform.parent = base.transform;
				gameObject5.transform.localPosition = new Vector3(0f, 3.5f, -1f);
			}
		}
		GameObject[] tapParticle2 = TapParticle;
		foreach (GameObject gameObject6 in tapParticle2)
		{
			LegacyParticleEmitter component = gameObject6.GetComponent<LegacyParticleEmitter>();
			if (component != null)
			{
				component.emit = true;
				StartCoroutine(ParticleWait(component));
			}
		}
	}

	private IEnumerator ParticleWait(LegacyParticleEmitter particle)
	{
		yield return new WaitForSeconds(3f);
		particle.emit = false;
	}

	private void _SetDoorObjects(bool open)
	{
		GameObject[] array = openDoorObjects;
		foreach (GameObject gameObject in array)
		{
			gameObject.SetActive(open);
		}
		GameObject[] array2 = closeDoorObjects;
		foreach (GameObject gameObject2 in array2)
		{
			gameObject2.SetActive(!open);
		}
	}

	private void _ResetDoorState()
	{
		doorCount = 0;
		_SetDoorObjects(false);
	}

	public void OpenDoor()
	{
		if (doorCount++ != 0)
		{
			return;
		}
		_SetDoorObjects(true);
		if (openDoorParticle.Length <= 0)
		{
			return;
		}
		GameObject[] array = openDoorParticle;
		foreach (GameObject gameObject in array)
		{
			if (!(gameObject != null))
			{
				continue;
			}
			if (!IsTurned())
			{
				if (gameObject.name == "OpenDoorParticle")
				{
					GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
					gameObject2.SetParent(base.transform);
					gameObject2.transform.localPosition = new Vector3(-3f, 3.5f, -0.1f);
				}
			}
			else if (gameObject.name == "OpenDoorParticle___turn")
			{
				GameObject gameObject3 = UnityEngine.Object.Instantiate(gameObject);
				gameObject3.SetParent(base.transform);
				gameObject3.transform.localPosition = new Vector3(3f, 3.5f, -0.1f);
			}
		}
	}

	public void CloseDoor()
	{
		if (--doorCount == 0)
		{
			_SetDoorObjects(false);
		}
	}

	public void PlayGimik(GimikType type)
	{
		int num = (int)(type - 1);
		gimikObject[num].GetComponent<Animation>().Play(astonishAnime[num].name);
	}

	private void _UpdateGimik()
	{
		autoGimikAnimeInterval -= Time.deltaTime;
		if (autoGimikAnimeInterval > 0f)
		{
			return;
		}
		autoGimikAnimeInterval = UnityEngine.Random.Range(minAutoGimikAnimeInterval, maxAutoGimikAnimeInterval);
		if (gimikObject.Length > 0)
		{
			int num = UnityEngine.Random.Range(0, gimikObject.Length);
			Animation component = gimikObject[num].GetComponent<Animation>();
			if (component != null && !component.isPlaying)
			{
				component.Play(defaultAnime[num].name);
			}
		}
	}

	public void Assign()
	{
		catCount++;
	}

	public void Release()
	{
		catCount--;
	}

	public void ResetUsingFlag()
	{
		Route[] array = routes;
		foreach (Route route in array)
		{
			route.isUsing = false;
		}
	}
}
