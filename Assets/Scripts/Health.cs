using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] int health = 50;
    [SerializeField] ParticleSystem hitParticles;
    [SerializeField] bool applyCameraShake;
    [SerializeField] bool isPlayer;
    [SerializeField] int scoreValue = 50;

    CameraShake cameraShake;
    ScoreKeeper scoreKeeper;
    UIUpdater uiUpdater;
    LevelManager levelManager;

    void Start()
    {
        cameraShake = Camera.main.GetComponent<CameraShake>();
        scoreKeeper = FindFirstObjectByType<ScoreKeeper>();
        uiUpdater = FindFirstObjectByType<UIUpdater>();
        levelManager = FindFirstObjectByType<LevelManager>();
    }

     void OnTriggerEnter2D(Collider2D other) {
        DamageDealer damageDealer = other.GetComponent<DamageDealer>(); // lay cai other dame cua thg enemy de tru mau player, khong co la no tu lay dame cua player tru
        if (damageDealer != null)
        {
            TakeDamage(damageDealer.GetDamage());
            PlayHitParticles();
            //Debug.Log(other);
            damageDealer.Hit();

            if (applyCameraShake)
            {
                cameraShake.Play();
            }
        }
    }

    void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
            {
                if (!isPlayer)
                {
                    scoreKeeper.AddScore(scoreValue);
                }
                else
                {
                    //scoreKeeper.ResetScore();
                    levelManager.LoadGameOver();
                }
                Destroy(gameObject);
            }
    }

    void PlayHitParticles()
    {
        if (hitParticles != null)
        {
            ParticleSystem particle = Instantiate(hitParticles, transform.position, Quaternion.identity);
            Destroy(particle, particle.main.duration + particle.main.startLifetime.constantMax);
        }
    }

    public int GetHealth()
    {
        return health;
    }
}
