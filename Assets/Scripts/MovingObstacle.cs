using UnityEngine;

// Moves back and forth. Attached to: the SwingingLog prefab
public class MovingObstacle : MonoBehaviour
{
    public Vector3 moveAmount = new Vector3(3.5f, 0f, 0f);   // distance to each side
    public float speed = 1.5f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // Sin goes smoothly from -1 to 1 and back
        transform.position = startPosition + moveAmount * Mathf.Sin(Time.time * speed);
    }
}
