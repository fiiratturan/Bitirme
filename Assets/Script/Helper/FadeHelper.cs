using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class FadeHelper
{
    public static IEnumerator FadeOut(SpriteRenderer spriteRenderer, float fade, float time)
    {
        Color color = spriteRenderer.material.color;
        color.a = fade;
        spriteRenderer.material.color = color;
        yield return new WaitForSeconds(time);
        color.a = 1;
        spriteRenderer.material.color = color;
        yield return new WaitForSeconds(time);
        color.a = fade;
        spriteRenderer.material.color = color;
        yield return new WaitForSeconds(time);
        color.a = 1;
        spriteRenderer.material.color = color;
    }
}
