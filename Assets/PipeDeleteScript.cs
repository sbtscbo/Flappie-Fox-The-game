using UnityEngine;

public class PipeDeleteScript : MonoBehaviour
{
    public float DeleteTimer;
    public float DeleteTime;
    private void Update()
    {
        if (DeleteTimer < DeleteTime)
        {
            DeleteTimer = DeleteTimer + Time.deltaTime;
        }
        else
        {
            GameObject.Destroy(gameObject);
        }
    }
}
