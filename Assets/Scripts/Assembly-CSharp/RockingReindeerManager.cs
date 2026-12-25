using System;
using DynamicAtlas;
using UnityEngine;

[ExecuteInEditMode]
public class RockingReindeerManager : MonoBehaviour
{
	public class CharaTransform
	{
		public Vector3 position;

		public float rotate;
	}

	[Serializable]
	public class FrameDef
	{
		public string headSpriteName;

		public string bodySpriteName;

		[NonSerialized]
		public int headSpriteIndex;

		[NonSerialized]
		public int bodySpriteIndex;
	}

	[Serializable]
	public class RotateDef
	{
		public float angle;

		public int frameIndex;

		public Vector3 headOffset;

		public Vector3 bodyOffset;
	}

	private RockingReindeer parent;

	private Quaternion eyeRotate;

	[SerializeField]
	private Vector3[] charaPositions;

	[SerializeField]
	private float[] charaRotations;

	[SerializeField]
	private Vector3 headAnchor;

	[SerializeField]
	private Vector3 bodyAnchor;

	public exSprite head;

	public exSprite body;

	[SerializeField]
	private Vector3[] charaAnchor;

	[SerializeField]
	private float[] charaPositoinZ;

	private CharaTransform[] charaTransforms;

	private Vector3 saddlePosition;

	private Quaternion rotate;

	[SerializeField]
	public Vector3[] standOffset;

	[SerializeField]
	public Vector3[] sitOffset;

	[SerializeField]
	private float charaRotateCofficient;

	public FrameDef[] frames;

	public RotateDef[] rotateDefs;

	private void _Initialize()
	{
		eyeRotate = Quaternion.Euler(30f, 0f, 0f) * Quaternion.Euler(0f, -45f, 0f);
		Transform transform = base.transform;
		head = transform.Find("head").GetComponent<exSprite>();
		body = transform.Find("body").GetComponent<exSprite>();
		exAtlas atlas = head.atlas;
		FrameDef[] array = frames;
		foreach (FrameDef frameDef in array)
		{
			frameDef.headSpriteIndex = atlas.GetIndexByName(frameDef.headSpriteName);
			frameDef.bodySpriteIndex = atlas.GetIndexByName(frameDef.bodySpriteName);
		}
		parent = base.transform.parent.GetComponent<RockingReindeer>();
		charaTransforms = new CharaTransform[charaAnchor.Length];
		for (int j = 0; j < charaAnchor.Length; j++)
		{
			charaTransforms[j] = new CharaTransform();
		}
	}

	private void Awake()
	{
		_Initialize();
	}

	private Vector3 _RevisionTurn(Vector3 p)
	{
		return parent.RevisionTurn(p);
	}

	public CharaTransform GetCharaTransform(int index)
	{
		return charaTransforms[index];
	}

	public void SetSaddlePosition()
	{
		saddlePosition = base.transform.localPosition;
	}

	public void ResetParam()
	{
		saddlePosition = Vector3.zero;
		rotate = Quaternion.Euler(Vector3.zero);
	}

	public void SetAngle(float angle)
	{
		rotate = eyeRotate * Quaternion.AngleAxis(angle, Vector3.left);
		saddlePosition = base.transform.localPosition;
		float z = parent.transform.localPosition.z;
		int num = 0;
		if (angle <= rotateDefs[0].angle)
		{
			num = 0;
		}
		else if (rotateDefs[rotateDefs.Length - 1].angle <= angle)
		{
			num = rotateDefs.Length - 1;
		}
		else
		{
			for (int i = 1; i < rotateDefs.Length; i++)
			{
				float angle2 = rotateDefs[i - 1].angle;
				float angle3 = rotateDefs[i].angle;
				if (!(angle < angle2) && !(angle3 < angle))
				{
					num = ((!(angle2 + angle3 < angle + angle)) ? (i - 1) : i);
					break;
				}
			}
		}
		RotateDef rotateDef = rotateDefs[num];
		Vector3 headOffset = rotateDef.headOffset;
		Vector3 bodyOffset = rotateDef.bodyOffset;
		_SetFrame(frames[rotateDef.frameIndex]);
		for (int j = 0; j < charaAnchor.Length; j++)
		{
			saddlePosition.z = 0f;
			Vector3 position = parent.TransformPoint(charaPositions[rotateDef.frameIndex]) + saddlePosition;
			charaTransforms[j].position = position;
			if (parent.IsTurned())
			{
				charaTransforms[j].rotate = 0f - charaRotations[rotateDef.frameIndex];
			}
			else
			{
				charaTransforms[j].rotate = charaRotations[rotateDef.frameIndex];
			}
		}
	}

	private void _SetFrame(FrameDef frame)
	{
		exAtlas atlas = head.atlas;
		head.CancelLoad();
		body.CancelLoad();
		head.SetSprite(atlas, frame.headSpriteIndex);
		body.SetSprite(atlas, frame.bodySpriteIndex);
		head.LoadDynamicSprite();
		body.LoadDynamicSprite();
		DynamicSpriteManager.NotifyBlitComplete(head);
		DynamicSpriteManager.NotifyBlitComplete(body);
	}
}
