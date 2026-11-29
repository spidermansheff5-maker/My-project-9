using UnityEngine;

public class Lava : MonoBehaviour
{
    public float riseSpeed = 0.5f;

    void Update()
    {
        transform.Translate(
            Vector2.up * riseSpeed * Time.deltaTime
        );


    }
}