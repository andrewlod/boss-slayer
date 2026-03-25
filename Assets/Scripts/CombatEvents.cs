using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatEvents : MonoBehaviour {

    public delegate void OnDamageTaken(Entity source, Entity target, float amount);
    public static event OnDamageTaken onDamageTaken;

	public static void RaiseOnDamageTaken(Entity source, Entity target, float amount){
        if(onDamageTaken != null)
        {
            onDamageTaken(source, target, amount);
        }
    }
}
