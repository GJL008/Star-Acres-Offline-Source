using System;
using UnityEngine;

public class SeesawView : MonoBehaviour
{
	[Serializable]
	public class RotateDef
	{
		public float angle;

		public int frameIndex;

		public Vector3 boardOffset;

		public float boardRotate;

		public Vector2 boardShear;
	}

	[Serializable]
	public class FrameDef
	{
		public string boardSpriteName;

		public string gripSpriteName;

		public string seat1SpriteName;

		public string seat2SpriteName;

		public string baseSpriteName;

		public Vector3 grep2Offset;

		[NonSerialized]
		public int boardSpriteIndex;

		[NonSerialized]
		public int gripSpriteIndex;

		[NonSerialized]
		public int seat1SpriteIndex;

		[NonSerialized]
		public int seat2SpriteIndex;

		[NonSerialized]
		public int baseSpriteIndex;
	}

	private Quaternion eyeRotate;

	public RotateDef[] rotateDefs;

	public FrameDef[] frames;

	public exSprite board;

	public exSprite grip1;

	public exSprite grip2;

	public exSprite seat1;

	public exSprite seat2;

	public exSprite baseSprite;

	private float boardZ;

	private float grip1Z;

	private float grip2Z;

	private float seat1Z;

	private float seat2Z;

	public void SetBoardAngle(float angle)
	{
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
		Vector3 boardOffset = rotateDefs[num].boardOffset;
		float boardRotate = rotateDefs[num].boardRotate;
		int frameIndex = rotateDefs[num].frameIndex;
		Vector2 boardShear = rotateDefs[num].boardShear;
		Transform transform = board.transform;
		boardOffset.z = boardZ;
		transform.localPosition = boardOffset;
		transform.localRotation = Quaternion.Euler(0f, 0f, boardRotate);
		board.shear = boardShear;
		grip1.shear = boardShear;
		grip2.shear = boardShear;
		seat1.shear = boardShear;
		seat2.shear = boardShear;
		_SetFrame(frames[frameIndex]);
	}

	private void _Initalize()
	{
		Transform transform = base.transform;
		board = transform.Find("board").GetComponent<exSprite>();
		baseSprite = transform.Find("base").GetComponent<exSprite>();
		Transform transform2 = board.transform;
		grip1 = transform2.Find("grip1").GetComponent<exSprite>();
		grip2 = transform2.Find("grip2").GetComponent<exSprite>();
		seat1 = transform2.Find("seat1").GetComponent<exSprite>();
		seat2 = transform2.Find("seat2").GetComponent<exSprite>();
		boardZ = board.transform.localPosition.z;
		grip1Z = grip1.transform.localPosition.z;
		grip2Z = grip2.transform.localPosition.z;
		seat1Z = seat1.transform.localPosition.z;
		seat2Z = seat2.transform.localPosition.z;
		exAtlas atlas = board.atlas;
		FrameDef[] array = frames;
		foreach (FrameDef frameDef in array)
		{
			frameDef.boardSpriteIndex = atlas.GetIndexByName(frameDef.boardSpriteName);
			frameDef.gripSpriteIndex = atlas.GetIndexByName(frameDef.gripSpriteName);
			frameDef.seat1SpriteIndex = atlas.GetIndexByName(frameDef.seat1SpriteName);
			frameDef.seat2SpriteIndex = atlas.GetIndexByName(frameDef.seat2SpriteName);
			frameDef.baseSpriteIndex = atlas.GetIndexByName(frameDef.baseSpriteName);
		}
	}

	private void _SetFrame(FrameDef frame)
	{
		exAtlas atlas = board.atlas;
		board.SetSprite(atlas, frame.boardSpriteIndex);
		grip1.SetSprite(atlas, frame.gripSpriteIndex);
		grip2.SetSprite(atlas, frame.gripSpriteIndex);
		seat1.SetSprite(atlas, frame.seat1SpriteIndex);
		seat2.SetSprite(atlas, frame.seat2SpriteIndex);
		baseSprite.SetSprite(atlas, frame.baseSpriteIndex);
		grip2.transform.localPosition = frame.grep2Offset;
	}

	private void Awake()
	{
		_Initalize();
	}
}
