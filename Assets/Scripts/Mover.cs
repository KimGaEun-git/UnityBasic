using UnityEngine;
using UnityEngine.InputSystem;

public class Mover : MonoBehaviour
{
    public Vector3 forward = Vector3.zero;
    public float speed = 3f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(forward * speed *Time.deltaTime);
    }

    public void OnMove(InputValue value)
    {
        Vector2 direction = value.Get<Vector2>();
        forward.x = direction.x;
        forward.y = direction.y;
    }

    public void OnEnter()
    {
        Debug.Log("Enter키 눌렀지?1");
    }

}
