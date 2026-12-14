using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public InputAction moveAction;
    public Vector2 moveInput;
    public float speed = 40;
    private int xrange = 10;
    public GameObject projectilePrefab;
    public InputAction fireAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction.Enable();
        fireAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        transform.Translate(Vector3.right * moveInput.x * Time.deltaTime * speed);
        if(transform.position.x < -xrange){
            transform.position = new Vector3(-10 , transform.position.y , transform.position.z);
        }
        if(transform.position.x > xrange){
            transform.position = new Vector3(10 , transform.position.y , transform.position.z);
        }
        if(fireAction.triggered){
            Instantiate(projectilePrefab,transform.position,projectilePrefab.transform.rotation);
        }
    }
}
