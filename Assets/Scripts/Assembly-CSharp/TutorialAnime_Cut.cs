using UnityEngine;

public class TutorialAnime_Cut : TutorialAnimeBase
{
	[SerializeField]
	private GameObject fields;

	private GameObject[] particles;

	private GameObject[] crops0;

	private GameObject[] crops1;

	private GameObject[] textures;

	[SerializeField]
	private GameObject cropUiPrefab;

	[SerializeField]
	private GameObject gripIcon;

	protected override void Awake()
	{
		base.Awake();
		int childCount = fields.transform.childCount;
		particles = new GameObject[childCount];
		crops0 = new GameObject[childCount];
		crops1 = new GameObject[childCount];
		textures = new GameObject[childCount];
		for (int i = 0; i < childCount; i++)
		{
			Transform transform = fields.transform.Find("FIELD" + (i + 1));
			particles[i] = transform.Find("HarvestStar").gameObject;
			crops0[i] = transform.Find("Harvest/Crop_0").gameObject;
			crops1[i] = transform.Find("Harvest/Crop_1").gameObject;
			textures[i] = transform.Find("Texture").gameObject;
		}
	}

	protected override void ResetAnimation()
	{
		base.ResetAnimation();
		for (int i = 0; i < textures.Length; i++)
		{
			textures[i].SetActive(true);
			crops0[i].GetComponent<Animation>().Stop();
			crops0[i].SetActive(false);
			crops1[i].GetComponent<Animation>().Stop();
			crops1[i].SetActive(false);
			particles[i].SetActive(true);
		}
	}

	private void Action(int i)
	{
		textures[i].SetActive(false);
		particles[i].SetActive(false);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.PatchHarvesting);
		GameObject gameObject = Object.Instantiate(cropUiPrefab);
		gameObject.transform.parent = gripIcon.transform;
		gameObject.transform.localScale = 1.4f * Vector3.one;
		gameObject.transform.position = textures[i].transform.position;
		gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, gameObject.transform.localPosition.y, -1f);
		gameObject.GetComponent<UICropAnimation>().SetCropItemSprite(ItemList.WHEAT);
	}
}
