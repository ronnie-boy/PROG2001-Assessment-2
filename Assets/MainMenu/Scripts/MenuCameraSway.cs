
using UnityEngine;

public class MenuCameraSway : MonoBehaviour
{
    public float swayDistance = 2f;
    public float swaySpeed = 0.5f;

    private Vector3 startingPosition;

    void Start()
    {
        startingPosition = transform.position;
    }

    void Update()
    {
        float movement = Mathf.Sin(Time.time * swaySpeed) * swayDistance;

        transform.position = startingPosition + new Vector3(movement, 0f, 0f);
    }
}
