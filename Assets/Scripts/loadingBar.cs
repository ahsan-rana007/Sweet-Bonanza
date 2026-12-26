using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class loadingBar : MonoBehaviour
{
    public Animator splashAnimator;
    [Range(1, 20)]
    public float loadingTime;

    void Start()
    {
        StartCoroutine(loadingScreen());
    }

    IEnumerator loadingScreen()
    {
        splashAnimator.SetFloat("Speed", (1f / loadingTime));
        yield return new WaitForSeconds(loadingTime - 1f);
        SceneManager.LoadScene(1);
    }
}
