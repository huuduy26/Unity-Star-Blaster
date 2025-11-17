using UnityEngine;

public class DamageDealer : MonoBehaviour
{
    [SerializeField] int damage = 10;

    AudioManager audioManager;

    void Start()
    {
        audioManager = FindFirstObjectByType<AudioManager>();    
    }

    public int GetDamage()
    {
        return damage;
    }

    public void Hit()
    {
        audioManager.PLayTakeDamageSFX();
        Destroy(gameObject);
    }
}
