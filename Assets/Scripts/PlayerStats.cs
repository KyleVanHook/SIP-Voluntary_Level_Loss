using UnityEngine;

public class PlayerStats : StatComponent
{

    public Pawn playerPawn;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        //get the Player's Pwn component
        playerPawn = GetComponent<Pawn>();

    }

    // Update is called once per frame
    void Update()
    {

    }

    //functions to increase stats
    public override void increaseDexterity(float amount)
    {
        dexterity += amount;
    }

    public override void increaseEndurance(float amount)
    {
        endurance += amount;
    }

    public override void increaseIntelligence(float amount)
    {
        intelligence += amount;
    }

    public override void increaseLevel(int amount)
    {
        level += amount;
    }

    public override void increaseLuck(float amount)
    {
        luck += amount;
    }

    public override void increaseStrength(float amount)
    {
        strength += amount;
    }

    public override void increaseWisdom(float amount)
    {
        wisdom += amount;
    }

    //functions to decrease stats
    public override void decreaseDexterity(float amount)
    {
        //Do not decrease dexterity if less than or equal to the amount to be taken away. Else, continue.
        if (dexterity <= amount || dexterity == 1)
        {
            Debug.Log("Cannot lower Dexterity. Dexterity is: " + dexterity + ", while the desired amount is: " + amount + ".");
        }
        else
        {
            dexterity = dexterity - amount;
        }
    }

    public override void decreaseEndurance(float amount)
    {
        //Do not decrease endurance if less than or equal to the amount to be taken away. Else, continue.
        if (endurance <= amount || endurance == 1)
        {
            Debug.Log("Cannot lower Endurance. Endurance is: " + endurance + ", while the desired amount is: " + amount + ".");
        }
        else
        {
            endurance = endurance - amount;
        }
    }

    public override void decreaseIntelligence(float amount)
    {
        //Do not decrease intelligence if less than or equal to the amount to be taken away. Else, continue.
        if (intelligence <= amount || intelligence == 1)
        {
            Debug.Log("Cannot lower Intelligence. Intelligence is: " + intelligence + ", while the desired amount is: " + amount + ".");
        }
        else
        {
            intelligence = intelligence - amount;
        }
    }

    public override void decreaseLevel(int amount)
    {
        //Do not decrease level if less than or equal to the amount to be taken away. Else, continue.
        if (level <= amount || level == 1)
        {
            Debug.Log("Cannot lower Level. Level is: " + level + ", while the desired amount is: " + amount + ". Level cannot go below 1!");
        }
        else
        {
            level = level - amount;
        }
    }

    public override void decreaseLuck(float amount)
    {
        //Do not decrease luck if less than or equal to the amount to be taken away. Else, continue.
        if (luck <= amount || luck == 1)
        {
            Debug.Log("Cannot lower Luck. Luck is: " + luck + ", while the desired amount is: " + amount + ".");
        }
        else
        {
            luck = luck - amount;
        }
    }

    public override void decreaseStrength(float amount)
    {
        //Do not decrease strength if less than or equal to the amount to be taken away. Else, continue.
        if (strength <= amount || strength == 1)
        {
            Debug.Log("Cannot lower Strength. Strength is: " + strength + ", while the desired amount is: " + amount + ".");
        }
        else
        {
            strength = strength - amount;
        }
    }

    public override void decreaseWisdom(float amount)
    {
        //Do not decrease wisdom if less than or equal to the amount to be taken away. Else, continue.
        if (wisdom <= amount || wisdom == 1)
        {
            Debug.Log("Cannot lower Wisdom. Wisdom is: " + wisdom + ", while the desired amount is: " + amount + ".");
        }
        else
        {
            wisdom = wisdom - amount;
        }
    }

}
