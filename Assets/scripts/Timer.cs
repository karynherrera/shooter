using UnityEngine;

public class Timer : MonoBehaviour
{

    public int minutes;
    public float seconds;

    string timeString;
    void Start()
    {
        actualizar();
    }

    void Update()
    {
        seconds += Time.deltaTime;
        if (seconds >= 60)
        {
            seconds = 0;
            minutes += 1;
        }
        actualizar();
    }

    void actualizar() { 
        if(seconds < 9.5f)
        {
            timeString = "0" + minutes.ToString() + ":0" + seconds.ToString("f0");
        }
        else
        {
            if (minutes > 60)
            {
                timeString = minutes.ToString() + ":" + seconds.ToString("f0");
            }
            else
            {
                timeString = "0" + minutes.ToString() + ":" + seconds.ToString("f0");
            }
            
        }
            
    }

  
    public void saveTime()
    {
       PlayerPrefs.SetString("playerTime",timeString);
    }
}
