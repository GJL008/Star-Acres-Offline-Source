using UnityEngine;

[ExecuteInEditMode]
public class RodAnimeSprite : MonoBehaviour
{
	[SerializeField]
	private exAtlas atlas;

	[SerializeField]
	private string textureName;

	[SerializeField]
	private int widthPartition;

	[SerializeField]
	private int heightPartition;

	[SerializeField]
	private Vector3 scale = Vector3.one;

	[SerializeField]
	private int boneCount = 5;

	[SerializeField]
	private Color color = Color.white;

	[SerializeField]
	private Vector3 topOffset;

	private Transform top;

	private float beforeBend = float.MinValue;

	private Transform[] bones;

	private void Awake()
	{
		SetMesh(true);
	}

	public Transform GetTopPointTransform()
	{
		return top;
	}

	public float GetBend()
	{
		return beforeBend;
	}

	public void SetBend(float bend)
	{
		if (bones != null && bones.Length > 1 && bend != beforeBend)
		{
			int num = bones.Length;
			float z = bend / (float)num;
			for (int i = 0; i < num; i++)
			{
				bones[i].localRotation = Quaternion.Euler(0f, 0f, z);
			}
			beforeBend = bend;
		}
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
		SpriteUtility.SpriteInfo spriteInfo = SpriteUtility.SearchAtlas(textureName);
		if (spriteInfo != null)
		{
			atlas = spriteInfo.atlas;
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
		Vector3 b = Vector3.Scale(new Vector3(coords.width, coords.height, 1f), scale);
		int i = 0;
		int num2 = 0;
		for (; i <= heightPartition; i++)
		{
			float num3 = (float)i / (float)heightPartition;
			for (int j = 0; j <= widthPartition; j++)
			{
				float num4 = (float)j / (float)widthPartition - 0.5f;
				array[num2] = Vector3.Scale(new Vector3(num4, num3, 0f), b);
				array2[num2] = Vector3.back;
				array4[num2] = color;
				array3[num2] = new Vector2(Mathf.Lerp(coords.xMin, coords.xMax, num4 + 0.5f), Mathf.Lerp(coords.yMin, coords.yMax, num3));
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
			Object.DestroyImmediate(item.gameObject);
		}
		Matrix4x4[] array7 = new Matrix4x4[boneCount];
		bones = new Transform[boneCount];
		Transform parent = base.transform;
		for (int m = 0; m < boneCount; m++)
		{
			GameObject gameObject = new GameObject();
			gameObject.name = "bone";
			gameObject.transform.parent = parent;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localPosition = new Vector3(0f, b.y / (float)boneCount, 0f);
			parent = gameObject.transform;
			bones[m] = gameObject.transform;
			array7[m] = gameObject.transform.worldToLocalMatrix * base.transform.localToWorldMatrix;
		}
		GameObject gameObject2 = new GameObject();
		gameObject2.name = "bone";
		gameObject2.transform.parent = parent;
		gameObject2.transform.localRotation = Quaternion.identity;
		gameObject2.transform.localPosition = topOffset;
		gameObject2.transform.localScale = Vector3.one;
		top = gameObject2.transform;
		mesh.bindposes = array7;
		skinnedMeshRenderer.bones = bones;
		skinnedMeshRenderer.rootBone = base.transform;
		GetComponent<MeshFilter>().sharedMesh = mesh;
	}
}
