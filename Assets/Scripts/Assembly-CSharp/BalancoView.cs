using System;
using System.Linq;
using DynamicAtlas;
using UnityEngine;

public class BalancoView : MonoBehaviour
{
	[Serializable]
	public class CharaPosition
	{
		public float angle;

		public Vector3 offset;
	}

	[Serializable]
	public class SitObjectDefine
	{
		public float keyRotateAngle;

		public string[] spriteNames;

		public Vector2 spriteOffset;

		public Vector2[] sitOptionSpriteOffsets;

		public Vector2 turnChangeSpriteOffset;

		public Vector3[] cordAnchorOffsets;

		public Vector2 charSitOffset;

		public Vector3 boardCenterOffset;

		[HideInInspector]
		public int[] spriteIndices;
	}

	[SerializeField]
	private exSprite[] sitPartsSprites;

	[SerializeField]
	private Balanco balanco;

	[SerializeField]
	private Vector3 eyeRotate1;

	[SerializeField]
	private Vector3 eyeRotate2;

	private Quaternion eyeRotate;

	[SerializeField]
	private bool isFunassyi;

	[SerializeField]
	public SitObjectDefine[] sitObjectDefs;

	public Vector3[] cordBeginPoints;

	[SerializeField]
	private BalancoCord[] cords;

	[SerializeField]
	private float cordLength;

	[SerializeField]
	private Vector3 cordRotateAxis;

	private Transform sitTransform;

	public Vector3 cordAnchor;

	private float sitObjectZ;

	[SerializeField]
	private Vector3 boardOffset;

	[SerializeField]
	private Vector3 charaSwingAxis;

	[SerializeField]
	private Vector3 charaOffset;

	[SerializeField]
	private float charaOffsetZ;

	[SerializeField]
	private float charaAngleMultipier;

	[SerializeField]
	private float minCharaAngle;

	[SerializeField]
	private float maxCharaAngle;

	private Vector3 _RevisionTurn(Vector3 p)
	{
		return balanco.RevisionTurn(p);
	}

	private void _InitializeSpriteIndex()
	{
		exAtlas atlas = sitPartsSprites[0].atlas;
		SitObjectDefine[] array = sitObjectDefs;
		foreach (SitObjectDefine sitObjectDefine in array)
		{
			sitObjectDefine.spriteIndices = sitObjectDefine.spriteNames.Select((string name) => atlas.GetIndexByName(name)).ToArray();
		}
	}

	private void Start()
	{
		_InitializeSpriteIndex();
		eyeRotate = Quaternion.Euler(eyeRotate1) * Quaternion.Euler(eyeRotate2);
		sitTransform = base.transform.Find("sit");
		sitObjectZ = sitTransform.localPosition.z;
		SetSitBoardTransform(0f);
	}

	private SitObjectDefine _GetSitObjectDef(float angle)
	{
		if (angle <= sitObjectDefs[0].keyRotateAngle)
		{
			return sitObjectDefs[0];
		}
		if (sitObjectDefs[sitObjectDefs.Length - 1].keyRotateAngle <= angle)
		{
			return sitObjectDefs[sitObjectDefs.Length - 1];
		}
		for (int i = 0; i < sitObjectDefs.Length - 1; i++)
		{
			float keyRotateAngle = sitObjectDefs[i].keyRotateAngle;
			float keyRotateAngle2 = sitObjectDefs[i + 1].keyRotateAngle;
			if (keyRotateAngle <= angle && angle < keyRotateAngle2)
			{
				return (!((keyRotateAngle + keyRotateAngle2) * 0.5f > angle)) ? sitObjectDefs[i + 1] : sitObjectDefs[i];
			}
		}
		return sitObjectDefs[sitObjectDefs.Length - 1];
	}

	public CharaPosition SetSitBoardTransform(float angle)
	{
		SitObjectDefine sitObjectDefine = _GetSitObjectDef(angle);
		Quaternion quaternion = eyeRotate * Quaternion.AngleAxis(angle, cordRotateAxis);
		Vector3 p = quaternion * new Vector3(0f, 0f - cordLength, 0f);
		Vector3 vector = cordAnchor - sitObjectDefine.boardCenterOffset + boardOffset;
		p += vector;
		p.z = sitObjectZ;
		p = _RevisionTurn(p);
		sitTransform.localPosition = p;
		exAtlas atlas = sitPartsSprites[0].atlas;
		Vector2 vector2 = _RevisionTurn(sitObjectDefine.spriteOffset);
		for (int i = 0; i < sitPartsSprites.Length; i++)
		{
			exSprite exSprite2 = sitPartsSprites[i];
			if (isFunassyi && balanco.IsTurned() && i == 2)
			{
				SpriteUtility.SetSpriteFromName(exSprite2, sitObjectDefine.spriteNames[i] + "_reverse");
				DynamicSpriteManager.NotifyBlitComplete(exSprite2, sitObjectDefine.spriteNames[i] + "_reverse");
				Vector2 vector3 = _RevisionTurn(sitObjectDefine.turnChangeSpriteOffset);
				exSprite2.offset = vector2 + vector3;
			}
			else
			{
				exSprite2.SetSprite(atlas, sitObjectDefine.spriteIndices[i]);
				DynamicSpriteManager.NotifyBlitComplete(exSprite2, sitObjectDefine.spriteNames[i]);
				Vector2 vector4 = ((sitObjectDefine.sitOptionSpriteOffsets == null || i >= sitObjectDefine.sitOptionSpriteOffsets.Length) ? Vector2.zero : ((Vector2)_RevisionTurn(sitObjectDefine.sitOptionSpriteOffsets[i])));
				exSprite2.offset = vector2 + vector4;
			}
		}
		Vector3 vector5 = _RevisionTurn(cordBeginPoints[0]);
		Vector3 vector6 = _RevisionTurn(cordBeginPoints[1]);
		Vector3[] array = new Vector3[4] { vector5, vector5, vector6, vector6 };
		for (int j = 0; j < array.Length; j++)
		{
			Vector3 position = sitTransform.TransformPoint(_RevisionTurn(sitObjectDefine.cordAnchorOffsets[j]));
			position = base.transform.InverseTransformPoint(position);
			cords[j].SetPoint(array[j], position);
		}
		CharaPosition charaPosition = new CharaPosition();
		charaPosition.angle = Mathf.Clamp((!balanco.IsTurned()) ? angle : (0f - angle), minCharaAngle, maxCharaAngle) * charaAngleMultipier;
		charaPosition.offset = quaternion * charaSwingAxis + charaOffset + (Vector3)sitObjectDefine.charSitOffset;
		charaPosition.offset.z = charaOffsetZ;
		charaPosition.offset = balanco.TransformPoint(charaPosition.offset);
		if (charaPosition.angle == minCharaAngle * charaAngleMultipier || charaPosition.angle == maxCharaAngle * charaAngleMultipier)
		{
			balanco.PlaySwingSE();
		}
		return charaPosition;
	}
}
