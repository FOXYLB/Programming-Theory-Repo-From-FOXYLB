using System.Collections;
using UnityEngine;

public class EnemyFast : Enemy
{

    void Update()
    {
        toPlayerPos();
    }
    protected override void textAbility() //POLYMORPHISM
    {
        base.textAbility();
        Debug.Log("and I am fast, so fast.");
    }


    protected void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            textAbility();
        }
        
    }
}
