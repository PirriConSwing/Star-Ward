using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] GameObject DestroyVFX;


    GameSceneManager gameSceneManager;

    private void Start()
    {
        gameSceneManager = FindFirstObjectByType<GameSceneManager>();
    }
    private void OnTriggerEnter(Collider other)
    {
        gameSceneManager.ReloadLevel();
        Instantiate(DestroyVFX, transform.position, Quaternion.identity);
        Destroy(this.gameObject);
            
    }
}
