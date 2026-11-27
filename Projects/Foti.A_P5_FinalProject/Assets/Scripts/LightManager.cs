using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class LightManager : MonoBehaviour
{
    // starting power state
    public bool startWithPowerOutage = true;

    // exception for lights that remain on (player flashlight)
    public Light[] exemptLights;

    // debug key for testing
    public bool allowDebugKey = true;

    // array containing all of the lights in the scene that are tagged with "Light"
    private Light[] allSceneLights;
    private List<Material> fixtureMaterials = new List<Material>();
    private bool powerIsOn;

    void Start()
    {
        // finds and identifies all of the active lights in the scene
        allSceneLights = FindObjectsByType<Light>(FindObjectsSortMode.None);

        // finds and identifies all of the active objects tagged with "Light" (just game objects)
        GameObject[] fixtures = GameObject.FindGameObjectsWithTag("Light");
        foreach (GameObject fixture in fixtures)
        {
            MeshRenderer renderer = fixture.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                foreach (Material mat in renderer.materials)
                {
                    if (mat != null && !fixtureMaterials.Contains(mat))
                    {
                        fixtureMaterials.Add(mat);
                    }
                }
            }
        }

        // power begins on and active
        SetPower(!startWithPowerOutage);
    }

    void Update()
    {
        // debugging purposes, uses L to turn the lights on and off
        if (allowDebugKey && Keyboard.current != null && Keyboard.current.lKey.wasPressedThisFrame)
        {
            TogglePower();
        }
    }

    public void TogglePower()
    {
        SetPower(!powerIsOn);
    }

    // if the player successfully completes the wire connecting mini-game and turns the power back on, calls this function and turns the power back on
    public void RestorePower()
    {
        SetPower(true);
    }

    public void SetPower(bool turnOn)
    {
        powerIsOn = turnOn;

        // turns off all of the light components
        foreach (Light lightObj in allSceneLights)
        {
            if (lightObj == null || IsExempt(lightObj)) continue;
            lightObj.enabled = turnOn;
        }

        // turns off all of the emission effets on the game objects
        foreach (Material mat in fixtureMaterials)
        {
            if (mat == null) continue;

            if (turnOn)
            {
                mat.EnableKeyword("_EMISSION");
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            else
            {
                mat.DisableKeyword("_EMISSION");
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
            }
        }
    }

    private bool IsExempt(Light target)
    {
        if (exemptLights == null) return false;
        foreach (Light exempt in exemptLights)
        {
            if (exempt == target) return true;
        }
        return false;
    }
}
