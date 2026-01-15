using UnityEngine;
using UnityEngine.Windows;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rb;
    Animator anim;
    [SerializeField] private float maxVlc = 6f;
    [SerializeField] private float acelerar = 10f;
    [SerializeField] private float decelerar = 15f;
    [SerializeField] private float fuerzaSalto = 12f;


    public SpawnerController spawnerController;


    private float currentSpeed;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        isGrounded = true;

        
    }


    void Update()
    {
        // Para que el jugador pueda saltar
        if (UnityEngine.Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
            isGrounded = false;
        }

        if (!isGrounded)
        {
            anim.SetBool("isJumping", rb.linearVelocity.y > 0.1f);
            anim.SetBool("isFalling", rb.linearVelocity.y < -0.1f);
        }
        else
        {
            anim.SetBool("isJumping", false);
            anim.SetBool("isFalling", false);
        }
        // Animación correr <-> idle
        anim.SetBool("isRunning", Mathf.Abs(rb.linearVelocity.x) >= 0.1f);
    }
    void FixedUpdate()
    {
        float input = UnityEngine.Input.GetAxisRaw("Horizontal"); // direcciones
        float targetSpeed = input * maxVlc;

        //Para que no empiece de golpe
        if (Mathf.Abs(input) > 0.01f)
        {
            currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, acelerar * Time.fixedDeltaTime);
        }
        else
        {
            currentSpeed = Mathf.Lerp(currentSpeed, 0, decelerar * Time.fixedDeltaTime);
        }

        rb.linearVelocity = new Vector2(currentSpeed, rb.linearVelocity.y);

        // Para flipear personaje.
        if (input > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (input < 0)
            transform.localScale = new Vector3(-1, 1, 1);
 
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("suelo"))
        {

            isGrounded = true;

        }   
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("spikes"))
        {
            Vector3 spawnPos = spawnerController.GetCurrentSpawnPosition();

            transform.position = new Vector3(
                spawnPos.x,
                spawnPos.y,
                transform.position.z
            );

            rb.linearVelocity = Vector2.zero;
        }


        if (other.gameObject.CompareTag("win"))
        {
            SceneManager.LoadScene("Win");
        }
    }

    
}
