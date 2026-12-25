using System;
using UnityEngine;

[ExecuteInEditMode]
public class SeesawBoard : MonoBehaviour
{
	public class CharaTransform
	{
		public Vector3 position;

		public float rotate;
	}

	[Serializable]
	public class FrameDef
	{
		public string gripSpriteName;

		public string seat1SpriteName;

		public string seat2SpriteName;

		[NonSerialized]
		public int gripSpriteIndex;

		[NonSerialized]
		public int seat1SpriteIndex;

		[NonSerialized]
		public int seat2SpriteIndex;
	}

	[Serializable]
	public class RotateDef
	{
		public float angle;

		public int frameIndex;

		public Vector3 gripOffset;

		public Vector3 seatOffset;

		public Vector3 cushionOffset;
	}

	[SerializeField]
	private exSpriteBorder mainBoard;

	[SerializeField]
	private exSpriteBorder frontBoard;

	[SerializeField]
	private exSpriteBorder sideBoard;

	private Quaternion eyeRotate;

	private Seesaw seesaw;

	[SerializeField]
	private Vector3 boardSize;

	[SerializeField]
	private Vector3 mainRevision = Vector3.one;

	[SerializeField]
	private Vector3 sideRevision = Vector3.one;

	[SerializeField]
	private Vector3 frontRevision = Vector3.one;

	private Vector3 p0;

	private Vector3 p1;

	private Vector3 p2;

	private Vector3 p3;

	private Vector3 p4;

	private Vector3 p5;

	private Vector3 p6;

	private Vector3 p7;

	private Vector3 p8;

	private Vector3 p9;

	private Vector3 p10;

	private Vector3 p11;

	[SerializeField]
	private Vector3 seat1Anchor;

	[SerializeField]
	private Vector3 seat2Anchor;

	[SerializeField]
	private Vector3 grip1Anchor;

	[SerializeField]
	private Vector3 grip2Anchor;

	[SerializeField]
	private Vector3 cushion1Anchor;

	[SerializeField]
	private Vector3 cushion2Anchor;

	[SerializeField]
	private Vector3 center1Anchor;

	[SerializeField]
	private Vector3 center2Anchor;

	[SerializeField]
	private Vector3 centerCharaOffset;

	private Vector3 center1Point;

	private Vector3 center2Point;

	[SerializeField]
	private Vector3[] charaAnchor;

	[SerializeField]
	private float[] charaPositionZ;

	private CharaTransform[] charaTransforms;

	[SerializeField]
	public Vector3[] standOffset;

	[SerializeField]
	public Vector3[] sitOffset;

	[SerializeField]
	private float charaRotateCofficient;

	public exSprite grip1;

	public exSprite grip2;

	public exSprite seat1;

	public exSprite seat2;

	public exSprite cushion1;

	public exSprite cushion2;

	public FrameDef[] frames;

	public RotateDef[] rotateDefs;

