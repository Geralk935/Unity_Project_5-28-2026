using UnityEngine;

public class Playermovement : MonoBehaviour
{    [SerializeField] float horizontalMove;
    [SerializeField] float verticalMove;
    float moveSpeed = 7; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        horizontalMove = Input.GetAxis("Horizontal");
        verticalMove = Input.GetAxis("Vertical");

        transform.Translate(horizontalMove * Time.deltaTime * moveSpeed,0,verticalMove * Time.deltaTime * moveSpeed);
    }
}
