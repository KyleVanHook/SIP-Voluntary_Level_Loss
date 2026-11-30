using UnityEngine;

public abstract class StatComponent : MonoBehaviour
{
    //base stats. Level starts at one. All stats start at one unless specified.
    [Header("Stats")]
    public int level = 1;
    public float strength = 1;
    public float dexterity = 1;
    public float endurance = 1;
    public float intelligence = 1;
    public float wisdom = 1;
    public float luck = 1;

    //functions to increase stats by a float amount
    public abstract void increaseLevel(int amount);
    public abstract void increaseStrength(float amount);
    public abstract void increaseDexterity(float amount);
    public abstract void increaseEndurance(float amount);
    public abstract void increaseIntelligence(float amount);
    public abstract void increaseWisdom(float amount);
    public abstract void increaseLuck(float amount);

    //functions to decrease stats by a float amount
    public abstract void decreaseLevel(int amount);
    public abstract void decreaseStrength(float amount);
    public abstract void decreaseDexterity(float amount);
    public abstract void decreaseEndurance(float amount);
    public abstract void decreaseIntelligence(float amount);
    public abstract void decreaseWisdom(float amount);
    public abstract void decreaseLuck(float amount);


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