	private void _Initialize()
	{
		eyeRotate = Quaternion.Euler(30f, 0f, 0f) * Quaternion.Euler(0f, -45f, 0f);
		float x = boardSize.x;
		float y = boardSize.y;
		float z = boardSize.z;
		Vector3 root = new Vector3(0f, y, 0f);
		Vector3 root2 = new Vector3(0f - x, 0f - y, z);
		Vector3 root3 = new Vector3(x, 0f - y, 0f - z);
		p0 = _Revision(new Vector3(x, y, z), root, mainRevision);
		p1 = _Revision(new Vector3(0f - x, y, z), root, mainRevision);
		p2 = _Revision(new Vector3(x, y, 0f - z), root, mainRevision);
		p3 = _Revision(new Vector3(0f - x, y, 0f - z), root, mainRevision);
		p4 = _Revision(new Vector3(x, 0f - y, z), root2, frontRevision);
		p5 = _Revision(new Vector3(0f - x, 0f - y, z), root2, frontRevision);
		p6 = _Revision(new Vector3(x, y, z), root2, frontRevision);
		p7 = _Revision(new Vector3(0f - x, y, z), root2, frontRevision);
		p8 = _Revision(new Vector3(x, 0f - y, 0f - z), root3, sideRevision);
		p9 = _Revision(new Vector3(x, y, z), root3, sideRevision);
		p10 = _Revision(new Vector3(x, y, 0f - z), root3, sideRevision);
		p11 = _Revision(new Vector3(x, 0f - y, z), root3, sideRevision);
		Transform transform = base.transform;
		grip1 = transform.Find("grip1").GetComponent<exSprite>();
		grip2 = transform.Find("grip2").GetComponent<exSprite>();
		seat1 = transform.Find("seat1").GetComponent<exSprite>();
		seat2 = transform.Find("seat2").GetComponent<exSprite>();
		cushion1 = transform.Find("cushion1").GetComponent<exSprite>();
		cushion2 = transform.Find("cushion2").GetComponent<exSprite>();
		exAtlas atlas = grip1.atlas;
		FrameDef[] array = frames;
		foreach (FrameDef frameDef in array)
		{
			frameDef.gripSpriteIndex = atlas.GetIndexByName(frameDef.gripSpriteName);
			frameDef.seat1SpriteIndex = atlas.GetIndexByName(frameDef.seat1SpriteName);
			frameDef.seat2SpriteIndex = atlas.GetIndexByName(frameDef.seat2SpriteName);
		}
		seesaw = base.transform.parent.GetComponent<Seesaw>();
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

	public Vector3 GetCenterCharaPosition(float a)
	{
		Vector3 result = Vector3.Lerp(center1Point, center2Point, a);
		result.z = seesaw.transform.localPosition.z + charaPositionZ[2];
		return result;
	}

	private static Vector3 _Revision(Vector3 p, Vector3 root, Vector3 revision)
	{
		return Vector3.Scale(p - root, revision) + root;
	}

	private Vector3 _RevisionTurn(Vector3 p)
	{
		return seesaw.RevisionTurn(p);
	}

	public CharaTransform GetCharaTransform(int index)
	{
		return charaTransforms[index];
	}

	public void SetAngle(float angle)
	{
		Quaternion quaternion = eyeRotate * Quaternion.AngleAxis(angle, Vector3.left);
		_SetBoard(mainBoard, quaternion * p0, quaternion * p1, quaternion * p2, quaternion * p3);
		_SetBoard(frontBoard, quaternion * p6, quaternion * p4, quaternion * p7, quaternion * p5);
		_SetBoard(sideBoard, quaternion * p10, quaternion * p8, quaternion * p9, quaternion * p11);
		Vector3 localPosition = base.transform.localPosition;
		float z = seesaw.transform.localPosition.z;
		for (int i = 0; i < charaAnchor.Length; i++)
		{
			Vector3 position = seesaw.TransformPoint(quaternion * charaAnchor[i]) + localPosition;
			position.z = z + charaPositionZ[i];
			charaTransforms[i].position = position;
			charaTransforms[i].rotate = ((!seesaw.IsTurned()) ? (0f - angle) : angle) * charaRotateCofficient;
		}
		center1Point = seesaw.TransformPoint(quaternion * center1Anchor) + localPosition;
		center2Point = seesaw.TransformPoint(quaternion * center2Anchor) + localPosition;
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
			for (int j = 1; j < rotateDefs.Length; j++)
			{
				float angle2 = rotateDefs[j - 1].angle;
				float angle3 = rotateDefs[j].angle;
				if (!(angle < angle2) && !(angle3 < angle))
				{
					num = ((!(angle2 + angle3 < angle + angle)) ? (j - 1) : j);
					break;
				}
			}
		}
		RotateDef rotateDef = rotateDefs[num];
		Vector3 gripOffset = rotateDef.gripOffset;
		Vector3 seatOffset = rotateDef.seatOffset;
		Vector3 cushionOffset = rotateDef.cushionOffset;
		_SetFrame(frames[rotateDef.frameIndex]);
		seat1.transform.SetLocalXY(_RevisionTurn(quaternion * seat1Anchor + seatOffset));
		seat2.transform.SetLocalXY(_RevisionTurn(quaternion * seat2Anchor + seatOffset));
		grip1.transform.SetLocalXY(_RevisionTurn(quaternion * grip1Anchor + gripOffset));
		grip2.transform.SetLocalXY(_RevisionTurn(quaternion * grip2Anchor + gripOffset));
		cushion1.transform.SetLocalXY(_RevisionTurn(quaternion * cushion1Anchor + cushionOffset));
		cushion2.transform.SetLocalXY(_RevisionTurn(quaternion * cushion2Anchor + cushionOffset));
	}

	private void _SetBoard(exSpriteBorder sprite, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3)
	{
		p0 = _RevisionTurn(p0);
		p1 = _RevisionTurn(p1);
		p2 = _RevisionTurn(p2);
		p3 = _RevisionTurn(p3);
		Vector2 vector = p0 - p2;
		float magnitude = vector.magnitude;
		Vector2 vector2 = vector / magnitude;
		Vector2 vector3 = p1 - p2;
		float num = Vector2.Dot(vector2, vector3);
		float num2 = magnitude - num;
		float magnitude2 = (vector2 * num - vector3).magnitude;
		float magnitude3 = (p2 - p0).magnitude;
		float num3 = num2 / magnitude2;
		float z = sprite.transform.localPosition.z;
		Vector3 localPosition = (p1 + p2) * 0.5f;
		localPosition.z = z;
		if (seesaw.IsTurned())
		{
			num3 = 0f - num3;
		}
		sprite.transform.localPosition = localPosition;
		sprite.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(vector.y, vector.x) * 57.29578f);
		sprite.width = magnitude3 / sprite.scale.x;
		sprite.height = magnitude2 / sprite.scale.y;
		sprite.shear = new Vector2(num3, 0f);
	}

	private void _SetFrame(FrameDef frame)
	{
		exAtlas atlas = grip1.atlas;
		grip1.SetSprite(atlas, frame.gripSpriteIndex);
		grip2.SetSprite(atlas, frame.gripSpriteIndex);
		seat1.SetSprite(atlas, frame.seat1SpriteIndex);
		seat2.SetSprite(atlas, frame.seat2SpriteIndex);
	}
}
