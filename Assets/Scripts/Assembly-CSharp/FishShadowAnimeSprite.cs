using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class FishShadowAnimeSprite : MonoBehaviour
{
	[Serializable]
	public class ScaleList
	{
		[SerializeField]
		public Vector3[] scale;
	}

	[SerializeField]
	private exAtlas atlas;

	[SerializeField]
	private string textureName;

	[SerializeField]
	private int widthPartition;

	[SerializeField]
	private int heightPartition;

	[SerializeField]
	private int boneCount = 5;

	private Color localColor = Color.white;

	private Vector2 scale = new Vector2(1f, 1f);

	private float beforeBend = float.MinValue;

	private Transform[] bones;

	[SerializeField]
	public float[] boneRotate;

	[SerializeField]
	public List<ScaleList> scales;

	public Color color
	{
		get
		{
			return localColor;
		}
		set
		{
			_SetColor(value);
		}
	}

	public Transform HeadTransform
	{
		get
		{
			return bones[0];
		}
	}

	public Transform FishingLinePoint
	{
		get
		{
			return bones[1];
		}
	}

	private void _SetColor(Color color)
	{
		if (!(localColor == color))
		{
			SkinnedMeshRenderer component = base.gameObject.GetComponent<SkinnedMeshRenderer>();
			Mesh sharedMesh = component.sharedMesh;
			Color32[] colors = sharedMesh.colors32;
			for (int i = 0; i < colors.Length; i++)
			{
				colors[i] = color;
			}
			sharedMesh.colors32 = colors;
			component.sharedMesh = sharedMesh;
			localColor = color;
		}
	}

	public void Setup()
	{
		SetScale();
		SetMesh(true);
	}

	public Transform GetTopPointTransform()
	{
		return bones[bones.Length - 1];
	}

	public void UpdateBone()
	{
		if (bones == null)
		{
			return;
		}
		for (int i = 0; i < bones.Length; i++)
		{
			if (i < boneRotate.Length)
			{
				bones[i].localRotation = Quaternion.Euler(0f, 0f, boneRotate[i]);
			}
		}
	}

	private float YAxisFunc(float value)
	{
		return value;
	}

	public void SetMesh(bool force = false)
	{
		SkinnedMeshRenderer skinnedMeshRenderer = base.gameObject.GetComponent<SkinnedMeshRenderer>();
		if (skinnedMeshRenderer == null)
		{
			skinnedMeshRenderer = base.gameObject.AddComponent<SkinnedMeshRenderer>();
		}
		if (atlas == null || (skinnedMeshRenderer.sharedMesh != null && !force))
		{
			return;
		}
		int indexByName = atlas.GetIndexByName(textureName);
		if (indexByName < 0)
		{
			return;
		}
		Rect coords = atlas.elements[indexByName].coords;
		Mesh mesh = new Mesh();
		int num = (widthPartition + 1) * (heightPartition + 1);
		Vector3[] array = new Vector3[num];
		Vector3[] array2 = new Vector3[num];
		Vector2[] array3 = new Vector2[num];
		Color32[] array4 = new Color32[num];
		BoneWeight[] array5 = new BoneWeight[array.Length];
		Vector3 b = new Vector3(coords.width * scale.x, coords.height * scale.y, 1f);
		Vector3 vector = new Vector3(0f, b.y * 0.5f, 0f);
		int i = 0;
		int num2 = 0;
		for (; i <= heightPartition; i++)
		{
			float num3 = YAxisFunc((float)i / (float)heightPartition);
			for (int j = 0; j <= widthPartition; j++)
			{
				float num4 = (float)j / (float)widthPartition - 0.5f;
				array[num2] = Vector3.Scale(new Vector3(num4, 0f - num3, 0f), b) + vector;
				array2[num2] = Vector3.back;
				array4[num2] = Color.white;
				array3[num2] = new Vector2(Mathf.Lerp(coords.xMin, coords.xMax, num4 + 0.5f), Mathf.Lerp(coords.yMax, coords.yMin, num3));
				BoneWeight boneWeight = default(BoneWeight);
				float num5 = num3 * (float)(boneCount - 1);
				int num6 = Mathf.FloorToInt(num5);
				int num7 = Mathf.CeilToInt(num5);
				boneWeight.boneIndex0 = num6;
				boneWeight.boneIndex1 = num7;
				if (num6 != num7)
				{
					boneWeight.weight0 = (float)num7 - num5;
					boneWeight.weight1 = num5 - (float)num6;
				}
				else
				{
					boneWeight.weight0 = 1f;
					boneWeight.weight1 = 0f;
				}
				array5[num2] = boneWeight;
				num2++;
			}
		}
		int[] array6 = new int[widthPartition * heightPartition * 2 * 3];
		int k = 0;
		int num8 = 0;
		for (; k < heightPartition; k++)
		{
			for (int l = 0; l < widthPartition; l++)
			{
				int num9 = l + k * (widthPartition + 1);
				int num10 = num9 + 1;
				int num11 = num9 + widthPartition + 1;
				int num12 = num11 + 1;
				array6[num8] = num9;
				array6[num8 + 1] = num10;
				array6[num8 + 2] = num12;
				array6[num8 + 3] = num9;
				array6[num8 + 4] = num12;
				array6[num8 + 5] = num11;
				num8 += 6;
			}
		}
		mesh.vertices = array;
		mesh.normals = array2;
		mesh.colors32 = array4;
		mesh.uv = array3;
		mesh.boneWeights = array5;
		mesh.triangles = array6;
		mesh.Optimize();
		mesh.RecalculateBounds();
		skinnedMeshRenderer.sharedMesh = mesh;
		skinnedMeshRenderer.sharedMaterial = atlas.material;
		foreach (Transform item in base.transform)
		{
			UnityEngine.Object.DestroyImmediate(item.gameObject);
		}
		Matrix4x4[] array7 = new Matrix4x4[boneCount];
		bones = new Transform[boneCount];
		Transform parent = base.transform;
		Quaternion identity = Quaternion.identity;
		float num13 = 0f;
		for (int m = 0; m < boneCount; m++)
		{
			GameObject gameObject = new GameObject();
			gameObject.name = "bone";
			gameObject.transform.parent = parent;
			gameObject.transform.localRotation = identity;
			float num14 = 0f - Mathf.Lerp(0f, b.y, YAxisFunc((float)m / (float)boneCount));
			Vector3 localPosition = new Vector3(0f, num14 - num13, 0f);
			if (m == 0)
			{
				localPosition += vector;
			}
			num13 = num14;
			gameObject.transform.localPosition = localPosition;
			parent = gameObject.transform;
			bones[m] = gameObject.transform;
			array7[m] = gameObject.transform.worldToLocalMatrix * base.transform.localToWorldMatrix;
		}
		mesh.bindposes = array7;
		skinnedMeshRenderer.bones = bones;
		skinnedMeshRenderer.rootBone = base.transform;
		GetComponent<MeshFilter>().sharedMesh = mesh;
	}

	public void SetScale()
	{
		Fish component = base.transform.parent.GetComponent<Fish>();
		if (component != null)
		{
			scale = new Vector2(component.m_FishInfo.X_Scale, component.m_FishInfo.Y_Scale);
		}
	}

	public void SetCenterToHead()
	{
		bones[0].transform.localPosition = Vector3.zero;
	}
}
