using System;
using System.Collections.Generic;
using System.Data;
using HCIKonstanz.Colibri.Synchronization;
using UnityEngine;
using UnityEngine.Events;

public class Healthbar : MonoBehaviour {
	public float maxHealth = 100f;
	public float currentHealth = 100f;
	public float armorValue = 0f;
	// is the client allowed to kill the object when health reaches 0
	public bool isAllowedToKill = true;

	public GameObject toKill;
	public GameObject destroyedEffectPrefab;

	public GameObject hurtEffectPrefab;
	// function called on current health = 0
	public UnityEvent onHealthDepleted;
	public UnityEvent<float> onDamageReceived;
	public List<Armor> armors;
	public SerializableDictionary<DamageType, float> damageTypeModifiers;
	public SyncTransform syncTransform;
	private string syncId;
	private string syncArmorId;
	

	void UpdateBar() {
		transform.localScale = new Vector3(currentHealth / 100f, 1f, 1f);
	}

	void SyncHealth(float health) {
		currentHealth = health;
		UpdateBar();
		if (currentHealth <= 0f) {
			Death();
		}
		onDamageReceived.Invoke(0f);
	}

	void SyncArmor(float armor) {
		armorValue = armor;
	}

    void Start() {
		currentHealth = maxHealth;
		UpdateBar();
		if (syncTransform != null) {
			// gerate a unique syncId for this healthbar from the syncTransform id
			syncId = syncTransform.Id + "_healthbar";
			// delete the first 10 characters to make it shorter
			syncId = syncId.Substring(10);
			Sync.Receive(syncId, (Action<float>)SyncHealth);

			syncArmorId = syncTransform.Id + "_armor";
			syncArmorId = syncArmorId.Substring(6);
			Sync.Receive(syncArmorId, (Action<float>)SyncArmor);
		}
    }

	void OnValidate() {
		currentHealth = maxHealth;
		UpdateBar();
		UpdateArmor();
	}

    

	float Armorfunction(float x) {
		return (float)(200 * Math.Atan(x / 100) / (Math.PI));
	}

	public void UpdateArmor() {
		float totalArmor = 0f;
		foreach (Armor armor in armors) {
			if (armor != null) {
				totalArmor += armor.ArmorValue;
			}
		}
		armorValue = Armorfunction(totalArmor);
		Sync.Send(syncArmorId, armorValue);
	}

	void ApplyArmor(ref float damageAmount) {
		damageAmount *= (100f - armorValue) / 100f;
	}

	public void Heal(float amount) {
		currentHealth += amount;
		if (currentHealth > maxHealth) {
			currentHealth = maxHealth;
		}
		UpdateBar();
		onDamageReceived.Invoke(-amount);
		if (syncTransform != null) {
			Sync.Send(syncId, currentHealth);
		}
	}

	public void TakeDamage(float amount, DamageType damageType) {
		if (damageTypeModifiers != null && damageTypeModifiers.ToDictionary().ContainsKey(damageType)) {
			amount *= damageTypeModifiers.ToDictionary()[damageType];
		}
		ApplyArmor(ref amount);
		onDamageReceived.Invoke(amount);
		currentHealth -= amount;
		if (currentHealth < 0f) {
			currentHealth = 0f;
			Death();
		}
		UpdateBar();

		if (hurtEffectPrefab != null) {
			Instantiate(hurtEffectPrefab, transform.position, Quaternion.identity);
		}
		if (syncTransform != null) {
			Sync.Send(syncId, currentHealth);
		}
	}

	void Death() {
		if (!isAllowedToKill) return;
		onHealthDepleted.Invoke();
		Vector3 position = transform.position;
		Quaternion rotation = transform.rotation;
		if (toKill != null) {
			if (syncTransform != null) {
				Sync.Unregister(syncId, (Action<float>)SyncHealth);
			}
			position = toKill.transform.position;
			rotation = toKill.transform.rotation;
			// destroy the toKill object
			Destroy(toKill);
		}
		if (destroyedEffectPrefab != null && Global.isHost) {
			if (toKill != null) {
				position = toKill.transform.position;
			}
			Instantiate(destroyedEffectPrefab, position, rotation);
		}
		
	}
}
