using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace v_hero
{
    public abstract class Explosive : MonoBehaviour
    {

        [SerializeField]
        protected float damage;
        [SerializeField]
        protected float explosionRadius;

        [SerializeField]
        protected float FuseTime = 3f;
        protected abstract void Explode();

        void OnEnable()
        {
            Invoke("Explode", FuseTime);
        }
    }
}
