using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionListener : MonoBehaviour {

    private Entity entity;

    void Awake()
    {
        entity = GameObject.Find("BOSS").GetComponent<Entity>();
    }

	void OnTriggerEnter(Collider col)
    {
        Debug.Log(col.gameObject.name);
        if (col.gameObject.GetComponent<Weapon>() != null)
        {
            Weapon w = col.gameObject.GetComponent<Weapon>();
            if (entity != w.GetSource())
            {
                CombatEvents.RaiseOnDamageTaken(w.GetSource(), entity, w.GetDamage());
            }
        }
    }
}
