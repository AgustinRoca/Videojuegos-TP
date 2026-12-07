using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShotgunBullet : Bullet {

    public override void OnTriggerEnter(Collider collider)
    {
        if(LayerTarget.Contains(collider.gameObject.layer)){ //Me fijo si es destruible..
            IDamageable damageable = collider.GetComponent<IDamageable>();
            damageable?.TakeDamage(Owner.Damage);
            // Las paredes y cercas también están en las capas objetivo: frenan el perdigón pero no se empujan
            Enemy enemy = collider.GetComponent<Enemy>();
            Boss boss = collider.GetComponent<Boss>();
            if(enemy != null){
                enemy.Push(transform.forward, 50);
            } else if(boss != null){
                boss.Push(transform.forward, 50);
            }
            Destroy(this.gameObject);
        }
    
    }
}