using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class BushEditor : MonoBehaviour
{
	[SerializeField]
	private bool kick;

	private void Update()
	{
		if (!kick)
		{
			return;
		}
		kick = false;
		HashSet<string> hashSet = new HashSet<string>();
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		exSprite[] componentsInChildren = base.gameObject.GetComponentsInChildren<exSprite>();
		foreach (exSprite exSprite2 in componentsInChildren)
		{
			string text = exSprite2.atlas.GetElementByGUID(exSprite2.textureGUID).name;
			if (!(text != "Bush0") || !(text != "Bush1") || !(text != "Bush2") || !(text != "Bush3"))
			{
				Vector3 position = exSprite2.transform.position;
				float num = position.y - position.z;
				string text2 = text + " " + num;
				int value;
				if (!dictionary.TryGetValue(text2, out value))
				{
					dictionary.Add(text2, 0);
				}
				Dictionary<string, int> dictionary3;
				Dictionary<string, int> dictionary2 = (dictionary3 = dictionary);
				string key2;
				string key = (key2 = text2);
				int num2 = dictionary3[key2];
				dictionary2[key] = num2 + 1;
			}
		}
		foreach (string item in hashSet)
		{
			Debug.Log(item);
		}
		foreach (KeyValuePair<string, int> item2 in dictionary)
		{
			Debug.Log(item2.Key + " " + item2.Value);
		}
	}
}
