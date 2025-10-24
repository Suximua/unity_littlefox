using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

public class FMODEvents : MonoBehaviour
{

    [field: Header("Cherry SFX")]
    [field: SerializeField] public EventReference CherrySound { get; private set; }

    [field: Header("Player SFX")]
    [field: SerializeField] public EventReference PlayerSteps { get; private set; }
    
    [field: Header("Eagle SFX")]
    [field: SerializeField] public EventReference EagelFly { get; private set; }

    [field: Header("Frog SFX")]
    [field: SerializeField] public EventReference FrogJump { get; private set; }

    [field: Header("Ambience")]
    [field: SerializeField] public EventReference Fire { get; private set; }

    [field: Header("Music")]
    [field: SerializeField] public EventReference music { get; private set; }

    public static FMODEvents instance { get; private set; }

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("Found more than one FMOD Events instance in the scene.");
        }   
        instance = this;
    }
}
