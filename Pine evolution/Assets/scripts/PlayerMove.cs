using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    private bool dragging = false;
    private Transform dragging1 = null;
    private Vector3 offset;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (dragging)
        {
            transform.position = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        }
        if (Input.GetMouseButtonDown(0)) // Button - 0 som vänster klik.
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
            if (hit)
            {
                dragging1 = hit.transform;

                offset = dragging1.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
            }

        }
        if (Input.GetMouseButtonUp(0))
        {
            dragging1 = null;

        }

        if (dragging1 != null)
        {
            dragging1.position = Camera.main.ScreenToWorldPoint(Input.mousePosition) + offset;
        }
    }

    private void OnMouseDown()
    {
        offset = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
        dragging = true;
        //moving
    }
    private void OnMouseUp()
    {
        dragging = false; // stop moving


    }



}
