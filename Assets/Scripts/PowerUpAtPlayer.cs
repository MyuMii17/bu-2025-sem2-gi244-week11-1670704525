using UnityEngine;

public class PowerUpAtPlayer : MonoBehaviour
{
    public Transform centerY;
    public GameObject ball;
    public PlayerController playerController;
    public GameObject powerUpRing;
    void Start()
    {
        gameObject.transform.position = centerY.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        gameObject.transform.position = centerY.transform.position;
        if(playerController.hasPowerUp == true)
        {
            powerUpRing.SetActive(true);
            centerY.transform.position = new Vector3(ball.transform.position.x,0,ball.transform.position.z);
        }
        else
        {
            powerUpRing.SetActive(false);
        }
    }
}
