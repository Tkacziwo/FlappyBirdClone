using UnityEngine;

public class ObstacleController : MonoBehaviour
{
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

    private void OnEnable()
    {
        GameController.OnGameRestart += this.OnGameRestart;
    }

    private void OnDisable()
    {
        GameController.OnGameRestart -= this.OnGameRestart;
    }

    private void OnGameRestart()
    {
        Destroy(this.gameObject);
    }
}