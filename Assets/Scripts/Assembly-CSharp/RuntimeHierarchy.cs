using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

public class RuntimeHierarchy : MonoBehaviour
{
	private class TypeCompare : Comparer<Type>
	{
		public override int Compare(Type x, Type y)
		{
			return x.Name.CompareTo(y.Name);
		}
	}

	[Serializable]
	private class ValueData
	{
		public string name;

		public string value;

		public ValueData(string name_, string value_)
		{
			name = name_;
			value = value_;
		}
	}

	[Serializable]
	private class ComponentData
	{
		public string name;

		public ValueData[] values;
	}

	[Serializable]
	private class GameObjectData
	{
		public string name;

		public ComponentData[] components;

		public GameObjectData[] childs;
	}

	[Serializable]
	private class DumpData
	{
		public GameObjectData[] rootObjects;
	}

	private bool opend;

	private List<Type> monobeheaviour = new List<Type>();

	private Vector2 scroll = Vector2.zero;

	private Vector2 selectObjectScroll = Vector2.zero;

	private GameObject selectObject;

	private Component selectComponent;

	private Type selectStaticType;

	private Dictionary<GameObject, bool> openedTreeItem = new Dictionary<GameObject, bool>();

	private void Awake()
	{
		if (!Property.debugRuntimeHierarchy)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			Type[] types = assembly.GetTypes();
			foreach (Type type in types)
			{
				if (type.IsSubclassOf(typeof(MonoBehaviour)))
				{
					monobeheaviour.Add(type);
				}
			}
		}
		monobeheaviour.Add(typeof(Transform));
		monobeheaviour.Sort(new TypeCompare());
	}

	private static GUIStyleState _CreateStyleState(Color color)
	{
		GUIStyleState gUIStyleState = new GUIStyleState();
		gUIStyleState.textColor = color;
		return gUIStyleState;
	}

	private void _ResetSelect()
	{
		selectStaticType = null;
		selectComponent = null;
	}

	private void _SetSelect(Component component)
	{
		selectComponent = component;
		selectStaticType = null;
	}

	private void _SetSelect(Type type)
	{
		selectComponent = null;
		selectStaticType = type;
	}

	private void DumpGameObjectHierarchy(GameObject gameObj, int nest = 0)
	{
		GUILayout.BeginHorizontal();
		int num = 20;
		if (nest != 0)
		{
			GUILayout.Space(nest * num);
		}
		bool value = false;
		if (!openedTreeItem.TryGetValue(gameObj, out value))
		{
			value = false;
		}
		if (gameObj.transform.childCount > 0 && GUILayout.Button((!value) ? "+" : "-", GUILayout.Width(20f)))
		{
			value = (byte)((value ? 1u : 0u) ^ 1u) != 0;
			openedTreeItem[gameObj] = value;
		}
		if (GUILayout.Button(gameObj.name))
		{
			selectObject = ((!(selectObject == gameObj)) ? gameObj : null);
			_ResetSelect();
		}
		GUILayout.EndHorizontal();
		if (selectObject == gameObj)
		{
			Component[] array = _GetComponents(gameObj);
			foreach (Component component in array)
			{
				GUILayout.BeginHorizontal();
				GUILayout.Space((nest + 1) * num);
				if (GUILayout.Button("[" + component.GetType().Name + "]"))
				{
					_SetSelect(component);
				}
				GUILayout.EndHorizontal();
			}
		}
		if (value)
		{
			nest++;
			GameObject[] array2 = _GetChildGameObject(gameObj);
			foreach (GameObject gameObj2 in array2)
			{
				DumpGameObjectHierarchy(gameObj2, nest);
			}
		}
	}

	private GameObject[] _GetChildGameObject(GameObject gameObj)
	{
		List<GameObject> list = new List<GameObject>();
		foreach (Transform item in gameObj.transform)
		{
			list.Add(item.gameObject);
		}
		return list.OrderBy((GameObject obj) => obj.name).ToArray();
	}

	private Component[] _GetComponents(GameObject gameObj)
	{
		List<Component> list = new List<Component>();
		Component[] components = gameObj.GetComponents<Component>();
		foreach (Component component in components)
		{
			if (!(component == null))
			{
				list.Add(component);
			}
		}
		return list.ToArray();
	}

	private string _ValueToString(object obj, string name = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (obj == null)
		{
			return "null";
		}
		try
		{
			Type type = obj.GetType();
			if (type.IsArray)
			{
				Array array = (Array)obj;
				for (int i = 0; i < array.Length; i++)
				{
					stringBuilder.AppendLine();
					stringBuilder.Append('[');
					stringBuilder.Append(i.ToString());
					stringBuilder.Append("]: ");
					stringBuilder.Append(_ValueToString(array.GetValue(i)));
				}
			}
			else
			{
				stringBuilder.Append(obj.ToString());
			}
		}
		catch (Exception ex)
		{
			return stringBuilder.ToString() + "未対応です " + ex.Message;
		}
		return stringBuilder.ToString();
	}

	private ValueData[] _GetValueData(Component component)
	{
		List<ValueData> list = new List<ValueData>();
		Type type = component.GetType();
		BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
		FieldInfo[] fields = type.GetFields(bindingAttr);
		foreach (FieldInfo fieldInfo in fields)
		{
			object obj;
			try
			{
				obj = fieldInfo.GetValue(component);
			}
			catch (Exception)
			{
				obj = null;
			}
			list.Add(new ValueData(fieldInfo.Name, _ValueToString(obj)));
		}
		PropertyInfo[] properties = type.GetProperties(bindingAttr);
		foreach (PropertyInfo propertyInfo in properties)
		{
			object obj2;
			try
			{
				obj2 = propertyInfo.GetValue(component, null);
			}
			catch (Exception)
			{
				obj2 = null;
			}
			list.Add(new ValueData(propertyInfo.Name, _ValueToString(obj2)));
		}
		return list.ToArray();
	}

	private ValueData[] _GetStaticValueData(Type type)
	{
		List<ValueData> list = new List<ValueData>();
		BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
		FieldInfo[] fields = type.GetFields(bindingAttr);
		foreach (FieldInfo fieldInfo in fields)
		{
			object obj;
			try
			{
				obj = fieldInfo.GetValue(type);
			}
			catch (Exception)
			{
				obj = null;
			}
			list.Add(new ValueData(fieldInfo.Name, _ValueToString(obj)));
		}
		PropertyInfo[] properties = type.GetProperties(bindingAttr);
		foreach (PropertyInfo propertyInfo in properties)
		{
			object obj2;
			try
			{
				obj2 = propertyInfo.GetValue(type, null);
			}
			catch (Exception)
			{
				obj2 = null;
			}
			list.Add(new ValueData(propertyInfo.Name, _ValueToString(obj2)));
		}
		return list.ToArray();
	}

	private void ShowGameObject(Component component)
	{
		ValueData[] array = _GetValueData(component);
		if (array.Length > 0)
		{
			ValueData[] array2 = _GetValueData(component);
			foreach (ValueData valueData in array2)
			{
				string text = "\"" + valueData.name + "\": " + valueData.value;
				GUILayout.Label(text);
			}
		}
		else
		{
			GUILayout.Label("値がありません");
		}
	}

	private void ShowStaticGameObject(Type type)
	{
		ValueData[] array = _GetStaticValueData(type);
		if (array.Length > 0)
		{
			ValueData[] array2 = array;
			foreach (ValueData valueData in array2)
			{
				string text = "\"" + valueData.name + "\": " + valueData.value;
				GUILayout.Label(text);
			}
		}
		else
		{
			GUILayout.Label("値がありません");
		}
	}

	private GameObject[] _GetRootGameObjects()
	{
		return (from GameObject obj in UnityEngine.Object.FindObjectsOfType(typeof(GameObject))
			where obj.transform.parent == null
			orderby obj.name
			select obj).ToArray();
	}

	private void OnGUI()
	{
		DebugMenu.SetEnabledInput();
		float num = 320f;
		float num2 = (float)Screen.height / num;
		GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(num2, num2, 1f));
		bool flag = GUI.Button(new Rect(0f, 0f, 20f, 20f), string.Empty);
		opend ^= flag;
		if (flag)
		{
			DebugMenu.InputEnabled += (opend ? 1 : (-1));
		}
		if (!opend)
		{
			return;
		}
		if (GUI.Button(new Rect(20f, 0f, 20f, 20f), string.Empty))
		{
			if (Time.timeScale > 0f)
			{
				Time.timeScale = 0f;
			}
			else
			{
				Time.timeScale = 1f;
			}
		}
		float num3 = Camera.main.pixelWidth / Camera.main.pixelHeight;
		float num4 = (float)(Camera.main.pixelWidth / Camera.main.pixelHeight) * num;
		float num5 = 200f;
		float num6 = 5f;
		Rect screenRect = new Rect(num6, 25f, num * num3 - num6 - num6, 290f);
		Rect position = new Rect(screenRect.x - num6, screenRect.y - num6, screenRect.width + num6 + num6, screenRect.height + num6 + num6);
		GUI.Box(position, string.Empty);
		GUI.Box(position, string.Empty);
		GUILayout.BeginArea(screenRect);
		GUILayout.BeginHorizontal();
		scroll = GUILayout.BeginScrollView(scroll, GUILayout.Width(num5 - 10f), GUILayout.Height(screenRect.height));
		GameObject[] array = _GetRootGameObjects();
		foreach (GameObject gameObj in array)
		{
			DumpGameObjectHierarchy(gameObj);
		}
		foreach (Type item in monobeheaviour)
		{
			GUILayout.BeginHorizontal();
			if (GUILayout.Button("[static] " + item.Name))
			{
				_SetSelect(item);
			}
			GUILayout.EndHorizontal();
		}
		GUILayout.EndScrollView();
		if (selectComponent != null || selectStaticType != null)
		{
			selectObjectScroll = GUILayout.BeginScrollView(selectObjectScroll, GUILayout.Width(num4 - num5), GUILayout.Height(screenRect.height));
			if (selectComponent != null)
			{
				ShowGameObject(selectComponent);
			}
			else
			{
				ShowStaticGameObject(selectStaticType);
			}
			GUILayout.EndScrollView();
		}
		else
		{
			_ResetSelect();
		}
		GUILayout.EndHorizontal();
		GUILayout.EndArea();
	}

	private void _Dump()
	{
		DumpData dumpData = new DumpData();
		dumpData.rootObjects = Array.ConvertAll(_GetRootGameObjects(), (GameObject obj) => _DumpGameObject(obj));
		Debug.Log(JSONSerializer.Serialize(dumpData));
	}

	private GameObjectData _DumpGameObject(GameObject gameObj)
	{
		GameObjectData gameObjectData = new GameObjectData();
		gameObjectData.name = gameObj.name;
		gameObjectData.components = Array.ConvertAll(_GetComponents(gameObj), (Component component) => _DumpComponent(component));
		gameObjectData.childs = Array.ConvertAll(_GetChildGameObject(gameObj), (GameObject obj) => _DumpGameObject(obj));
		return gameObjectData;
	}

	private ComponentData _DumpComponent(Component component)
	{
		ComponentData componentData = new ComponentData();
		componentData.name = component.GetType().Name;
		componentData.values = _GetValueData(component);
		return componentData;
	}
}
