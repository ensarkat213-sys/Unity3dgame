using UnityEngine;

public class EggCollectible : MonoBehaviour ,ICollectible
{
    
    public void Collect()
    {
        GameManager.Instance.OnEggCollected();
        CameraShake.instance.ShakeCamera(0.5f, 0.5f);
        Destroy(gameObject);
    }

}
