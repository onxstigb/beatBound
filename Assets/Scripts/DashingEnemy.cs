using UnityEngine;

public class DashingEnemy : MonoBehaviour
{
    private Renderer enemyRenderer;

    private Rigidbody enemyBody;

    private Vector3 originalScale;

// you will need two locations that the enemy will dash to
    public Transform Position1;

    public Transform Position2;

    public int dashSpeed = 15;

    public float pulseAmount = 1.15f;

    public float pulseSpeed = 5f;

    public bool startActive = false;

    private int beatCount = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyRenderer = GetComponent<Renderer>();

        enemyBody = GetComponent<Rigidbody>();


        originalScale = transform.localScale;

        BeatManager.Instance.OnBeat += ReactToBeat;
    }

    // Update is called once per frame
    void Update()
    {
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            originalScale,
            pulseSpeed * Time.deltaTime
        );
    }

    void FixedUpdate()
    {
        
    }

    void ReactToBeat()
    {
        beatCount++;

        int patternBeat = beatCount % 4;

        // Normal pattern:
        // Beat 1 = active
        // Beat 2 = active
        // Beat 3 = inactive
        // Beat 4 = inactive

        bool shouldBeActive =
            patternBeat == 1 || patternBeat == 3;

        // Reverse the pattern if this platform starts inactive
        if (!startActive)
        {
            shouldBeActive = !shouldBeActive;
        }

        SetEnemyState(shouldBeActive);

        // Pulse on every beat
        transform.localScale = originalScale * pulseAmount;
    }

    void SetEnemyState(bool active)
    {
       

        if (active)
        {
            
            enemyRenderer.material.color = Color.red;
            dash();
        }
        else
        {
            enemyRenderer.material.color = Color.gray;
        }
    }

// you will need two locations that the enemy will dash to
    void dash()
    {
        if(enemyBody.position == Position1.position)
        {
            enemyBody.MovePosition(Position2.position);
        }
        else
        {
            enemyBody.MovePosition(Position1.position);
        }
    }
}
