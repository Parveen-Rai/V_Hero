using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

namespace v_hero
{
    public class Dynamite : Explosive
    {
        // Start is called before the first frame update
        private void Start()
        {
            transform.DOScale(0.7f, 0.1f)
                .SetEase(Ease.InQuint)
                .SetLoops(-1, LoopType.Yoyo);
        }
        protected override void Explode()
        {
            var overlapExplosion = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
            foreach (var item in overlapExplosion)
            {
                if (item.CompareTag("Enemy"))
                {
                    item.GetComponent<IEnemy>().UpdateHealth(damage);
                }
            }
            this.Wait(0.5f, () =>
            {
                Destroy(this.gameObject);
            });
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, explosionRadius);
        }
    }
}
