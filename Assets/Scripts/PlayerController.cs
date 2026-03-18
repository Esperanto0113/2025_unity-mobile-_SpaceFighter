using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    bool isFiring = false;

    public FixedJoystick joystick;
    public GameObject bulletFactory;
    public Transform firePosition;
    public float rotateSpeed = 20;
    Vector2 rotateVector = Vector2.zero;

    public TextMeshProUGUI scoreText;
    public GameObject restartText;
    public GameObject quitText;

    public int score = 0;
    public int HP = 50;

    public AudioClip fireSouund;
    AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        UpdateScore();

        restartText.SetActive(false);
        quitText.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        //Vector3 rotateAngle = new Vector3(-rotateVector.y, rotateVector.x, 0);
        Vector3 rotateAngle = new Vector3(-joystick.Vertical, joystick.Horizontal, 0);
        Camera.main.transform.eulerAngles += rotateAngle * rotateSpeed * Time.deltaTime;

        firePosition.rotation = Camera.main.transform.rotation;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        rotateVector = context.ReadValue<Vector2>();
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            //GameObject bullet = Instantiate(bulletFactory, firePosition.position, firePosition.rotation);
            //audioSource.PlayOneShot(fireSouund);
        }
    }

    public void UpdateScore()
    {
        scoreText.text = "Score\n" + score + "\nHP\n" + HP;
        if(HP <= 0)
        {
            GameOver();
        }
    }

    public void Fire()
    {   
        if(isFiring == false){
            GameObject bullet = Instantiate(bulletFactory, firePosition.position, firePosition.rotation);
            audioSource.PlayOneShot(fireSouund);

            isFiring = true;
            StartCoroutine(DelayTime());
        }
    }

    IEnumerator DelayTime()
    {
        yield return new WaitForSeconds(0.2f);
        isFiring = false;
    }

    public void GameOver()
    {
        Time.timeScale = 0;
        restartText.SetActive(true);
        quitText.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("GameScene");
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit(); // 어플리케이션 종료
#endif
    }
}
