using UnityEngine;

public class PowerUpAtPlayer : MonoBehaviour
{
    public Transform ballPos;
    public GameObject ball;
    public PlayerController playerController;
    public GameObject powerUpRingKick;
    public GameObject powerUpRingStun;
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        gameObject.transform.position = ballPos.transform.position;
        if(playerController.hasPowerUp == true && playerController.hasKick == true)
        {
            powerUpRingKick.SetActive(true);
            powerUpRingKick.transform.Rotate(Vector2.up * 40 * Time.deltaTime);
            powerUpRingKick.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y - 0.5f,gameObject.transform.position.z);
        }
        else if (playerController.hasPowerUp == true && playerController.hasStun == true)
        {
            powerUpRingStun.SetActive(true);
            powerUpRingStun.transform.Rotate(Vector2.up * 40 * Time.deltaTime);
            powerUpRingStun.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y - 0.5f,gameObject.transform.position.z);
        }
        else
        {
            powerUpRingKick.SetActive(false);
            powerUpRingStun.SetActive(false);
        }
    }
}
