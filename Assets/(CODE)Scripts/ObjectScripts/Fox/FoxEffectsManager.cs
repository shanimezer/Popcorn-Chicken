using System.Collections.Generic;
using UnityEngine;

public class FoxEffectsManager : MonoBehaviour
{
    //consider making this a list and moving the names to the objecteffect class
    private Dictionary<string, ObjectEffect> EffectDictionary = new Dictionary<string, ObjectEffect>();
    public Fox FoxScript;

    void FixedUpdate()
    {
        RunEffectTick();
    }

    public void RunEffectTick()
    {
        if (EffectDictionary.Count <= 0)
        {
            FoxScript.SpeedModifier = 0;
            return;
        }
        List<string> effectNamesToRemove = new List<string>();
        foreach (KeyValuePair<string, ObjectEffect> effect in EffectDictionary)
        {
            effect.Value.EffectDuration += -1;
            if (effect.Value.EffectDuration <= 0)
            {
                effectNamesToRemove.Add(effect.Key);
            }
        }

        FoxScript.SpeedModifier = GetTotalEffectSpeedPower();

        if (effectNamesToRemove.Count >= 1)
        {
            foreach (string effectNames in effectNamesToRemove)
            {
                EffectDictionary.Remove(effectNames);
                if (effectNames == "StunFox") 
                {
                    FoxScript.SetFoxToStunnedMode(false);
                }
            }
        }

    }

    private float GetTotalEffectSpeedPower()
    {
        float modifiedSpeed = 0;
        foreach (KeyValuePair<string, ObjectEffect> effect in EffectDictionary)
        {
            //Debug.Log($"Calculating, adding {effect.Key} power {effect.Value.EffectPower} duration {effect.Value.EffectDuration}");
            modifiedSpeed = modifiedSpeed + effect.Value.EffectPower;
        }

        //Debug.Log($"current modified speed {modifiedSpeed},with {EffectDictionary.Count} effects, effect");
        return modifiedSpeed;
    }

    public void AddEffect(string effectName, int effectDuration, float effectPower)
    {
        if (EffectDictionary.Count != 0)
        {
            if (GetEffectExists(effectName, effectDuration))
            {
                return;
            }
        }

        ObjectEffect objectEffectToAdd = new ObjectEffect();
        objectEffectToAdd.EffectDuration = effectDuration;
        objectEffectToAdd.EffectPower = effectPower;
        EffectDictionary.Add(effectName, objectEffectToAdd);
    }
    private bool GetEffectExists(string effectName, int effectDuration)
    {
        foreach (KeyValuePair<string, ObjectEffect> effect in EffectDictionary)
        {
            if (effect.Key == effectName)
            {
                effect.Value.EffectDuration += effectDuration;
                return true;
            }
        }
        return false;

    }
    public void PlayMudSound()
    {
        if (EffectDictionary.ContainsKey("MudSlow"))
        {
            SoundManager.instance.PlaySound2D("Mud");
        }

    }
}
