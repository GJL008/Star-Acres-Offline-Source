using UnityEngine;

public class NcDetachParent : NcEffectBehaviour
{
	public bool m_bFollowParentTransform = true;

	public bool m_bParentHideToStartDestroy = true;

	public float m_fSmoothDestroyTime = 2f;

	public bool m_bDisableEmit = true;

	public bool m_bSmoothHide = true;

	protected bool m_bStartDetach;

	protected float m_fStartDestroyTime;

	protected GameObject m_ParentGameObject;

	protected NcTransformTool m_OriginalPos = new NcTransformTool();

	public void SetDestroyValue(bool bParentHideToStart, bool bStartDisableEmit, float fSmoothDestroyTime, bool bSmoothHide)
	{
		m_bParentHideToStartDestroy = bParentHideToStart;
		m_bDisableEmit = bStartDisableEmit;
		m_bSmoothHide = bSmoothHide;
		m_fSmoothDestroyTime = fSmoothDestroyTime;
	}

	private void Update()
	{
		if (!m_bStartDetach)
		{
			m_bStartDetach = true;
			if (base.transform.parent != null)
			{
				m_ParentGameObject = base.transform.parent.gameObject;
				NcDetachObject.Create(m_ParentGameObject, base.transform.gameObject);
			}
			GameObject rootInstanceEffect = NcEffectBehaviour.GetRootInstanceEffect();
			if (m_bFollowParentTransform)
			{
				m_OriginalPos.SetLocalTransform(base.transform);
				ChangeParent(rootInstanceEffect.transform, base.transform, false, null);
				m_OriginalPos.CopyToLocalTransform(base.transform);
			}
			else
			{
				ChangeParent(rootInstanceEffect.transform, base.transform, false, null);
			}
			if (!m_bParentHideToStartDestroy)
			{
				StartDestroy();
			}
		}
		if (0f < m_fStartDestroyTime)
		{
			if (0f < m_fSmoothDestroyTime)
			{
				if (m_bSmoothHide)
				{
					float num = 1f - (NcEffectBehaviour.GetEngineTime() - m_fStartDestroyTime) / m_fSmoothDestroyTime;
					if (num < 0f)
					{
						num = 0f;
					}
					Renderer[] componentsInChildren = base.transform.GetComponentsInChildren<Renderer>(true);
					foreach (Renderer renderer in componentsInChildren)
					{
						string materialColorName = NcEffectBehaviour.GetMaterialColorName(renderer.material);
						if (materialColorName != null)
						{
							Color color = renderer.material.GetColor(materialColorName);
							color.a = Mathf.Min(num, color.a);
							renderer.material.SetColor(materialColorName, color);
						}
					}
				}
				if (m_fStartDestroyTime + m_fSmoothDestroyTime < NcEffectBehaviour.GetEngineTime())
				{
					Object.Destroy(base.gameObject);
				}
			}
		}
		else if (m_bParentHideToStartDestroy && (m_ParentGameObject == null || !NcEffectBehaviour.IsActive(m_ParentGameObject)))
		{
			StartDestroy();
		}
		if (m_bFollowParentTransform && m_ParentGameObject != null && m_ParentGameObject.transform != null)
		{
			NcTransformTool ncTransformTool = new NcTransformTool();
			ncTransformTool.SetTransform(m_OriginalPos);
			ncTransformTool.AddTransform(m_ParentGameObject.transform);
			ncTransformTool.CopyToLocalTransform(base.transform);
		}
	}

	private void StartDestroy()
	{
		m_fStartDestroyTime = NcEffectBehaviour.GetEngineTime();
		if (m_bDisableEmit)
		{
			DisableEmit();
		}
	}

	public override void OnUpdateEffectSpeed(float fSpeedRate, bool bRuntime)
	{
		m_fSmoothDestroyTime /= fSpeedRate;
	}
}
