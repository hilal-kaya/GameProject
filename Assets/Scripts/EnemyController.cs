using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Ayarlar")]
    public float moveSpeed = 4f;
    public float rotationSpeed = 100f;
    
    [Header("Aksiyon Zamanlayıcıları")]
    public float changeDirectionTime = 3f; 
    public float shootInterval = 2f;      
    public float mineInterval = 5f;       

    [Header("Referanslar")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public GameObject minePrefab;

    private TankStatus myStatus;
    private float moveTimer;
    private float shootTimer;
    private float mineTimer;
    
    private float randomVertical;
    private float randomHorizontal;

    void Start()
    {
        myStatus = GetComponent<TankStatus>();
        PickRandomDirection();
    }

    void Update()
    {
        if (myStatus != null && myStatus.isStunned) return;

        MoveRandomly();

        HandleShooting();
        HandleMines();
    }

    void MoveRandomly()
    {
        moveTimer -= Time.deltaTime;
        if (moveTimer <= 0)
        {
            PickRandomDirection();
            moveTimer = changeDirectionTime; 
        }

        transform.Translate(Vector3.forward * randomVertical * moveSpeed * Time.deltaTime);
        transform.Rotate(Vector3.up * randomHorizontal * rotationSpeed * Time.deltaTime);
    }

    void PickRandomDirection()
    {
        randomVertical = Random.Range(-0.5f, 1f); 
        randomHorizontal = Random.Range(-1f, 1f);
    }

    void HandleShooting()
    {
        shootTimer -= Time.deltaTime;
        if (shootTimer <= 0)
        {
            if (bulletPrefab != null && firePoint != null)
            {
                Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            }
            shootTimer = shootInterval;
        }
    }

    void HandleMines()
    {
        mineTimer -= Time.deltaTime;
        if (mineTimer <= 0)
        {
            if (minePrefab != null)
            {
                Vector3 dropPos = transform.position - (transform.forward * 2);
                dropPos.y = 0.05f;
                Instantiate(minePrefab, dropPos, Quaternion.identity);
            }
            mineTimer = mineInterval;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Health playerHealth = collision.gameObject.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(10);
                Debug.Log("Rakip oyuncuya TOSLADI!");
                
                PickRandomDirection();
            }
        }
        else if (collision.gameObject.CompareTag("Wall")) 
        {
            PickRandomDirection();
        }
    }
}