using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Entity : MonoBehaviour {

    [SerializeField]
    protected float health = 100;
    protected Dictionary<string, float> attackers = new Dictionary<string, float>();
    protected string id;


	// Use this for initialization
	private void OnEnable () {
        CombatEvents.onDamageTaken += TakeDamage;
        id = Guid.NewGuid().ToString();
	}

    protected void TakeDamage(Entity source, Entity target, float amount)
    {
        if (target.GetID() == id)
        {
            if (!attackers.ContainsKey(source.GetID()))
            {
                attackers.Add(source.GetID(), amount);
            }
            else
            {
                attackers[source.GetID()] += amount;
            }
            health -= amount;
            Debug.Log(health);
        }
    }

    public string GetID()
    {
        return id;
    }
	
	// Update is called once per frame
	void Update () {
		
	}
}
