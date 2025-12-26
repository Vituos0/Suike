using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingsManager : MonoBehaviour
{

    [Header("Elements")]
    [SerializeField] private GameObject resetPrompt;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ResetButtonCallback()
    {
        resetPrompt.SetActive(true);
    }
    public void ResetProgressYes()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene(0);
    }
    public void ResetProgressNo()
    {
        resetPrompt.SetActive(false);
    }
}
