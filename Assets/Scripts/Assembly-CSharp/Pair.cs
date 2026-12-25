public class Pair<K, V>
{
	private K key;

	private V value;

	public K Key
	{
		get
		{
			return key;
		}
		set
		{
			key = value;
		}
	}

	public V Value
	{
		get
		{
			return value;
		}
		set
		{
			this.value = value;
		}
	}

	public Pair(K k, V v)
	{
		key = k;
		value = v;
	}
}
