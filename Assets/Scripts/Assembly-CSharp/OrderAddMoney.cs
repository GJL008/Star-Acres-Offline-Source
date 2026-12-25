using System;
using System.Collections;
using UnityEngine;

public class OrderAddMoney : MonoBehaviour
{
	public static OrderAddMoney sInstance;

	public GameObject m_MoneyFrontNormal;

	public TextMeshHelper m_MoneyCount;

	public GameObject m_MoneyFrontCampaign;

	public TextMeshHelper m_MoneyCountCampaign;

	[SerializeField]
	public GameObject[] m_Coins;

	[SerializeField]
	public GameObject[] m_Billings;

	public GameObject m_Billing;

	[SerializeField]
	public GameObject[] m_BillingParticles;

	[SerializeField]
	public GameObject[] m_OneShotParticles;

	[SerializeField]
	public GameObject m_Spark;

	public bool m_AlreadyAddMoneyFlag;

	private void Awake()
	{
		sInstance = this;
	}

	private void ViewMoneyCounterPos()
	{
		if (Singleton<DialogManager>.I.ForefrontPanel.name == "DialogShopOrder")
		{
			Singleton<DialogManager>.I.RepositionMoneyUI(true);
		}
	}

	public void ResetMoneyCounterPos()
	{
	}

	public bool AddMoneyCounter()
	{
		if (m_AlreadyAddMoneyFlag)
		{
			return false;
		}
		m_AlreadyAddMoneyFlag = true;
		int num = 0;
		num = (EventController.IS_COIN_INCREASE_CAMPAIGN ? ShopOrderManager.sInstance.GetCampaignOrderMoney() : ((EventController.IS_ORDER_REWARD_BONUS_EVENT && EventController.IsOrderRewardBonusEvent(ShopOrderManager.sInstance.m_SelectOrderId)) ? ShopOrderManager.sInstance.GetCampaignOrderMoney() : ((!ShopOrderDialog.sInstance.IsOrderEventCharacter()) ? ShopOrderManager.sInstance.GetOrderMoney() : ShopOrderManager.sInstance.GetSpecialGuestOrderMoney())));
		PlayerController.AddDummyMoney(num);
		Transform transform = UIController.sInstance.m_CoinIcon.transform;
		transform.GetComponent<Animation>().Play("CoinShake");
		return true;
	}

	public void IncreamentBonusCoin()
	{
		int orderMoney = ShopOrderManager.sInstance.GetOrderMoney();
		int num = ShopOrderManager.sInstance.GetCampaignOrderMoney();
		if (ShopOrderDialog.sInstance.IsOrderEventCharacter())
		{
			num = ShopOrderManager.sInstance.GetSpecialGuestOrderMoney();
		}
		Action onComplete = () =>
		{
			m_MoneyCountCampaign.text = m_MoneyCount.text;
			m_MoneyFrontNormal.SetActive(false);
			m_MoneyFrontCampaign.SetActive(true);
			m_Billing.SetActive(true);
			EL_Singleton<SoundManager>.GetInstance()._Play(SoundManager.SE.CoinUp, false, 0);
			Debug.Log("Parent is " + base.transform.parent.gameObject.activeSelf);
			if (base.transform.gameObject.activeSelf)
			{
				EnableParticleAnimation();
			}
			GetComponent<MeshRenderer>().enabled = false;
			PlayCoinVibrate();
		};
		m_MoneyCountCampaign.GetComponent<TextMesh>().characterSize = ((num > 99999) ? 16 : ((num > 9999) ? 16 : ((num <= 999) ? 16 : 16)));
		m_MoneyCount.GetComponent<TextMesh>().characterSize = ((num > 99999) ? 16 : ((num > 9999) ? 16 : ((num <= 999) ? 16 : 16)));
		UIController.SetCountText(m_MoneyCountCampaign, 10f, orderMoney, num, null, null, 0f);
		UIController.SetCountText(m_MoneyCount, 10f, orderMoney, num, onComplete, EmitOneShotParticle, 5f);
	}

	public void ResetAnimation()
	{
		m_Billing.GetComponent<Animation>().Stop("Billing_rotation");
		m_Billing.SetActive(false);
		GameObject[] coins = m_Coins;
		foreach (GameObject gameObject in coins)
		{
			gameObject.GetComponent<Animation>().Stop(gameObject.name + "_Vibrate");
		}
		m_MoneyFrontNormal.SetActive(true);
		m_MoneyFrontCampaign.SetActive(false);
		GameObject[] billings = m_Billings;
		foreach (GameObject gameObject2 in billings)
		{
			gameObject2.transform.localRotation = Quaternion.Euler(Vector3.zero);
		}
		base.transform.rotation = Quaternion.Euler(Vector3.zero);
		GetComponent<MeshRenderer>().enabled = true;
		GameObject[] billingParticles = m_BillingParticles;
		foreach (GameObject gameObject3 in billingParticles)
		{
			LegacyParticleEmitter component = gameObject3.GetComponent<LegacyParticleEmitter>();
			component.emit = false;
		}
		GameObject[] oneShotParticles = m_OneShotParticles;
		foreach (GameObject gameObject4 in oneShotParticles)
		{
			LegacyParticleEmitter component2 = gameObject4.GetComponent<LegacyParticleEmitter>();
			component2.emit = false;
		}
		if (m_Spark != null)
		{
			LegacyParticleEmitter component3 = m_Spark.GetComponent<LegacyParticleEmitter>();
			component3.emit = false;
		}
	}

	public void EnableParticleAnimation()
	{
		if (base.transform.parent.gameObject.activeSelf)
		{
			GameObject[] billingParticles = m_BillingParticles;
			foreach (GameObject gameObject in billingParticles)
			{
				LegacyParticleEmitter component = gameObject.GetComponent<LegacyParticleEmitter>();
				component.emit = true;
				component.Emit();
			}
			StartCoroutine(DelayStopParticleAnimation(1.2f, m_BillingParticles));
		}
	}

	public IEnumerator DelayStopParticleAnimation(float DelayTime, GameObject[] particles)
	{
		for (float time = 0f; time < DelayTime; time += Time.deltaTime)
		{
			yield return null;
		}
		foreach (GameObject obj in particles)
		{
			LegacyParticleEmitter emitter = obj.GetComponent<LegacyParticleEmitter>();
			emitter.emit = false;
		}
	}

	public void EmitOneShotParticle()
	{
		if (base.transform.parent.gameObject.activeSelf)
		{
			GameObject[] oneShotParticles = m_OneShotParticles;
			foreach (GameObject gameObject in oneShotParticles)
			{
				LegacyParticleEmitter component = gameObject.GetComponent<LegacyParticleEmitter>();
				component.emit = true;
				component.Emit();
			}
			StartCoroutine(DelayStopParticleAnimation(1f, m_OneShotParticles));
		}
	}

	public void PlayBillingRotate()
	{
		m_Billing.GetComponent<Animation>().Play("Billing_rotation");
	}

	public void PlayCoinVibrate()
	{
		GameObject[] coins = m_Coins;
		foreach (GameObject gameObject in coins)
		{
			gameObject.GetComponent<Animation>().Play(gameObject.name + "_Vibrate");
		}
	}

	public void PlaySE()
	{
		EL_Singleton<SoundManager>.GetInstance()._Play(SoundManager.SE.CoinUp, false, 0);
	}
}
