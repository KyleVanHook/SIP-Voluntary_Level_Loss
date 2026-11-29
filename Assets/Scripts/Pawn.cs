using UnityEngine;

public abstract class Pawn : MonoBehaviour
{
    [HideInInspector]
    public Mover movement;

    //[HideInInspector]
    //public Pawn pawn;

    [HideInInspector]
    public Controller controller;

    [HideInInspector]
    public Rigidbody rb;


    //[HideInInspector]
    //public HealthComponent health;

    public float walkSpeed;

    public float runSpeed;
    public float turnSpeed;


    public abstract void Move(Vector2 directionToMove);
    public abstract void Rotate(Vector3 directionToRotate);
    public abstract void Shoot();

    public Controller GetController() { return controller; }


    //public abstract void RotateTowards(Vector3 position);


    public virtual void Start()
    {
        //get mover componenet
        movement = GetComponent<Mover>();


        rb = GetComponent<Rigidbody>();

        //pawn = this;

    }
}
