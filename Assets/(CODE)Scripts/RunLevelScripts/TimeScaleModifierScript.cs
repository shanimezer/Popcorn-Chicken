using System;
using UnityEngine;

public class TimeScaleModifierScript : MonoBehaviour
{
    //slowdowntime method (amount slow, duration)
    //default time speed (for easy mode)

    [SerializeField] private float DefaultTimeScale = 1;
    private float RealWorldTimeTick;
    private bool DoTickTime;

    [SerializeField] public float DefaultAmount = 0.5f;
    [SerializeField] private float DefaultDuration = 100f;

    private void Start()
    {
        Time.timeScale = DefaultTimeScale;
    }

    private void Update()
    {
        
        if (RealWorldTimeTick > 0) 
        {
            RealWorldTimeTick -= Time.unscaledDeltaTime;
        }
        else
        {
            if (DoTickTime) 
            {
                Time.timeScale = DefaultTimeScale;
                DoTickTime = false;
            }
            
        }
    }

    public void SlowDownTime() 
    {
        DoTickTime = true;
        Time.timeScale = Math.Clamp(DefaultAmount,0f,4f);
        RealWorldTimeTick = DefaultDuration;
        Debug.Log("slowingTime");

    }

    public static void TriggerTimeSlow()
    {
        TimeScaleModifierScript tempTime = FindAnyObjectByType<TimeScaleModifierScript>();
        if (tempTime != null)
        {
            tempTime.SlowDownTime();
        }

    }
}
