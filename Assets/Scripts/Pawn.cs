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

    [HideInInspector]
    public StatComponent stats;

    //[HideInInspector]
    //public HealthComponent health;

    [Header("Base Pawn Variables")]

    public float walkSpeed = 2.5f;

    public float runSpeed = 5.0f;
    public float turnSpeed = 3.0f;


    public abstract void Move(Vector2 directionToMove);
    public abstract void Rotate(Vector3 directionToRotate);
    public abstract void Shoot();

    //get the pawn's controller
    public Controller GetController() { return controller; }

    //get the pawn's stats
    public StatComponent GetStats() { return stats; }


    //public abstract void RotateTowards(Vector3 position);


    public virtual void Start()
    {
        //get mover componenet
        movement = GetComponent<Mover>();

        //get rigidbody
        rb = GetComponent<Rigidbody>();


    }
}
