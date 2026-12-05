using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D rigidbody;
    public InputAction FlapAction;
    public float FlapStrength;
    public GameObject birdobject;
    public GameObject GameOverScreen;
    public GameObject FailSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameOverScreen.SetActive(false);
        FlapAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if (FlapAction.WasPressedThisFrame())
        {
            rigidbody.linearVelocity = (Vector2.up * FlapStrength);
        }


    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject.Destroy(birdobject);
        ShowGameOver();
    }
    public void ShowGameOver()
    {
        GameOverScreen.SetActive(true);
        FailSound.SetActive(true);

    }
    

}
