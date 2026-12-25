using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public static class JSONSerializer
{
	public static T Deserialize<T>(string message) where T : new()
	{
		JSONInStream stream = new JSONInStream(message);
		return (T)DeserializeObject(stream, typeof(T));
	}

	public static string Serialize<T>(T message)
	{
		JSONOutStream jSONOutStream = new JSONOutStream();
		SerializeObject(jSONOutStream, typeof(T), message);
		return jSONOutStream.Serialize();
	}

	private static void SerializeObject(JSONOutStream stream, Type type, object message)
	{
		MethodInfo method = type.GetMethod("ToJSON");
		if (method != null)
		{
			method.Invoke(message, new object[1] { stream });
			return;
		}
		FieldInfo[] fields = type.GetFields();
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			switch (fieldInfo.FieldType.ToString())
			{
			case "System.String":
				stream.Content(fieldInfo.Name, (string)fieldInfo.GetValue(message));
				continue;
			case "System.Single":
				stream.Content(fieldInfo.Name, (float)fieldInfo.GetValue(message));
				continue;
			case "System.Int32":
				stream.Content(fieldInfo.Name, (int)fieldInfo.GetValue(message));
				continue;
			case "System.Int64":
				stream.Content(fieldInfo.Name, (long)fieldInfo.GetValue(message));
				continue;
			case "System.Boolean":
				stream.Content(fieldInfo.Name, (bool)fieldInfo.GetValue(message));
				continue;
			case "UnityEngine.Vector3":
				stream.Content(fieldInfo.Name, (Vector3)fieldInfo.GetValue(message));
				continue;
			case "UnityEngine.Quaternion":
				stream.Content(fieldInfo.Name, (Quaternion)fieldInfo.GetValue(message));
				continue;
			case "UnityEngine.Color":
				stream.Content(fieldInfo.Name, (Color)fieldInfo.GetValue(message));
				continue;
			case "UnityEngine.Rect":
				stream.Content(fieldInfo.Name, (Rect)fieldInfo.GetValue(message));
				continue;
			case "UnityEngine.Vector2":
				stream.Content(fieldInfo.Name, (Vector2)fieldInfo.GetValue(message));
				continue;
			}
			if (fieldInfo.FieldType.IsEnum)
			{
				stream.Content(fieldInfo.Name, fieldInfo.GetValue(message).ToString());
			}
			else if (fieldInfo.FieldType.IsGenericType)
			{
				Type type2 = fieldInfo.FieldType.GetGenericArguments()[0];
				Type typeFromHandle = typeof(List<>);
				Type type3 = typeFromHandle.MakeGenericType(type2);
				PropertyInfo property = type3.GetProperty("Count");
				PropertyInfo property2 = type3.GetProperty("Item");
				int num = (int)property.GetValue(fieldInfo.GetValue(message), new object[0]);
				stream.List(fieldInfo.Name);
				for (int j = 0; j < num; j++)
				{
					object value = property2.GetValue(fieldInfo.GetValue(message), new object[1] { j });
					SerializeListElement(stream, type2, value, j);
				}
				stream.End();
			}
			else if (fieldInfo.FieldType.IsArray)
			{
				object[] array2 = ToObjectArray((IEnumerable)fieldInfo.GetValue(message));
				stream.List(fieldInfo.Name);
				if (array2 != null && array2.Length > 0)
				{
					Type type4 = Type.GetTypeArray(array2)[0];
					for (int k = 0; k < array2.Length; k++)
					{
						object message2 = array2[k];
						SerializeListElement(stream, type4, message2, k);
					}
				}
				stream.End();
			}
			else
			{
				stream.Start(fieldInfo.Name);
				SerializeObject(stream, fieldInfo.FieldType, fieldInfo.GetValue(message));
				stream.End();
			}
		}
	}

	private static void SerializeListElement(JSONOutStream stream, Type type, object message, int i)
	{
		switch (type.ToString())
		{
		case "System.String":
			stream.Content(i, (string)message);
			return;
		case "System.Single":
			stream.Content(i, (float)message);
			return;
		case "System.Int32":
			stream.Content(i, (int)message);
			return;
		case "System.Boolean":
			stream.Content(i, (bool)message);
			return;
		case "UnityEngine.Vector3":
			stream.Content(i, (Vector3)message);
			return;
		case "UnityEngine.Quaternion":
			stream.Content(i, (Quaternion)message);
			return;
		case "UnityEngine.Color":
			stream.Content(i, (Color)message);
			return;
		case "UnityEngine.Rect":
			stream.Content(i, (Rect)message);
			return;
		case "UnityEngine.Vector2":
			stream.Content(i, (Vector2)message);
			return;
		}
		stream.Start(i);
		SerializeObject(stream, type, message);
		stream.End();
	}

	private static object DeserializeObject(JSONInStream stream, Type type)
	{
		MethodInfo method = type.GetMethod("FromJSON");
		if (method != null)
		{
			return method.Invoke(null, new object[1] { stream });
		}
		object obj = Activator.CreateInstance(type);
		FieldInfo[] fields = type.GetFields();
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			switch (fieldInfo.FieldType.ToString())
			{
			case "System.String":
				if (stream.Has(fieldInfo.Name))
				{
					string value9;
					stream.Content(fieldInfo.Name, out value9);
					fieldInfo.SetValue(obj, value9);
				}
				continue;
			case "System.Single":
				if (stream.Has(fieldInfo.Name))
				{
					float value4;
					stream.Content(fieldInfo.Name, out value4);
					fieldInfo.SetValue(obj, value4);
				}
				continue;
			case "System.Int32":
				if (stream.Has(fieldInfo.Name))
				{
					int value6;
					stream.Content(fieldInfo.Name, out value6);
					fieldInfo.SetValue(obj, value6);
				}
				continue;
			case "System.Boolean":
				if (stream.Has(fieldInfo.Name))
				{
					bool value2;
					stream.Content(fieldInfo.Name, out value2);
					fieldInfo.SetValue(obj, value2);
				}
				continue;
			case "UnityEngine.Vector3":
				if (stream.Has(fieldInfo.Name))
				{
					Vector3 value7;
					stream.Content(fieldInfo.Name, out value7);
					fieldInfo.SetValue(obj, value7);
				}
				continue;
			case "UnityEngine.Quaternion":
				if (stream.Has(fieldInfo.Name))
				{
					Quaternion value5;
					stream.Content(fieldInfo.Name, out value5);
					fieldInfo.SetValue(obj, value5);
				}
				continue;
			case "UnityEngine.Color":
				if (stream.Has(fieldInfo.Name))
				{
					Color value3;
					stream.Content(fieldInfo.Name, out value3);
					fieldInfo.SetValue(obj, value3);
				}
				continue;
			case "UnityEngine.Rect":
				if (stream.Has(fieldInfo.Name))
				{
					Rect value;
					stream.Content(fieldInfo.Name, out value);
					fieldInfo.SetValue(obj, value);
				}
				continue;
			case "UnityEngine.Vector2":
				if (stream.Has(fieldInfo.Name))
				{
					Vector2 value8;
					stream.Content(fieldInfo.Name, out value8);
					fieldInfo.SetValue(obj, value8);
				}
				continue;
			}
			if (!stream.Has(fieldInfo.Name))
			{
				continue;
			}
			if (fieldInfo.FieldType.IsEnum)
			{
				string value10;
				stream.Content(fieldInfo.Name, out value10);
				fieldInfo.SetValue(obj, Enum.Parse(fieldInfo.FieldType, value10));
			}
			else if (fieldInfo.FieldType.IsGenericType)
			{
				Type containedType = fieldInfo.FieldType.GetGenericArguments()[0];
				Type typeFromHandle = typeof(List<>);
				Type type2 = typeFromHandle.MakeGenericType(containedType);
				MethodInfo addMethod = type2.GetMethod("Add");
				object list = Activator.CreateInstance(type2);
				stream.List(fieldInfo.Name, (int num, JSONInStream stream2) =>
				{
					object obj2 = DeserializeListElement(stream2, containedType);
					addMethod.Invoke(list, new object[1] { obj2 });
				});
				fieldInfo.SetValue(obj, list);
			}
			else if (fieldInfo.FieldType.IsArray)
			{
				Type containedType2 = fieldInfo.FieldType.GetElementType();
				Type typeFromHandle2 = typeof(List<>);
				Type type3 = typeFromHandle2.MakeGenericType(containedType2);
				MethodInfo addMethod2 = type3.GetMethod("Add");
				MethodInfo method2 = type3.GetMethod("ToArray");
				object list2 = Activator.CreateInstance(type3);
				stream.List(fieldInfo.Name, (int num, JSONInStream stream2) =>
				{
					object obj2 = DeserializeListElement(stream2, containedType2);
					addMethod2.Invoke(list2, new object[1] { obj2 });
				});
				object value11 = method2.Invoke(list2, new object[0]);
				fieldInfo.SetValue(obj, value11);
			}
			else
			{
				stream.Start(fieldInfo.Name);
				object value12 = DeserializeObject(stream, fieldInfo.FieldType);
				stream.End();
				fieldInfo.SetValue(obj, value12);
			}
		}
		return obj;
	}

	private static object[] ToObjectArray(IEnumerable enumerableObject)
	{
		if (enumerableObject == null)
		{
			return null;
		}
		List<object> list = new List<object>();
		foreach (object item in enumerableObject)
		{
			list.Add(item);
		}
		return list.ToArray();
	}

	private static object DeserializeListElement(JSONInStream stream, Type type)
	{
		switch (type.ToString())
		{
		case "System.String":
		{
			string value9;
			stream.Content(0, out value9);
			return value9;
		}
		case "System.Single":
		{
			float value8;
			stream.Content(0, out value8);
			return value8;
		}
		case "System.Int32":
		{
			int value7;
			stream.Content(0, out value7);
			return value7;
		}
		case "System.Boolean":
		{
			bool value6;
			stream.Content(0, out value6);
			return value6;
		}
		case "UnityEngine.Vector3":
		{
			Vector3 value5;
			stream.Content(0, out value5);
			return value5;
		}
		case "UnityEngine.Quaternion":
		{
			Quaternion value4;
			stream.Content(0, out value4);
			return value4;
		}
		case "UnityEngine.Color":
		{
			Color value3;
			stream.Content(0, out value3);
			return value3;
		}
		case "UnityEngine.Rect":
		{
			Rect value2;
			stream.Content(0, out value2);
			return value2;
		}
		case "UnityEngine.Vector2":
		{
			Vector2 value;
			stream.Content(0, out value);
			return value;
		}
		default:
		{
			object result = DeserializeObject(stream, type);
			stream.End();
			return result;
		}
		}
	}
}
