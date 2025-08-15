using UnityEngine;

public class EnemyNormal : Enemy //INHERITANCE
{
    void Update()
    {
        toPlayerPos(); //INHERITANCE OF FINDING DIRECTION AND FORCE TO PLAYER
    }

    protected void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            textAbility();
        }
        
    }
}
