using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour {

    public enum Type { MELEE, RANGED, MAGIC};

    [SerializeField]
    private Type type;
    [SerializeField]
    private Entity source;
    [SerializeField]
    private float damage = 5f;
    
    public Type GetType()
    {
        return type;
    }
    public Entity GetSource()
    {
        return source;
    }
    public float GetDamage()
    {
        return damage;
    }
}
