using System.Linq;
using UnityEngine;

public class Accessory : MonoBehaviour
{
	public enum SpecificPartType
	{
		None = 0,
		LeftHand = 1,
		RightHand = 2
	}

	public AccessoryTransform baseTransform;

	public WearAccessoryInfo wearAccessoryInfo;

	public GameObject[] drawObjectTable;

	public bool asymmetry;

	public AccessoryPart part = AccessoryPart.NONE;

	public SpecificPartType specificPartType;

	private Transform selfTransfom;

	private AccessoryTransform.FrameInfo beforeFrameInfo;

	private bool beforeTurn;

	private exSprite[][] spriteTable;

	private Vector3[][] defaultLocalPosition;

	private Vector2[][] defaultScale;

	private Vector2[][] defaultOffset;

	private void _CreateSpriteInfoTable()
	{
		spriteTable = new exSprite[drawObjectTable.Length][];
		defaultLocalPosition = new Vector3[drawObjectTable.Length][];
		defaultScale = new Vector2[drawObjectTable.Length][];
		defaultOffset = new Vector2[drawObjectTable.Length][];
		for (int i = 0; i < drawObjectTable.Length; i++)
		{
			GameObject gameObject = drawObjectTable[i];
			if (!(gameObject == null))
			{
				exSprite[] componentsInChildren = gameObject.GetComponentsInChildren<exSprite>();
				spriteTable[i] = componentsInChildren;
				defaultLocalPosition[i] = componentsInChildren.Select((exSprite sprite) => sprite.transform.localPosition).ToArray();
				defaultScale[i] = componentsInChildren.Select((exSprite sprite) => sprite.scale).ToArray();
				defaultOffset[i] = componentsInChildren.Select((exSprite sprite) => sprite.offset).ToArray();
			}
		}
	}

	private void Awake()
	{
		selfTransfom = base.transform;
		beforeFrameInfo = null;
		_CreateSpriteInfoTable();
	}

	private void _SetSprite(int index, int zIndex, Vector2 shear, bool turn)
	{
		if (spriteTable == null || spriteTable.Length <= 0)
		{
			return;
		}
		if (index < 0 || spriteTable.GetLength(0) <= index)
		{
			GameObject[] array = drawObjectTable;
			foreach (GameObject gameObject in array)
			{
				gameObject.SetActive(false);
			}
			return;
		}
		Vector3 localPosition = base.transform.localPosition;
		localPosition.z = CharacterLayer.TryGetAccessoryZValue(zIndex);
		base.transform.localPosition = localPosition;
		for (int j = 0; j < drawObjectTable.Length; j++)
		{
			GameObject gameObject2 = drawObjectTable[j];
			if (gameObject2 == null)
			{
				continue;
			}
			if (j != index)
			{
				gameObject2.SetActive(false);
				continue;
			}
			gameObject2.SetActive(true);
			exSprite[] array2 = spriteTable[j];
			Vector2[] array3 = defaultOffset[j];
			Vector2[] array4 = defaultScale[j];
			Vector3[] array5 = defaultLocalPosition[j];
			for (int k = 0; k < array2.Length; k++)
			{
				exSprite exSprite2 = array2[k];
				Vector2 vector = array4[k];
				Vector2 vector2 = array3[k];
				Vector3 vector3 = array5[k];
				if (turn)
				{
					Vector2 a = new Vector2(-1f, 1f);
					vector = Vector2.Scale(a, vector);
					vector2 = Vector2.Scale(a, vector2);
					vector3 = Vector3.Scale(vector3, new Vector3(-1f, 1f, 1f));
				}
				exSprite2.transform.localPosition = vector3;
				exSprite2.offset = vector2;
				exSprite2.scale = vector;
				exSprite2.shear = shear;
			}
		}
	}

	private AccessoryTransform.FrameInfo _GetFrameInfo(AccessoryTransform.FrameKey key)
	{
		return baseTransform.TryGetFrameInfo(key);
	}

	public void SetFrame(AccessoryTransform.FrameKey key, bool force = false)
	{
		if (baseTransform == null)
		{
			_SetSprite(-1, 0, Vector2.zero, false);
			return;
		}
		AccessoryTransform.FrameInfo frameInfo = _GetFrameInfo(key);
		if (frameInfo == null)
		{
			_SetSprite(-1, 0, Vector2.zero, false);
			beforeFrameInfo = null;
			beforeTurn = false;
			Debug.LogError(string.Concat("frameInfo baseTransform = ", baseTransform.name, " key.atlas = ", key.atlas, " key.spriteName = ", key.spriteName, " key.turn ", key.turn));
			return;
		}
		bool turn = key.turn;
		if (!(!force & (beforeFrameInfo == frameInfo)) || beforeTurn != turn)
		{
			Vector3 localPosition = frameInfo.offset;
			Vector2 vector = frameInfo.shear;
			float num = frameInfo.rotate;
			bool flag = turn ^ frameInfo.targetTurned;
			if (flag)
			{
				vector = -vector;
				localPosition = Vector3.Scale(new Vector3(-1f, 1f, 1f), frameInfo.offset);
				num = 0f - num;
			}
			selfTransfom.localPosition = localPosition;
			selfTransfom.localRotation = Quaternion.Euler(0f, 0f, num);
			selfTransfom.localScale = frameInfo.scale;
			if (force || beforeFrameInfo == null || beforeFrameInfo.spriteIndex != frameInfo.spriteIndex || beforeTurn != turn)
			{
				_SetSprite(frameInfo.spriteIndex, frameInfo.zValueIndex, vector, flag);
			}
			beforeFrameInfo = frameInfo;
			beforeTurn = turn;
		}
	}
}
