<<<<<<< Updated upstream
=======
using System.Collections;
using System.Linq;
>>>>>>> Stashed changes
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 3f;
    public float yPos = 10f;
    public float xPos = 20f;
    public float zPos = 20f;
    private Rigidbody rb;
    private GameObject player;
    public bool isUse;
    [SerializeField]private SpawnManager spawnManager;

<<<<<<< Updated upstream
=======
    void Awake()
    {
        isUse = true;
        rb = GetComponent<Rigidbody>();
        player = GameObject.Find("Player");
        GameObject spawnObj = GameObject.Find("SpawnManager");
        spawnManager = spawnObj.GetComponent<SpawnManager>();
    }
>>>>>>> Stashed changes
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
<<<<<<< Updated upstream

=======
        if(isUse == true)
        {
            StartCoroutine(Move());
        }
        if(gameObject.transform.position.x >= xPos || gameObject.transform.position.x <= -xPos || gameObject.transform.position.y >= yPos || gameObject.transform.position.y <= -yPos || gameObject.transform.position.z >= zPos || gameObject.transform.position.z <= -zPos)
        {
            Destroy(gameObject);
            spawnManager.enemiesDead++;
        }
        if (spawnManager.IsCompleted())
        {
            Destroy(gameObject);
        }
    }
    IEnumerator Move()
    {
        Vector3 dir = player.transform.position - transform.position; //5
        dir.Normalize(); //1
        rb.AddForce(dir * speed);
        yield return null;
>>>>>>> Stashed changes
    }
}
