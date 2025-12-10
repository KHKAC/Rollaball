using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    Rigidbody rb;
    int count;
    int totalCnt;
    float movementX;
    float movementY;
    public float speed = 0f;
    public TMP_Text countText;
    public GameObject youWinText;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        totalCnt = GameObject.FindGameObjectsWithTag("PICKUP").Length;
        SetCountText();
        youWinText.SetActive(false);
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
    }

    void OnTriggerEnter(Collider other)
    {
        //if(other.gameObject.CompareTag("PICKUP"))
        if(other.CompareTag("PICKUP"))
        {
            other.gameObject.SetActive(false);
            count++;
            SetCountText();
        }
    }

    void SetCountText()
    {
        countText.text = $"Count : {count}";
        if(count >= totalCnt)
        {
            youWinText.SetActive(true);
        }
    }
}
