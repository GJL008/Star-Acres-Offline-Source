using UnityEngine;

public class SetImage : MonoBehaviour
{
	[SerializeField]
	private string NAME = string.Empty;

	private exSprite sprite;

	private void Awake()
	{
		sprite = GetComponent<exSprite>();
	}

	private void Start()
	{
		SetImageByName(NAME);
	}

	public void SetImageByName(string name)
	{
		if (name != string.Empty && sprite != null)
		{
			SpriteUtility.SetSpriteFromName(sprite, name);
		}
	}
}
