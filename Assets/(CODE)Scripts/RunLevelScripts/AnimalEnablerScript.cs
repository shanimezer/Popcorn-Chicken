//using Unity.Android.Gradle;
//using Unity.Android;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class AnimalEnablerScript : MonoBehaviour
{
    //enables all of it's child objects
    //enabling a fox with chicken enabler method causes missing refrence error

    public void SetElementsActive(bool IsActive, bool DoHideFoxes = false)
    {
        Debug.Log("Enabling Elements");
        for (int i = 0; i < transform.childCount; i++)
        {
            UnityEngine.Transform Element = transform.GetChild(i);

            switch (Element.tag)
            {
                case "fox":
                    if (DoHideFoxes) 
                    {
                        Element.gameObject.SetActive(false);
                    }
                    else 
                    { 
                        SetFoxActive(Element, IsActive);
                    }
                    break;
                case "Chicken":
                    SetChickenActive(Element, IsActive);
                    break;
                case "Egg":
                    SetEggActive(Element, IsActive);
                    break;
                case "Dummy":
                    SetDummyActive(Element, IsActive);
                    break;
                case "Spawner":
                    SetSpawnerActive(Element, IsActive);
                    break;
            }
        }
    }

    private void SetFoxActive(UnityEngine.Transform Element, bool IsActive)
    {
        Element.GetComponent<Animator>().enabled = IsActive;
        Element.GetComponent<Fox>().enabled = IsActive;
        Element.GetComponent<CircleCollider2D>().enabled = IsActive;
        //ObjectEffectSctipt
        Element.GetComponent<FoxEffectsManager>().enabled = IsActive;
        PauseStunParticleEffect(Element, !IsActive);
        //hide fox stun indicator
        UnityEngine.Transform FoxStunIndicator = GetParticleEffectObjectByTag(Element, "FoxStunIndicator");
        if (!Element.GetComponent<Fox>().WasStunned) 
        {
            FoxStunIndicator.gameObject.SetActive(IsActive);
        }
        
    }

    private void PauseStunParticleEffect(UnityEngine.Transform ParticleOwner, bool DoPause)
    {
        ParticleSystem childParticleSystem = GetParticleEffectObjectByTag(ParticleOwner, "FoxStun").GetComponent<ParticleSystem>();
        if (DoPause == true)
        {
            childParticleSystem.Pause();
        }
        else
        {
            childParticleSystem.Play();
        }
        return;
        
    }

    private UnityEngine.Transform GetParticleEffectObjectByTag(UnityEngine.Transform ParticleOwner,string Tag) 
    {
        UnityEngine.Transform ParticleObject = null;
        for (int i = 0; i < ParticleOwner.childCount; i++)
        {
            UnityEngine.Transform tempChild = ParticleOwner.GetChild(i);
            if (tempChild.tag == Tag)
            {
                ParticleObject = tempChild;
            }
        }
        return ParticleObject;
    }

    private void SetChickenActive(UnityEngine.Transform Element, bool IsActive)
    {
        Element.GetComponent<Animator>().enabled = IsActive;
        Element.GetComponent<ChickenWalk>().enabled = IsActive;
        if (Element.GetComponent<ExplosionForce>() != null) 
        {
            Element.GetComponent<ExplosionForce>().enabled = IsActive;
        }
        Element.GetComponent<BoxCollider2D>().enabled = IsActive;
    }

    private void SetEggActive(UnityEngine.Transform Element, bool IsActive)
    {
        //Element.GetComponent<Animator>().enabled = IsActive;
        Element.GetComponentInChildren<Animator>().enabled = IsActive;

        EggObjectScript eggScript = Element.GetComponentInChildren<EggObjectScript>();
        if (!eggScript.isGrowing)
        {
            Element.GetComponent<BoxCollider2D>().enabled = IsActive;
        }
        eggScript.enabled = IsActive;
        

        
    }

    private void SetDummyActive(UnityEngine.Transform Element, bool IsActive)
    {
        //Element.GetComponent<Animator>().enabled = IsActive;
        if (Element.GetComponent<ExplosionForce>() != null)
        {
            Element.GetComponent<ExplosionForce>().enabled = IsActive;
        }
        Element.GetComponent<BoxCollider2D>().enabled = IsActive;
    }

    private void SetSpawnerActive(UnityEngine.Transform Element, bool IsActive)
    {
        
        if (Element.GetComponent<ChickenSpawner>() != null)
        {
            Element.GetComponent<ChickenSpawner>().enabled = IsActive;
        }
    }
}
