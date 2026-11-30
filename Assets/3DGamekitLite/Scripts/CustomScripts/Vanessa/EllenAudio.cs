using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class EllenAudio : MonoBehaviour
{

    [SerializeField] private CharacterAudio ellenAudioData;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void MeleeAudioPlay(int comboValue)
    {
        Debug.Log("combo is:  " + comboValue);
    }
}
