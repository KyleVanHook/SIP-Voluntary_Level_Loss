using UnityEngine;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

public class CamFollow : MonoBehaviour
{
    [Header("Variables")]
    public Transform player;
    public float distance = 3;
    [SerializeField]
    public Vector3 offset = new Vector3(0, 2, -10);
    public float smoothTime = 0.25f;

    Vector3 currentVelocity; // reference variable to store the velocity of the movement between frames.


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    private void LateUpdate()
    {
        //move camera position using the SmoothDamp func. Is used on LateUpdate to account for physis of player rigidbody. 
        transform.position = Vector3.SmoothDamp(transform.position, player.position + offset, 
        ref currentVelocity, smoothTime);

        //Vector3 target = player.position + (transform.position - player.position).normalized * distance;

        //if (target.y < player.position.y)
        //{
            //target.y = player.position.y;
        //}

        //transform.position = Vector3.SmoothDamp(transform.position, target, ref currentVelocity, smoothTime);


        transform.LookAt(player);



    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
