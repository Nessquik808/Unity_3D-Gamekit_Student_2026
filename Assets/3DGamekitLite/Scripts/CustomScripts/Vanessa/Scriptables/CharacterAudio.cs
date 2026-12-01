using UnityEngine;
using FMODUnity;
using FMODUnity;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "CharacterAudio", menuName = "Scriptable Objects/CharacterAudio")]
public class CharacterAudio : ScriptableObject
{
    [Header("Foleysounds")] 
    public EventReference footstepEvent; 
    public EventReference jumpEvent;
    public EventReference landEvent;

    [FormerlySerializedAs("meleeAttack")] [Header("Attack sounds")] 
    public EventReference meleeAttackEvent; 
}
