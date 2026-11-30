using System;
using UnityEngine;
using UnityEngine.Pool;
using System.Collections;


public class Projectiles : MonoBehaviour
{
    [SerializeField] private float damage = 10f;
    [SerializeField] private float lifetime = 3f;
    
    private Coroutine lifeRoutine;
    

    

    private void OnEnable()
    {
        lifeRoutine = StartCoroutine(lifetimeRoutine());
    }
    
    private IEnumerator lifetimeRoutine()
    {
        yield return new WaitForSeconds(lifetime);
        Deactivate();
    }



    private void Deactivate()
    {
        if (lifeRoutine != null) StopCoroutine(lifeRoutine);
        
        gameObject.SetActive(false);
    }
/*
    private void Start()
    {
        Destroy(gameObject, lifetime);
    }
*/
    private void OnTriggerEnter2D(Collider2D collision)
    {
        print(collision.CompareTag(tag));
        if (!collision.CompareTag(tag))
        {
            if (collision.TryGetComponent<DamageComponent>(out DamageComponent damageComp)){
                print("good");
                damageComp.takeDamage(damage);
            }
        }
    }
}
