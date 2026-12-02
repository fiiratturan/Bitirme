using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class RestoreHealth
{
    public static IEnumerator restoreHealth(Player player)
    {
         player.restoreHealthAnimation.SetActive(true);
         yield return new WaitForSeconds(1f);
         player.restoreHealthAnimation.SetActive(false);
    }
}
