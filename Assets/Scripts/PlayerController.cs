using System.Collections;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.Assertions.Must;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
<<<<<<< Updated upstream
=======
    public bool hasPowerUp = false;
    public bool hasKick = false;
    public bool hasStun = false;
    public float yPos = 10f;
    public float xPos = 20f;
    public float zPos = 20f;
    [SerializeField]private Enemy enemy;
    public Transform focalPoint;
>>>>>>> Stashed changes

    private Rigidbody rb;

    private InputAction moveAction;
    private InputAction smashAction;
    private InputAction breakAction;
    [SerializeField]private SpawnManager spawnManager;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        moveAction = InputSystem.actions.FindAction("Move");
        smashAction = InputSystem.actions.FindAction("Smash");
        breakAction = InputSystem.actions.FindAction("Break");
    }

    // Update is called once per frame
    void Update()
    {
<<<<<<< Updated upstream

=======
        if(gameObject.transform.position.x >= xPos || gameObject.transform.position.x <= -xPos || gameObject.transform.position.y >= yPos || gameObject.transform.position.y <= -yPos || gameObject.transform.position.z >= zPos || gameObject.transform.position.z <= -zPos)
        {
            SceneManager.LoadScene("FloatingIsland");
        }
        var move = moveAction.ReadValue<Vector2>();
        rb.AddForce(move.y * speed * focalPoint.forward);
        if (breakAction.IsPressed())
        {
            rb.linearVelocity = Vector3.zero;
        }
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            if(hasPowerUp == true && hasKick)
            {
                var rb = collision.gameObject.GetComponent<Rigidbody>();
                var dir = collision.transform.position - transform.position;
                rb.AddForce(100 * dir.normalized, ForceMode.Impulse);
            }
            else if(hasPowerUp == true && hasStun)
            {
                var rb = collision.gameObject.GetComponent<Rigidbody>();
                var findObject = collision.gameObject;
                var findEnemy = findObject.GetComponent<Enemy>();
                findEnemy.isUse = false;
                StartCoroutine(StunDuration(findObject));
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Kick") && hasStun == false)
        {
            hasPowerUp = true;
            hasKick = true;
            Destroy(other.gameObject);
            if(CountDownRoutine != null || spawnManager.IsCompleted())
            {
                // StopCoroutine(CountDownRoutine);
                StopAllCoroutines();
            }
            CountDownRoutine = StartCoroutine(PowerUpCountdown());
        }
        else if (other.gameObject.CompareTag("Stun") && hasKick == false)
        {
            hasPowerUp = true;
            hasStun = true;
            Destroy(other.gameObject);
            if(CountDownRoutine != null || spawnManager.IsCompleted())
            {
                StopCoroutine(CountDownRoutine);
            }
            CountDownRoutine = StartCoroutine(PowerUpCountdown());
        }
    }
    private Coroutine CountDownRoutine;
    IEnumerator PowerUpCountdown()
    {
        yield return new WaitForSeconds(10);
        hasStun = false;
        hasKick = false;
        hasPowerUp = false;
>>>>>>> Stashed changes
    }
    IEnumerator StunDuration(GameObject objects)
    {
        yield return new WaitForSeconds(5);
        objects.GetComponent<Enemy>().isUse = true;

    }
}
