using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    private Vector2 moveInput;
    public Rigidbody2D rb;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Vector2 move = new Vector2(moveInput.x, 0);
        transform.Translate(move * speed * Time.deltaTime, Space.World);

    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }




}




