using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : Controller
{
    public InputActionAsset inputActions;

    private Rigidbody pawnRB;

    public void Awake()
    {

        Possess(pawn);

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start()
    {

        //enable input actions
        inputActions.Enable();

        //add this to the list of players
        //GameManager.instance.playerControllers.Add(this);

        //pawnRB = pawn.rb;

        //set the pawn's controller to this controller.
        pawn.controller = this;
        
    }

    public void OnDestroy()
    {

        //remove this from list of players
        //GameManager.instance.playerControllers.Remove(this);

    }

    // Update is called once per frame
    public override void Update()
    {

        //do what our parent class does in its function
        base.Update();

    }

    public override void MakeDecisions()
    {

        Vector2 movementVector = inputActions["Move"].ReadValue<Vector2>();
        Vector3 lookDelta = inputActions["Look"].ReadValue<Vector3>();

        float x = movementVector.x;
        float z = movementVector.y;

        //check that the pawn is not null and that the Move input is pressed.
        if (pawn != null && inputActions["Move"].IsInProgress())
        {
            //Debug.Log("Player is moving: " + inputActions["Move"].IsInProgress());

            //pass movement vector from inputAction into the pawns move and rotate functions

                pawn.Move(new Vector2(x, z));
                pawn.Rotate(new Vector3(x, 0, z));

        }



        //Debug.Log(mousePosition);

        //TODO: mouse rotation
        if (pawn != null && inputActions["Look"].triggered)
        {

            //input the position of the mouse
            //Debug.Log(mousePosition);
            //pawn.Rotate(new Vector2(mousePosition.x, mousePosition.y));

            

        }


        //TODO: shoot function
        //if (pawn != null && inputActions["Shoot"].triggered)
        //{

            //pawn.Shoot();

        //}


    }

    //set the specified input actions for this controller
    public override void SetInputActions(InputActionAsset prefabInputActions)
    {

        inputActions = prefabInputActions;

    }
}
