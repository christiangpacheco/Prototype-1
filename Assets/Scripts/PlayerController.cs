using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    //Velocidade de movimento editavel no inspetor
    [SerializeField] private  float speed = 25.0f;
    [SerializeField] private float turnSpeed = 100.0f;

    //Sistema de input para bind WASD e setas
    [SerializeField] private InputAction MoveAction;

    //Input atual de x = esquerda e direita e y frente e pra tras
    private Vector2 moveInput;
    private void OnEnable()
    {
        MoveAction.Enable();
    }

    private void OnDisable()
    {
        MoveAction.Disable();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //Le o vetor 2d para Acao de movimento x e y
        moveInput = MoveAction.ReadValue<Vector2>();
        //Comanda o movimento para frente para tras
        transform.Translate(Vector3.forward * Time.deltaTime * this.speed * moveInput.y);
        //Comanda movimento lateral  
        transform.Rotate(Vector3.up * Time.deltaTime * this.turnSpeed * moveInput.x);
    }
}
