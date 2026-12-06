using UnityEngine;
using UnityEngine.SceneManagement;
public class restart : MonoBehaviour
{
    public float restartTime = 1;
    bool restartNow; float resetTime;
    void Update()
    {
        if (restartNow && Time.time >= resetTime)
        {
            restartNow = false; Time.timeScale = 1;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
    public void restartGame()
    {
        if (restartNow) return;
        resetTime = Time.time + Mathf.Max(0, restartTime); restartNow = true;
    }
}
