using UnityEngine;
using UnityEngine.SceneManagement;

public class Lev1endcheck : MonoBehaviour
{
    void Update()
    {
        if (GameObject.FindObjectsOfType<Enemy>().Length == 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}