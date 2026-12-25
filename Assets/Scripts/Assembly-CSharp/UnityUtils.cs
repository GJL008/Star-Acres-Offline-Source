using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class UnityUtils
{
	public static TObject InstantiateAsset<TObject>(string path) where TObject : UnityEngine.Object
	{
		UnityEngine.Object obj = Resources.Load(path, typeof(TObject));
		if ((bool)obj)
		{
			return (TObject)UnityEngine.Object.Instantiate(obj);
		}
		return (TObject)null;
	}

	public static void ResizeParticleSize(this GameObject obj)
	{
		ParticleSystem[] componentsInChildren = obj.GetComponentsInChildren<ParticleSystem>();
		Transform transform = obj.transform;
		ParticleSystem[] array = componentsInChildren;
		foreach (ParticleSystem particleSystem in array)
		{
			if (!(particleSystem == null))
			{
				particleSystem.transform.localScale = Vector3.one;
				Vector3 lossyScale = particleSystem.transform.lossyScale;
				float num = particleSystem.startSize * (lossyScale.x + lossyScale.y) / 2f;
				if (Mathf.Abs(particleSystem.startSize - num) > Mathf.Epsilon)
				{
					particleSystem.startSize = num;
				}
			}
		}
	}

	public static GameObject FindGameObject(string name, bool enforceExisting = false)
	{
		GameObject gameObject = GameObject.Find(name);
		if (enforceExisting && !gameObject)
		{
			string message = string.Format("The game object `{0}' not found on the scene.", name);
			throw new InvalidOperationException(message);
		}
		return gameObject;
	}

	public static UnityEngine.Object LoadAsset(string path, Type type, bool enforceExisting = false)
	{
		UnityEngine.Object obj = Resources.Load(path, type);
		if (enforceExisting && !obj)
		{
			string message = string.Format("The asset `{0}' not found in the Resources directory.", path);
			throw new InvalidOperationException(message);
		}
		return obj;
	}

	public static T LoadAsset<T>(string path, bool enforceExisting = false) where T : UnityEngine.Object
	{
		return (T)LoadAsset(path, typeof(T), enforceExisting);
	}

	public static T GetComponent<T>(this GameObject go, bool enforceExisting = false) where T : Component
	{
		T component = go.GetComponent<T>();
		if (enforceExisting && !component)
		{
			string message = string.Format("The component `{0}' not found in the game object `{1}'.", typeof(T), go);
			throw new InvalidOperationException(message);
		}
		return component;
	}

	public static T GetComponent<T>(this Component component, bool enforceExisting = false) where T : Component
	{
		return component.gameObject.GetComponent<T>(enforceExisting);
	}

	public static IEnumerable<GameObject> GameObjects<TSource>(this IEnumerable<TSource> source) where TSource : Component
	{
		return source.Select((TSource component) => component.gameObject);
	}

	public static IEnumerable<TResult> Components<TResult>(this IEnumerable<GameObject> source) where TResult : Component
	{
		return from item in source
			let component = item.GetComponent<TResult>()
			where component != null
			select component;
	}

	public static IEnumerable<TResult> Interfaces<TResult>(this GameObject go) where TResult : class, IComponentInterface
	{
		return from c in go.GetComponents(typeof(TResult))
			where c != null
			select c as TResult;
	}

	public static IEnumerable<TResult> Interfaces<TResult>(this Component component) where TResult : class, IComponentInterface
	{
		return from c in component.GetComponents(typeof(TResult))
			where c != null
			select c as TResult;
	}

	public static IEnumerable<TSource> Existing<TSource>(this IEnumerable<TSource> source) where TSource : UnityEngine.Object
	{
		return source.Where((TSource item) => item);
	}

	public static IEnumerable<GameObject> ActiveInHierarchy(this IEnumerable<GameObject> source)
	{
		return source.Where((GameObject item) => item.activeInHierarchy);
	}

	public static IEnumerable<GameObject> ActiveSelf(this IEnumerable<GameObject> source)
	{
		return source.Where((GameObject item) => item.activeSelf);
	}

	public static TSource ChooseOne<TSource>(this IEnumerable<TSource> source, System.Random random = null)
	{
		TSource[] array = source.ToArray();
		if (random != null)
		{
			return array[random.Next() % array.Length];
		}
		return array[UnityEngine.Random.Range(0, array.Length)];
	}

	public static YieldInstruction WaitForCoroutine(this MonoBehaviour self, YieldInstruction coroutine)
	{
		return self.InvokeAfterCoroutine(coroutine, () =>
		{
		});
	}

	public static YieldInstruction WaitAll(this MonoBehaviour self, IEnumerable<YieldInstruction> coroutines)
	{
		return self.WaitForCoroutine(self.StartCoroutine(WaitAllImpl(coroutines)));
	}

	public static YieldInstruction WaitAll(this MonoBehaviour self, params YieldInstruction[] coroutines)
	{
		return self.WaitAll((IEnumerable<YieldInstruction>)coroutines);
	}

	public static YieldInstruction WaitWhile(this MonoBehaviour self, Func<bool> condition)
	{
		return self.StartCoroutine(WaitWhile(condition));
	}

	public static YieldInstruction WaitUntil(this MonoBehaviour self, Func<bool> condition)
	{
		return self.WaitWhile(() => !condition());
	}

	public static YieldInstruction WaitUntilOrTimeout(this MonoBehaviour self, Func<bool> condition, float timeout, Action onTimeout)
	{
		return self.Retry(null, () => !condition(), null, timeout, onTimeout);
	}

	public static YieldInstruction InvokeAfterCoroutine(this MonoBehaviour self, YieldInstruction coroutine, Action action)
	{
		return self.StartCoroutine(InvokeAfter(coroutine, action));
	}

	public static YieldInstruction InvokeAfterSeconds(this MonoBehaviour self, float time, Action action)
	{
		return self.InvokeAfterCoroutine(new WaitForSeconds(time), action);
	}

	public static YieldInstruction InvokeWhile(this MonoBehaviour self, Func<bool> condition, Action action)
	{
		return self.StartCoroutine(InvokeWhile(condition, action));
	}

	public static YieldInstruction InvokeWhenever(this MonoBehaviour self, Func<bool> condition, Action action)
	{
		return self.StartCoroutine(InvokeWhenever(condition, action));
	}

	private static IEnumerator WaitWhile(Func<bool> condition)
	{
		while (condition())
		{
			yield return null;
		}
	}

	private static IEnumerator WaitAllImpl(IEnumerable<YieldInstruction> coroutines)
	{
		foreach (YieldInstruction coroutine in coroutines)
		{
			yield return coroutine;
		}
	}

	private static IEnumerator InvokeAfter(YieldInstruction yieldInstruction, Action action)
	{
		yield return yieldInstruction;
		action();
	}

	private static IEnumerator InvokeWhile(Func<bool> condition, Action action)
	{
		while (condition())
		{
			action();
			yield return null;
		}
	}

	private static IEnumerator InvokeWhenever(Func<bool> condition, Action action)
	{
		while (true)
		{
			if (condition())
			{
				action();
				while (condition())
				{
					yield return null;
				}
			}
			else
			{
				yield return null;
			}
		}
	}

	public static Coroutine Retry(this MonoBehaviour self, Action<Action<bool>> start, Func<bool> update, Func<bool> onRetry, float? timeout = null, Action onTimeout = null)
	{
		return self.StartCoroutine(Retry(start, update, onRetry, timeout, onTimeout));
	}

	public static Coroutine RetryUntilSuccess(this MonoBehaviour self, Action<Action<bool>> start, float? timeout = null, Action onTimeout = null)
	{
		return self.Retry(start, null, null, timeout, onTimeout);
	}

	public static Coroutine RetryWithRetryCount(this MonoBehaviour self, Action<Action<bool>> start, Func<bool> update, int retryCount, Action abortCallback = null, float? timeout = null, Action onTimeout = null)
	{
		int i = 0;
		return self.Retry(start, update, () =>
		{
			if (i < retryCount)
			{
				i++;
				return true;
			}
			if (abortCallback != null)
			{
				abortCallback();
			}
			return false;
		}, timeout, onTimeout);
	}

	private static IEnumerator Retry(Action<Action<bool>> start, Func<bool> update, Func<bool> onRetry, float? timeout = null, Action onTimeout = null)
	{
		string result = null;
		while (true)
		{
			float startTime = Time.time;
			if (start != null)
			{
				start((bool r) =>
				{
					result = r.ToString();
				});
			}
			while (true)
			{
				if (update != null && !update())
				{
					yield break;
				}
				if (timeout.HasValue && Time.time - startTime >= timeout.Value)
				{
					if (onTimeout != null)
					{
						onTimeout();
					}
					yield break;
				}
				if (result != null)
				{
					break;
				}
				yield return null;
			}
			if (result == bool.FalseString && (onRetry == null || onRetry()))
			{
				result = null;
				yield return null;
				continue;
			}
			break;
		}
	}
}
