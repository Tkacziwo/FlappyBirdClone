using UnityEngine;

public class ObstacleController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Rigidbody2D obstacleBody;

    [SerializeField] private GameObject Top;

    [SerializeField] private GameObject Bottom;

    [SerializeField] private GameObject ScoreArea;

    void Start()
    {
        //obstacleBody = this.GetComponent<Rigidbody2D>();
        //obstacleBody.linearVelocityX = -5;
        var topRigidBody = Top.GetComponent<Rigidbody2D>();
        var bottomRigidBody = Bottom.GetComponent<Rigidbody2D>();
        var scoreArea = ScoreArea.GetComponent<Rigidbody2D>();


        topRigidBody.linearVelocityX = -5f;
        bottomRigidBody.linearVelocityX = -5f;
        scoreArea.linearVelocityX = -5f;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
