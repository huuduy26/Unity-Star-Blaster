using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Shooting SFX")]
    [SerializeField] AudioClip shootingClip;
    [SerializeField][Range(0, 1)] float shootingVolume = 1f;
    
    [Header("TakeDamageSFX")]
    [SerializeField] AudioClip takeDameClip;
    [SerializeField][Range(0, 1)] float takeDameVolume = 1f;

    static AudioManager instance;

    void Awake() {
        ManagerSingleton();
    }

    void ManagerSingleton()
    {
        //int instanceCount = FindObjectsByType<AudioManager>(FindObjectsSortMode.None).Length;
        //if (instanceCount > 1)
        if (instance != null)
        {
            gameObject.SetActive(false); // de cho chac, lo chua kip destroy cai co thg khac nhay vao
            Destroy(gameObject);
        }
        else
        {
            instance = this; // this o day la nguyen cai AudioManager.cs
            DontDestroyOnLoad(gameObject);
        }
    }

    public void PLayShootingSFX()
    {
        if (shootingClip != null)
        {
            AudioSource.PlayClipAtPoint(shootingClip, Camera.main.transform.position, shootingVolume);
        }
    }

    public void PLayTakeDamageSFX()
    {
        if (takeDameClip != null)
        {
            AudioSource.PlayClipAtPoint(takeDameClip, Camera.main.transform.position, takeDameVolume);
        }
    }
}
