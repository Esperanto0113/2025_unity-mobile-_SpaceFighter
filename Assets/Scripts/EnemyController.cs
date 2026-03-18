using UnityEngine;
using System.Collections;

public class EnemyController : MonoBehaviour
{
    public GameObject hitEffect;
    public GameObject dieEffect;

    int HP = 50;
    float moveSpeed = 2;
    float distanceToPlayer;
    GameObject player;
    PlayerController playerState;
    Animator anim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");   
        playerState = player.GetComponent<PlayerController>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);

        if(distanceToPlayer > 5)
        {
            Move();
        }
        else
        {
            StartCoroutine(Attack());
        }
    }

    void Move()
    {
        transform.LookAt(player.transform.position);
        transform.position += transform.forward * moveSpeed * Time.deltaTime;
    }

    IEnumerator Attack()
    {
        anim.SetBool("Die", true);

        yield return new WaitForSeconds(1);

        GameObject effect = Instantiate(dieEffect, transform.position, transform.rotation);
        Destroy(gameObject);

        playerState.HP -= 10;
        playerState.UpdateScore();
    }

    IEnumerator DelayMove()
    {
        anim.SetBool("Hit", true);

        float tempSpeed = moveSpeed;
        moveSpeed = 0;
        yield return new WaitForSeconds(0.3f);

        moveSpeed = tempSpeed;
        anim.SetBool("Hit", false);
    }

    void OnCollisionEnter(Collision coll)
    {
        if(coll.gameObject.tag == "Bullet")
        {
            HP -= 10;

            Destroy(coll.gameObject);

            //GameObject effect = Instantiate(hitEffect, transform.position, transform.rotation);
            GameObject effect = Instantiate(hitEffect, coll.contacts[0].point, transform.rotation);
            Destroy(effect, 1.0f);

            StartCoroutine(DelayMove());

            if(HP <= 0)
            {
                Destroy(gameObject);

                playerState.score += 100;
                playerState.UpdateScore();
            }
        }
    }
}
