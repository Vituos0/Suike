using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Elements")]
    [SerializeField] private AudioSource mergeSource;

    private void Awake()
    {
        MergeManager.onMergeProcess += MergeProcessCallback;
    }

    private void OnDestroy()
    {
        MergeManager.onMergeProcess -= MergeProcessCallback;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void MergeProcessCallback(FruitType fruit , Vector2 mergePos)
    {
        PlayMergeSound();
    }
    public void PlayMergeSound()
    {
        mergeSource.pitch = Random.Range(1.1f, 1.3f);
        mergeSource.Play();
    }
}
