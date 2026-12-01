using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class EllenAudio : MonoBehaviour
{

    [SerializeField] private CharacterAudio ellenAudioData;
    
    private EventInstance meleeInstance;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void MeleeAudioPlay(int comboValue, GameObject meleeObj)
    {
        //Initializes the meleeInstance with reference to the MeleeAttack EventReference that is held by ellenAudioData 
        meleeInstance = RuntimeManager.CreateInstance(ellenAudioData.meleeAttackEvent);
        
        //Attaches the newly created EventInstance to a unique GameObject that is received to the Methode 
        RuntimeManager.AttachInstanceToGameObject(meleeInstance, meleeObj);
        
        //Sets the FMOD parameter by reference to its name, and sets it with the unique value from each animation 
        meleeInstance.setParameterByName("ComboValue", comboValue);
        
        //Starts/Plays the EventInstance 
        meleeInstance.start();
        
        //Releases all the resources connected to this EventInstance 
        meleeInstance.release();
        meleeInstance.clearHandle();
        
        //Debug.Log("combo is:  " + comboValue);
    }
    public void FootstepAudioPlay(string tag, GameObject footObj)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(ellenAudioData.footstepEvent);
        RuntimeManager.AttachInstanceToGameObject(eventInstance, footObj);
        eventInstance.setParameterByNameWithLabel("SurfaceType", tag);
        eventInstance.start();
        eventInstance.release();
        eventInstance.clearHandle();
    }
}
