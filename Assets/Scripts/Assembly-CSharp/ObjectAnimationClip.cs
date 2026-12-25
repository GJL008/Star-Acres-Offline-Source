using System;
using UnityEngine;

public class ObjectAnimationClip : ScriptableObject
{
	[Serializable]
	public class Frame
	{
		public int index;

		public bool visiable = true;

		public Vector3 localPosition = Vector3.zero;

		public Quaternion localRotation = Quaternion.identity;

		public float value;
	}

	public exSpriteAnimClip syncTarget;

	public Frame[] frames = new Frame[1];

	private static int _FrameToIndex(Frame frame)
	{
		return frame.index;
	}

	public Frame GetFrame(int frameIndex)
	{
		int num = frames.LowerBound(frameIndex, _FrameToIndex);
		if (0 <= num && num < frames.Length)
		{
			return frames[num];
		}
		return null;
	}
}
