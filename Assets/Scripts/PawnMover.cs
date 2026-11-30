using UnityEngine;

public class PawnMover : Mover
{
    private Rigidbody rb;

    //public Camera camera;

    public Vector3 targetDirection = Vector3.forward;


    void Awake()
    {
        //get the pawn and rigidbody
        rb = GetComponent<Rigidbody>();

        rb.interpolation = RigidbodyInterpolation.Interpolate; // Smooth rotation

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        // Ensure targetDirection is valid
        if (targetDirection == Vector3.zero)
            return;

        // Calculate desired rotation
        Quaternion targetRotation = Quaternion.LookRotation(targetDirection.normalized, Vector3.up);
    }

    public override void Move(Vector2 moveDirection, float moveSpeed)
    {
        Debug.Log("Mover moving pawn.");

        //get the moveCector from the moveDirection
        Vector3 moveVector = new Vector3(moveDirection.x, 0, moveDirection.y);

        //normalize
        moveVector.Normalize();

        //transform direction of moveVector from world Space to localSpace
        //moveVector = transform.TransformDirection(moveVector);

        //moveVector = Quaternion.Euler(0, camera.gameObject.transform.eulerAngles.y, 0) * moveVector;


        //rb.rotation = Quaternion.RotateTowards( rb.rotation, targetRotation, degreesPerSecond);



        //get the rigidbody and move that based on its position
        rb.MovePosition(rb.position + (moveVector * (moveSpeed * Time.deltaTime)));




    }

    
    public override void Rotate(Vector3 rotateDirection, float turnSpeed)
    {

        // Calculate desired rotation
        Quaternion targetRotation = Quaternion.LookRotation(rotateDirection.normalized, Vector3.up);

        // Smoothly interpolate rotation
        Quaternion newRotation = Quaternion.Slerp(rb.rotation, targetRotation, turnSpeed * Time.fixedDeltaTime);
        rb.MoveRotation(newRotation);


         //+Save for when mouse rotation is needed, IF...+//
        /*
        //get raycast of the mouse
        Ray ray = camera.ScreenPointToRay(rotateDirection);

        //this works


        //check if raycast hits anything
        if (Physics.Raycast(ray, out RaycastHit hitInfo, maxDistance: 300f))
        {
            //get point of hit
            var target = hitInfo.point;

            //make it so the y value is the current objects y value.This way the object doesn't freak out and rotate towards the Y-value.
            target.y = transform.position.y;


            //Debug.Log(target);

            // look towards mouse direction
            transform.LookAt(target);


        }





        //var rotation = Quaternion.LookRotation(rotateDirection);


        //transform.Rotate(0, rotateDirection.x * (turnSpeed * Time.deltaTime), 0);
        */
    }
    

}
