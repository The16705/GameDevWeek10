using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIScript : MonoBehaviour
{
    [SerializeField] GameObject TeksJudul;
    [SerializeField] GameObject PlayButton;
    [SerializeField] GameObject OptionButton;
    [SerializeField] GameObject OptionPanel;
    // Start is called before the first frame update
    void Start()
    {
       iTween.MoveFrom(TeksJudul, iTween.Hash("y", 1000, "time",
        2f,"delay",0f,"easeType","easeOutBounce"));
        iTween.ScaleFrom(PlayButton, iTween.Hash("x", 0, "y", 0, "time", 2f, "delay", 1f,
        "easeType", "easeOutQuart"));
        iTween.ScaleFrom(OptionButton, iTween.Hash("x", 0, "y", -10, "time", 2f, "delay", 2f, "easeType",
        "easeOutQuart",
        "oncomplete","selesaianim", "oncompletetarget", this.gameObject));
        }
        void selesaianim() {
        Debug.Log("selesai sudah animasinya");
        this.transform.Find("Main").Find("isiContent").GetComponent<Image>().color = Color.yellow; 
            }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void gantiScene()
    {
        SceneManager.LoadScene("health");
    }

    public void showOption()
    {
        OptionPanel.SetActive(true);
    }

    public void closeOption()
    {
        OptionPanel.SetActive(false);
    }
}
