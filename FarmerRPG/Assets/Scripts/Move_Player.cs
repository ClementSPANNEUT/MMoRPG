using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move_Player : MonoBehaviour
{
    public float vitesse = 5f;

    private Animator animator;
    private SpriteRenderer sprite;

    private string isMovingParam = "IsMoving";

    void Start()
    {
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        Vector3 mouvement = Vector3.zero;


        if (Input.GetKey(KeyCode.W))
            mouvement += Vector3.up;

        if (Input.GetKey(KeyCode.S))
            mouvement += Vector3.down;

        if (Input.GetKey(KeyCode.A))
            mouvement += Vector3.left;

        if (Input.GetKey(KeyCode.D))
            mouvement += Vector3.right;

        transform.position += mouvement * vitesse * Time.deltaTime;


        bool isMoving = mouvement != Vector3.zero;
        animator.SetBool(isMovingParam, isMoving);

        if (mouvement.x > 0)
        {
            sprite.flipX = false;
        }
        else if (mouvement.x < 0)
        {
            sprite.flipX = true;
        }
    }
}