using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropItem : MonoBehaviour
{
    public static float dropChance=5f;
    public static void DropCollectableItem(Transform transform, GameObject dropItem)
    {
        int randomValue = Random.Range(0, 100);
        if (randomValue <= dropChance)
        {
            Instantiate(dropItem, transform.position, Quaternion.identity);
        }
    }
}
