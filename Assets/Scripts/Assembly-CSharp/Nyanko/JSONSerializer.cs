using System.Globalization;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace Nyanko
{
	public static class JSONSerializer
	{
		private class Reader
		{
			private readonly string json;

			private readonly int jsonLength;

			private int index;

			public Reader(string json_)
			{
				json = json_;
				jsonLength = json.Length;
			}

			public int Position { get { return index; } }

            public void RequireProgress(int start)
            {
                if (index <= start || index > jsonLength)
                    throw new FormatException("Truncated game data");
            }

            public void SkipSpace()
			{
				while (index < jsonLength)
				{
					int num = json[index];
					if ((uint)num <= 32u)
					{
						index++;
						continue;
					}
					break;
				}
			}

			public void SkipSpaceOrColon()
			{
				while (index < jsonLength)
				{
					int num = json[index];
					if (num == 44 || (uint)num <= 32u)
					{
						index++;
						continue;
					}
					break;
				}
			}

			public void Skip(int n)
			{
				index += n;
			}

			public int Peek()
			{
				if (index < jsonLength)
				{
					return json[index];
				}
				return -1;
			}

			public int Read()
			{
				if (index < jsonLength)
				{
					return json[index++];
				}
				return -1;
			}

			public string ReadString()
			{
				SkipSpace();
				int num = index;
				StringBuilder stringBuilder = new StringBuilder();
				while (++index < jsonLength)
				{
					char c = json[index];
					switch (c)
					{
					case '\\':
						if (index + 1 >= jsonLength)
						{
							break;
						}
						c = json[++index];
						if (c != 'u')
						{
							if (c < decodeTable.Length)
							{
								stringBuilder.Append(decodeTable[(uint)c]);
							}
						}
						else
						{
							stringBuilder.Append((char)Convert.ToInt32(json.Substring(index + 1, 4), 16));
							index += 4;
						}
						continue;
					case '"':
						index++;
						break;
					default:
						stringBuilder.Append(c);
						continue;
					}
					break;
				}
				return stringBuilder.ToString();
			}

			public string ReadValue()
			{
				SkipSpace();
				int num = index;
				do
				{
					int num2 = json[index];
					if (num2 == 44 || num2 == 93 || num2 == 125 || num2 == 58 || (uint)num2 <= 32u)
					{
						break;
					}
					index++;
				}
				while (index < jsonLength);
				return json.Substring(num, index - num);
			}

			public List<int> ReadIntList()
			{
				List<int> list = new List<int>();
				SkipSpace();
				Skip(1);
				int num = index;
				do
				{
					switch ((int)json[index++])
					{
					case 44:
						list.Add(int.Parse(json.Substring(num, index - num - 1)));
						num = index;
						continue;
					case 93:
					{
						int num2 = index - num - 1;
						if (num2 > 0)
						{
							list.Add(int.Parse(json.Substring(num, num2)));
						}
						break;
					}
					default:
						continue;
					}
					break;
				}
				while (index < jsonLength);
				return list;
			}
		}

		private delegate void SerializeDelegate(object obj, StringBuilder sb);

		private delegate object DeserializeDelegate(Reader reader);

		private const BindingFlags fieldBindingFlags = BindingFlags.Instance | BindingFlags.Public;

		private const char escape = '\\';

		private static readonly Dictionary<Type, SerializeDelegate> fixedSerializeType;

		private static readonly Dictionary<Type, DeserializeDelegate> fixedDeserializeType;

		private static readonly char[] encodeTable;

		private static readonly char[] decodeTable;

		private static Dictionary<Type, Dictionary<string, FieldInfo>> cacheType2FiledTable;

		static JSONSerializer()
		{
			fixedSerializeType = new Dictionary<Type, SerializeDelegate>();
			fixedDeserializeType = new Dictionary<Type, DeserializeDelegate>();
			encodeTable = new char[128];
			decodeTable = new char[128];
			cacheType2FiledTable = new Dictionary<Type, Dictionary<string, FieldInfo>>();
			fixedSerializeType.Add(typeof(string), StringSerialize);
			fixedSerializeType.Add(typeof(float), DefaultSerialize);
			fixedSerializeType.Add(typeof(int), DefaultSerialize);
			fixedSerializeType.Add(typeof(long), DefaultSerialize);
			fixedSerializeType.Add(typeof(bool), ToLowerSerialize);
			fixedSerializeType.Add(typeof(Vector2), Vector2Serialize);
			fixedSerializeType.Add(typeof(Vector3), Vector3Serialize);
			fixedSerializeType.Add(typeof(Vector4), Vector4Serialize);
			fixedSerializeType.Add(typeof(Quaternion), QuaternionSerialize);
			fixedSerializeType.Add(typeof(Color), ColorSerialize);
			fixedSerializeType.Add(typeof(Rect), RectSerialize);
			fixedSerializeType.Add(typeof(List<int>), IntListSerialize);
			fixedSerializeType.Add(typeof(int[]), IntArraySerialize);
			fixedDeserializeType.Add(typeof(string), StringDeserialize);
			fixedDeserializeType.Add(typeof(float), SingleDeserialize);
			fixedDeserializeType.Add(typeof(int), Int32Deserialize);
			fixedDeserializeType.Add(typeof(long), Int64Deserialize);
			fixedDeserializeType.Add(typeof(bool), BoolDeserialize);
			fixedDeserializeType.Add(typeof(Vector2), Vector2Deserialize);
			fixedDeserializeType.Add(typeof(Vector3), Vector3Deserialize);
			fixedDeserializeType.Add(typeof(Vector4), Vector4Deserialize);
			fixedDeserializeType.Add(typeof(Quaternion), QuaternionDeserialize);
			fixedDeserializeType.Add(typeof(Color), ColorDeserialize);
			fixedDeserializeType.Add(typeof(Rect), RectDeserialize);
			fixedDeserializeType.Add(typeof(List<int>), IntListDeserialize);
			fixedDeserializeType.Add(typeof(int[]), IntArrayDeserialize);
			encodeTable[34] = '"';
			encodeTable[92] = '\\';
			encodeTable[47] = '/';
			encodeTable[8] = 'b';
			encodeTable[12] = 'f';
			encodeTable[10] = 'n';
			encodeTable[13] = 'r';
			encodeTable[9] = 't';
			for (int i = 0; i < encodeTable.Length; i++)
			{
				decodeTable[(uint)encodeTable[i]] = (char)i;
			}
		}

		private static void DefaultSerialize(object obj, StringBuilder sb)
		{
			sb.Append(obj is float number ? number.ToString("R", CultureInfo.InvariantCulture) : Convert.ToString(obj, CultureInfo.InvariantCulture));
		}

		private static void StringSerialize(object obj, StringBuilder sb)
		{
			sb.Append('"');
			string text = obj.ToString();
			foreach (char c in text)
			{
				if ((' ' <= c && c <= '!') || ('#' <= c && c <= '[') || ']' <= c)
				{
					sb.Append(c);
				}
				else if ('\0' <= c && c < encodeTable.Length && encodeTable[(uint)c] != 0)
				{
					sb.Append('\\');
					sb.Append(encodeTable[(uint)c]);
				}
				else
				{
					sb.Append(string.Format("\\u{0,4:X4}", (int)c));
				}
			}
			sb.Append('"');
		}

		private static void ToLowerSerialize(object obj, StringBuilder sb)
		{
			sb.Append(obj.ToString().ToLowerInvariant());
		}

		private static void Vector2Serialize(object obj, StringBuilder sb)
		{
			Vector2 vector = (Vector2)obj;
			sb.Append('[');
			sb.Append(vector.x.ToString("R", CultureInfo.InvariantCulture));
			sb.Append(',');
			sb.Append(vector.y.ToString("R", CultureInfo.InvariantCulture));
			sb.Append(']');
		}

		private static void Vector3Serialize(object obj, StringBuilder sb)
		{
			Vector3 vector = (Vector3)obj;
			sb.Append('[');
			sb.Append(vector.x.ToString("R", CultureInfo.InvariantCulture));
			sb.Append(',');
			sb.Append(vector.y.ToString("R", CultureInfo.InvariantCulture));
			sb.Append(',');
			sb.Append(vector.z.ToString("R", CultureInfo.InvariantCulture));
			sb.Append(']');
		}

		private static void Vector4Serialize(object obj, StringBuilder sb)
		{
			Vector4 vector = (Vector4)obj;
			sb.Append('[');
			sb.Append(vector.x.ToString("R", CultureInfo.InvariantCulture));
			sb.Append(',');
			sb.Append(vector.y.ToString("R", CultureInfo.InvariantCulture));
			sb.Append(',');
			sb.Append(vector.z.ToString("R", CultureInfo.InvariantCulture));
			sb.Append(',');
			sb.Append(vector.w.ToString("R", CultureInfo.InvariantCulture));
			sb.Append(']');
		}

		private static void QuaternionSerialize(object obj, StringBuilder sb)
		{
			Quaternion quaternion = (Quaternion)obj;
			sb.Append('[');
			sb.Append(quaternion.x.ToString("R", CultureInfo.InvariantCulture));
			sb.Append(',');
			sb.Append(quaternion.y.ToString("R", CultureInfo.InvariantCulture));
			sb.Append(',');
			sb.Append(quaternion.z.ToString("R", CultureInfo.InvariantCulture));
			sb.Append(',');
			sb.Append(quaternion.w.ToString("R", CultureInfo.InvariantCulture));
			sb.Append(']');
		}

		private static void ColorSerialize(object obj, StringBuilder sb)
		{
			Color color = (Color)obj;
			sb.Append('[');
			sb.Append(color.r.ToString("R", CultureInfo.InvariantCulture));
			sb.Append(',');
			sb.Append(color.g.ToString("R", CultureInfo.InvariantCulture));
			sb.Append(',');
			sb.Append(color.b.ToString("R", CultureInfo.InvariantCulture));
			sb.Append(',');
			sb.Append(color.a.ToString("R", CultureInfo.InvariantCulture));
			sb.Append(']');
		}

		private static void RectSerialize(object obj, StringBuilder sb)
		{
			Rect rect = (Rect)obj;
			sb.Append('[');
			sb.Append(rect.x.ToString("R", CultureInfo.InvariantCulture));
			sb.Append(',');
			sb.Append(rect.y.ToString("R", CultureInfo.InvariantCulture));
			sb.Append(',');
			sb.Append(rect.width.ToString("R", CultureInfo.InvariantCulture));
			sb.Append(',');
			sb.Append(rect.height.ToString("R", CultureInfo.InvariantCulture));
			sb.Append(']');
		}

		private static void IntListSerialize(object obj, StringBuilder sb)
		{
			List<int> list = (List<int>)obj;
			sb.Append('[');
			if (list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (i > 0)
					{
						sb.Append(',');
					}
					sb.Append(list[i]);
				}
			}
			sb.Append(']');
		}

		private static void IntArraySerialize(object obj, StringBuilder sb)
		{
			int[] array = (int[])obj;
			sb.Append('[');
			if (array.Length > 0)
			{
				for (int i = 0; i < array.Length; i++)
				{
					if (i > 0)
					{
						sb.Append(',');
					}
					sb.Append(array[i]);
				}
			}
			sb.Append(']');
		}

		private static void ArraySerialize(object obj, StringBuilder sb)
		{
			Array array = (Array)obj;
			sb.Append('[');
			int length = array.Length;
			if (length > 0)
			{
				Type type = array.GetValue(0).GetType();
				for (int i = 0; i < length; i++)
				{
					if (i > 0)
					{
						sb.Append(',');
					}
					_Serialize(type, array.GetValue(i), sb);
				}
			}
			sb.Append(']');
		}

		public static string Serialize<T>(T obj)
		{
			StringBuilder stringBuilder = new StringBuilder();
			_Serialize(typeof(T), obj, stringBuilder);
			return stringBuilder.ToString();
		}

		private static void _Serialize(Type type, object obj, StringBuilder sb)
		{
			if (obj == null)
			{
				sb.Append("null");
				return;
			}
			SerializeDelegate value;
			if (fixedSerializeType.TryGetValue(type, out value))
			{
				value(obj, sb);
				return;
			}
			if (type.IsEnum)
			{
				StringSerialize(obj, sb);
				return;
			}
			if (type.IsArray)
			{
				Array array = (Array)obj;
				sb.Append('[');
				int length = array.Length;
				if (length > 0)
				{
					Type elementType = type.GetElementType();
					for (int i = 0; i < length; i++)
					{
						if (i > 0)
						{
							sb.Append(',');
						}
						_Serialize(elementType, array.GetValue(i), sb);
					}
				}
				sb.Append(']');
				return;
			}
			if (type.IsGenericType)
			{
				Type[] genericArguments = type.GetGenericArguments();
				if (genericArguments.Length == 1)
				{
					Type type2 = genericArguments[0];
					Type type3 = typeof(List<>).MakeGenericType(type2);
					int num = (int)type3.GetProperty("Count").GetValue(obj, new object[0]);
					sb.Append('[');
					if (num > 0)
					{
						PropertyInfo property = type3.GetProperty("Item");
						for (int j = 0; j < num; j++)
						{
							if (j > 0)
							{
								sb.Append(',');
							}
							_Serialize(type2, property.GetValue(obj, new object[1] { j }), sb);
						}
					}
					sb.Append(']');
				}
				else if (genericArguments.Length == 2)
				{
					Type type4 = genericArguments[0];
					Type type5 = genericArguments[1];
					Type typeFromHandle = typeof(Dictionary<, >);
					Type type6 = typeFromHandle.MakeGenericType(type4, type5);
					object obj2 = type6.GetMethod("GetEnumerator").Invoke(obj, new object[0]);
					Type typeFromHandle2 = typeof(IEnumerator);
					MethodInfo method = typeFromHandle2.GetMethod("MoveNext");
					PropertyInfo property2 = typeFromHandle2.GetProperty("Current");
					Type type7 = typeof(KeyValuePair<, >).MakeGenericType(type4, type5);
					PropertyInfo property3 = type7.GetProperty("Key");
					PropertyInfo property4 = type7.GetProperty("Value");
					MethodInfo method2 = typeof(IEnumerator).GetMethod("Reset");
					method2.Invoke(obj2, null);
					bool flag = true;
					sb.Append('{');
					while ((bool)method.Invoke(obj2, null))
					{
						if (!flag)
						{
							sb.Append(',');
						}
						else
						{
							flag = false;
						}
						object value2 = property2.GetValue(obj2, new object[0]);
						_Serialize(type4, property3.GetValue(value2, new object[0]), sb);
						sb.Append(':');
						_Serialize(type5, property4.GetValue(value2, new object[0]), sb);
					}
					sb.Append('}');
				}
				else
				{
					sb.Append("{}");
				}
				return;
			}
			sb.Append('{');
			bool flag2 = true;
			FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public);
			foreach (FieldInfo fieldInfo in fields)
			{
				if (!flag2)
				{
					sb.Append(",\"");
				}
				else
				{
					flag2 = false;
					sb.Append('"');
				}
				sb.Append(fieldInfo.Name);
				sb.Append("\":");
				_Serialize(fieldInfo.FieldType, fieldInfo.GetValue(obj), sb);
			}
			sb.Append('}');
		}

		private static object StringDeserialize(Reader reader)
		{
			return reader.ReadString();
		}

		private static object SingleDeserialize(Reader reader)
		{
			return float.Parse(reader.ReadValue(), NumberStyles.Float, CultureInfo.InvariantCulture);
		}

		private static object Int32Deserialize(Reader reader)
		{
			return int.Parse(reader.ReadValue());
		}

		private static object Int64Deserialize(Reader reader)
		{
			return long.Parse(reader.ReadValue());
		}

		private static object BoolDeserialize(Reader reader)
		{
			reader.SkipSpace();
			switch (reader.Peek())
			{
			case 116:
				reader.Skip(4);
				return true;
			case 102:
				reader.Skip(5);
				return false;
			default:
				return false;
			}
		}

		private static object Vector2Deserialize(Reader reader)
		{
			reader.SkipSpace();
			reader.Skip(1);
			float x = float.Parse(reader.ReadValue(), NumberStyles.Float, CultureInfo.InvariantCulture);
			reader.SkipSpaceOrColon();
			float y = float.Parse(reader.ReadValue(), NumberStyles.Float, CultureInfo.InvariantCulture);
			reader.SkipSpace();
			reader.Skip(1);
			return new Vector2(x, y);
		}

		private static object Vector3Deserialize(Reader reader)
		{
			reader.SkipSpace();
			reader.Skip(1);
			float x = float.Parse(reader.ReadValue(), NumberStyles.Float, CultureInfo.InvariantCulture);
			reader.SkipSpaceOrColon();
			float y = float.Parse(reader.ReadValue(), NumberStyles.Float, CultureInfo.InvariantCulture);
			reader.SkipSpaceOrColon();
			float z = float.Parse(reader.ReadValue(), NumberStyles.Float, CultureInfo.InvariantCulture);
			reader.SkipSpace();
			reader.Skip(1);
			return new Vector3(x, y, z);
		}

		private static object Vector4Deserialize(Reader reader)
		{
			reader.SkipSpace();
			reader.Skip(1);
			float x = float.Parse(reader.ReadValue(), NumberStyles.Float, CultureInfo.InvariantCulture);
			reader.SkipSpaceOrColon();
			float y = float.Parse(reader.ReadValue(), NumberStyles.Float, CultureInfo.InvariantCulture);
			reader.SkipSpaceOrColon();
			float z = float.Parse(reader.ReadValue(), NumberStyles.Float, CultureInfo.InvariantCulture);
			reader.SkipSpaceOrColon();
			float w = float.Parse(reader.ReadValue(), NumberStyles.Float, CultureInfo.InvariantCulture);
			reader.SkipSpace();
			reader.Skip(1);
			return new Vector4(x, y, z, w);
		}

		private static object QuaternionDeserialize(Reader reader)
		{
			reader.SkipSpace();
			reader.Skip(1);
			float x = float.Parse(reader.ReadValue(), NumberStyles.Float, CultureInfo.InvariantCulture);
			reader.SkipSpaceOrColon();
			float y = float.Parse(reader.ReadValue(), NumberStyles.Float, CultureInfo.InvariantCulture);
			reader.SkipSpaceOrColon();
			float z = float.Parse(reader.ReadValue(), NumberStyles.Float, CultureInfo.InvariantCulture);
			reader.SkipSpaceOrColon();
			float w = float.Parse(reader.ReadValue(), NumberStyles.Float, CultureInfo.InvariantCulture);
			reader.SkipSpace();
			reader.Skip(1);
			return new Quaternion(x, y, z, w);
		}

		private static object ColorDeserialize(Reader reader)
		{
			reader.SkipSpace();
			reader.Skip(1);
			float r = float.Parse(reader.ReadValue(), NumberStyles.Float, CultureInfo.InvariantCulture);
			reader.SkipSpaceOrColon();
			float g = float.Parse(reader.ReadValue(), NumberStyles.Float, CultureInfo.InvariantCulture);
			reader.SkipSpaceOrColon();
			float b = float.Parse(reader.ReadValue(), NumberStyles.Float, CultureInfo.InvariantCulture);
			reader.SkipSpaceOrColon();
			float a = float.Parse(reader.ReadValue(), NumberStyles.Float, CultureInfo.InvariantCulture);
			reader.SkipSpace();
			reader.Skip(1);
			return new Color(r, g, b, a);
		}

		private static object RectDeserialize(Reader reader)
		{
			reader.SkipSpace();
			reader.Skip(1);
			float left = float.Parse(reader.ReadValue(), NumberStyles.Float, CultureInfo.InvariantCulture);
			reader.SkipSpaceOrColon();
			float top = float.Parse(reader.ReadValue(), NumberStyles.Float, CultureInfo.InvariantCulture);
			reader.SkipSpaceOrColon();
			float width = float.Parse(reader.ReadValue(), NumberStyles.Float, CultureInfo.InvariantCulture);
			reader.SkipSpaceOrColon();
			float height = float.Parse(reader.ReadValue(), NumberStyles.Float, CultureInfo.InvariantCulture);
			reader.SkipSpace();
			reader.Skip(1);
			return new Rect(left, top, width, height);
		}

		private static object IntListDeserialize(Reader reader)
		{
			return reader.ReadIntList();
		}

		private static object IntArrayDeserialize(Reader reader)
		{
			return reader.ReadIntList().ToArray();
		}

		private static object _Deserialize(Type type, Reader reader)
		{
			reader.SkipSpace();
			int num = reader.Peek();
			if (num == 110)
			{
				reader.Skip(4);
				return null;
			}
			DeserializeDelegate value;
			if (fixedDeserializeType.TryGetValue(type, out value))
			{
				return value(reader);
			}
			if (type.IsEnum)
			{
				return Enum.Parse(type, (string)StringDeserialize(reader));
			}
			switch (num)
			{
			case 91:
				reader.Skip(1);
				if (type.IsGenericType)
				{
					Type[] genericArguments2 = type.GetGenericArguments();
					if (genericArguments2.Length == 1)
					{
						Type type5 = genericArguments2[0];
						Type typeFromHandle2 = typeof(List<>);
						Type type6 = typeFromHandle2.MakeGenericType(type5);
						MethodInfo method2 = type6.GetMethod("Add");
						object obj5 = Activator.CreateInstance(type6);
						while (reader.Peek() != 93)
						{
							int start = reader.Position;
                        if (reader.Peek() < 0) throw new FormatException("Missing collection terminator");
                        object obj6 = _Deserialize(type5, reader);
                        reader.RequireProgress(start);
							method2.Invoke(obj5, new object[1] { obj6 });
							reader.SkipSpace();
							if (reader.Peek() == 44)
							{
								reader.Skip(1);
							}
						}
						reader.Read();
						return obj5;
					}
					return null;
				}
				if (type.IsArray)
				{
					Type elementType = type.GetElementType();
					Type typeFromHandle3 = typeof(List<>);
					Type type7 = typeFromHandle3.MakeGenericType(elementType);
					MethodInfo method3 = type7.GetMethod("Add");
					MethodInfo method4 = type7.GetMethod("ToArray");
					object obj7 = Activator.CreateInstance(type7);
					while (reader.Peek() != 93)
					{
						int start = reader.Position;
                        if (reader.Peek() < 0) throw new FormatException("Missing collection terminator");
                        object obj8 = _Deserialize(elementType, reader);
                        reader.RequireProgress(start);
						method3.Invoke(obj7, new object[1] { obj8 });
						reader.SkipSpace();
						if (reader.Peek() == 44)
						{
							reader.Skip(1);
						}
					}
					reader.Read();
					return method4.Invoke(obj7, new object[0]);
				}
				_SkipElement(reader);
				return null;
			case 123:
			{
				if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Dictionary<, >))
				{
					reader.Skip(1);
					Type[] genericArguments = type.GetGenericArguments();
					Type type2 = genericArguments[0];
					Type type3 = genericArguments[1];
					Type typeFromHandle = typeof(Dictionary<, >);
					Type type4 = typeFromHandle.MakeGenericType(type2, type3);
					MethodInfo method = type4.GetMethod("Add");
					object obj = Activator.CreateInstance(type4);
					while (reader.Peek() != 125)
					{
						int start = reader.Position;
                        if (reader.Peek() < 0) throw new FormatException("Missing collection terminator");
                        object obj2 = _Deserialize(type2, reader);
                        reader.RequireProgress(start);
						reader.Skip(1);
						object obj3 = _Deserialize(type3, reader);
						method.Invoke(obj, new object[2] { obj2, obj3 });
						if (reader.Peek() == 44)
						{
							reader.Skip(1);
						}
					}
					reader.Read();
					return obj;
				}
				object obj4 = Activator.CreateInstance(type);
				Dictionary<string, FieldInfo> value2;
				if (!cacheType2FiledTable.TryGetValue(type, out value2))
				{
					value2 = new Dictionary<string, FieldInfo>();
					FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public);
					foreach (FieldInfo fieldInfo in fields)
					{
						value2.Add(fieldInfo.Name, fieldInfo);
					}
					cacheType2FiledTable[type] = value2;
				}
				reader.Skip(1);
				reader.SkipSpace();
				while ((num = reader.Peek()) != 125 && num != -1)
				{
					if (num != 34) throw new FormatException("Invalid field");
                    string key = reader.ReadString();
                    reader.SkipSpace();
                    if (reader.Read() != 58) throw new FormatException("Missing field separator");
					FieldInfo value3;
					if (value2.TryGetValue(key, out value3))
					{
						value3.SetValue(obj4, _Deserialize(value3.FieldType, reader));
					}
					else
					{
						_SkipElement(reader);
					}
					reader.SkipSpace();
					if (reader.Peek() == 44)
					{
						reader.Skip(1);
					}
					reader.SkipSpace();
				}
				if (reader.Read() != 125) throw new FormatException("Unclosed object");
				return obj4;
			}
			default:
				Debug.Log("オブジェクトの先頭が { でも null のどちらでもありません");
				return null;
			}
		}

		private static void _SkipElement(Reader reader)
		{
			reader.SkipSpace();
			switch (reader.Peek())
			{
			case 91:
			case 123:
			{
				int num2 = 0;
				int num3 = 0;
				int num;
				do
				{
					num = reader.Read();
					switch (num)
					{
					case 91:
						num3++;
						break;
					case 123:
						num2++;
						break;
					case 93:
						num3--;
						break;
					case 125:
						num2--;
						break;
					case 34:
						do
						{
							num = reader.Read();
							if (num == 92)
							{
								reader.Read();
							}
						}
						while (num != 34 && num != -1);
						break;
					}
				}
				while (num != -1 && (num2 != 0 || num3 != 0));
				return;
			}
			case 110:
			case 116:
				reader.Skip(4);
				return;
			case 102:
				reader.Skip(5);
				return;
			case 34:
			{
				reader.Skip(1);
				int num;
				do
				{
					num = reader.Read();
					if (num == 92)
					{
						reader.Read();
					}
				}
				while (num != -1 && num != 34);
				return;
			}
			}
			while (true)
			{
				switch (reader.Peek())
				{
				case 34:
					_SkipElement(reader);
					break;
				case -1:
				case 44:
				case 58:
				case 93:
				case 125:
					return;
				default:
					reader.Skip(1);
					break;
				}
			}
		}

		public static T Deserialize<T>(string json) where T : new()
		{
			Reader reader = new Reader(json);
			try
            {
                T result = (T)_Deserialize(typeof(T), reader);
                reader.SkipSpace();
                if (typeof(T) == typeof(SaveDataModel) && reader.Position != json.Length)
                    throw new FormatException("Incomplete or extra save data");
                return result;
            }
            finally { cacheType2FiledTable.Clear(); }
		}
	}
}
