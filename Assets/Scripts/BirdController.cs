using System;
using TMPro;
using UnityEngine;

public class BirdController : MonoBehaviour
{
    [SerializeField] private GameObject Bird;

    private Rigidbody2D BirdBody;

    [SerializeField] private float forceMultiplier;

    public static Action IncreaseScore;

    public static Action OnHit;

    void Start()
    {
        BirdBody = Bird.GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Flap();
    }

    private void Flap()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Vector2 force = new Vector2(0f, 1 * forceMultiplier);
            BirdBody.linearVelocityY = 0;
            BirdBody.AddForce(force);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        OnObstacleHit();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        var gameObject = collision.gameObject;
        if(gameObject.name == "ScoreArea")
        {
            OnEnterScoreArea();
        }
        else
        {
            OnObstacleHit();
        }
    }

    private void OnEnterScoreArea()
    {
        IncreaseScore.Invoke();
    }

    private void OnObstacleHit()
    {
        OnHit.Invoke();
    }
}