using UnityEngine;
using FMODUnity;
using FMODUnity;

[CreateAssetMenu(fileName = "CharacterAudio", menuName = "Scriptable Objects/CharacterAudio")]
public class CharacterAudio : ScriptableObject
{
    [Header("Foleysounds")] 
    public EventReference footstepEvent; 
    public EventReference jumpEvent;
    public EventReference landEvent;

    [Header("Attack sounds")] 
    public EventReference meleeAttack; 
}
