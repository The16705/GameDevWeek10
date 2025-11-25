using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HP : MonoBehaviour
{
    public Image health;
    private GameObject hero;
    private Transform cam;
    // Start is called before the first frame update
    void Start()
    {
        hero = GameObject.Find("hero");
        cam = Camera.main.transform;
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.LookAt(cam);
        if(Input.GetKeyDown(KeyCode.Space))
        {
            health.fillAmount -= 0.1f;
        }

        if(health.fillAmount == 0){
            Destroy(hero);
        }
    }

  
}

