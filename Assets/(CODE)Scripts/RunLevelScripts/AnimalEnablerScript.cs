using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class AnimalEnablerScript : MonoBehaviour
{
    //enables all of it's child objects
    //enabling a fox with chicken enabler method causes missing refrence error

    public void SetElementsActive(bool IsActive, bool DoHideFoxes = false)
    {
        Debug.Log("enabling foxes");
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

            }
        }
    }

    private void SetFoxActive(UnityEngine.Transform Element, bool IsActive)
    {
        Element.GetComponent<Animator>().enabled = IsActive;
        Element.GetComponent<Fox>().enabled = IsActive;
        Element.GetComponent<CircleCollider2D>().enabled = IsActive;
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
}
