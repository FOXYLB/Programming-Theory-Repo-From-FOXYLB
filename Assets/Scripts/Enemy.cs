using UnityEngine;

public class Enemy : MonoBehaviour
{
    protected float enemySpeed = 10;
    private GameObject player;
    protected Rigidbody _rb;
    private Vector3 direction = new Vector3();

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        player = GameObject.Find("Player");
    }

    protected void toPlayerPos()
    {
        direction = player.transform.position - transform.position;
        _rb.AddForce((direction * enemySpeed).normalized);
    }

    protected virtual void textAbility()
    {
        Debug.Log("I am here.");
    }


}
