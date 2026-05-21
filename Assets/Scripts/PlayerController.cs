using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Player Settings")]

    [SerializeField] float moveSpeed=10f;
    [SerializeField] float rotateSpeed=-10f;
    float horizontalInput;
    float verticalInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput=Input.GetAxis("Horizontal");
        verticalInput=Input.GetAxis("Vertical");
        transform.Rotate(0,0,rotateSpeed*horizontalInput);
        transform.Translate(0,moveSpeed*Time.deltaTime*verticalInput,0);
    }
}
