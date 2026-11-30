using UnityEngine;

public class HealthComp_Test : MonoBehaviour
{

    public Pawn player;
    public float healAmount;
    public float damageAmount;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //take damage
        if (Input.GetKeyDown(KeyCode.KeypadMinus))
        {
            HealthComponent playerHealthComp = player.GetComponent<HealthComponent>();
            playerHealthComp.TakeDamage(damageAmount, null);
        }

        //heal palyer
        if (Input.GetKeyDown(KeyCode.KeypadPlus))
        {
            HealthComponent playerHealthComp = player.GetComponent<HealthComponent>();
            playerHealthComp.Heal(healAmount);
        }

    }
}
