using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateAroundCharacter : MonoBehaviour
{
    public Transform character; // Karakterin Transform bileþeni
    public static float rotationSpeed = 150.0f; // Döndürme hýzý (derece/saniye)

    void Update()
    {
        // Karakterin etrafýnda döndürme
        transform.RotateAround(character.position, Vector3.forward, rotationSpeed * Time.deltaTime);
    }
    public static void ResetrotationSpeed()
    {
        rotationSpeed = 150.0f;
    }
}
