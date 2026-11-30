using UnityEngine;

public class PlayerPawn : Pawn
{


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start()
    {


        //Save pawn to gamemanager
        //GameManager.instance.playerPawn.Add(this);

        //Do what all pawns do
        base.Start();


    }

    public void OnDestroy()
    {

        //Remove tank from gamemanager
        //GameManager.instance.playerPawn.Remove(this);

    }

    //basic walk move function. Actual movment done in the Mover component.
    public override void Move(Vector2 directionToMove)
    {

        Debug.Log("Moving: (" + directionToMove.x + "," + directionToMove.y + ")");
        movement.Move(directionToMove, walkSpeed);

    }

    //TODO: run move function variant

    //rotate the player based on the mouse position. Actual movment done in the Mover component.
    public override void Rotate(Vector3 directionToRotate)
    {
        //might not need this
        movement.Rotate(directionToRotate, turnSpeed);
    }

    //public override void RotateTowards(Vector3 position)
    //{
        //mover.RotateTowards(position, turnSpeed);
    //}

    public override void Shoot()
    {
        //Debug.Log("Pew-Pew!");
        //shooter.Shoot();
    }
}
