using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ElementalDamageCalculate 
{

    public static int CalculateDamageGiven(float elementalDamage, float resist)
    {
        float totalDamage = elementalDamage / (1 + 5 * (resist / (elementalDamage / 2)));
        //Debug.Log("Total : " + totalDamage + "Resist : " + resist + "Element Damage : "+elementalDamage);
        return Mathf.RoundToInt(totalDamage);
    }

}
