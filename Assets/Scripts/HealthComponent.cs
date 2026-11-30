using UnityEngine;

public class HealthComponent : MonoBehaviour
{

    [Header("Health Variables")]
    //[HideInInspector]
    public float maxHealth;
    public float currentHealth;
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public virtual void Start()
    {



    }

    public virtual void Awake()
    {
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public virtual void TakeDamage(float amount, Pawn source)
    {

        //check that the damage amount isn't negative. If true, multiply amount by -1. Else, continue.
        if (amount < 0)
        {
            float tempAmount = -1.0f;

            tempAmount = tempAmount * amount;

            currentHealth = currentHealth - tempAmount;

            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        }
        else
        {

            currentHealth = currentHealth - amount;

            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        }


        if (currentHealth <= 0)
        {
            Die(source);
        }

    }

    public virtual void Heal(float amount)
    {


        //check tht the heal amount isn't negative. If true, multiply amount by -1. Else, continue.
        if (amount < 0)
        {
            float tempAmount = -1.0f;

            tempAmount = tempAmount * amount;

            currentHealth += tempAmount;

            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        }
        else
        {

            currentHealth += amount;

            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        }


    }

    public virtual void IncreaseMaxHealth(float amount)
    {
        //increae max heatlh by the amount
        maxHealth += amount;

        //set the current health to the new max health
        currentHealth = maxHealth;
    }


    //function to destroy an object when the health reaches zero. 
    public virtual void Die(Pawn source)
    {
        /*
        //check that the source isn't null
        if (source != null)
        {
            Controller sourceController = source.GetController();

            //check that the source that desrtoyed this object has a controller
            if (sourceController != null)
            {
                Pawn tempPawn = gameObject.GetComponent<Pawn>();

                //check that the destroyed object has a pawn.
                if (tempPawn != null)
                {
                    Controller tempController = tempPawn.GetController();

                    //check that destroyed object has a controller. Then get the scoreAmount form the controller
                    if (tempController != null)
                    {
                        //sourceController.AddToScore(tempController.scoreAmount);
                    }

                }

            }
        }
        */

        Debug.Log(gameObject.name + " has moved on to a better place.");
        Destroy(this.gameObject);

    }
}