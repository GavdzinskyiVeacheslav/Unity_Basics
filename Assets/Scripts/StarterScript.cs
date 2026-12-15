using System.Collections;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] int myNumber;
    [SerializeField] string myName;
    [SerializeField] bool myChoice;
    int myOtherNumber;
    [SerializeField] GameObject myGate;
    [SerializeField] GameObject name1;
    [SerializeField] GameObject name2;
    [SerializeField] GameObject firstButton;

    [SerializeField] GameObject fadeIn;
    [SerializeField] GameObject fadeOut;
    [SerializeField] GameObject hiddenSphere;

    [SerializeField] AudioSource ding;


    void Start()
    {
        myNumber = 3;
        myChoice = true;
        StartCoroutine(MySequence());
    }

    void Update()
    {
        if (myNumber == 4 && myChoice == true)
        {
            myName = "Jimmy";
            // myGate.SetActive(true);
            name1.GetComponent<TMPro.TMP_Text>().text = "My Number: " + myNumber + " My Name: " + myName;
            name2.GetComponent<TMPro.TMP_Text>().text = "_________";
        }
        else
        {
            myName = "Fred";
            // myGate.SetActive(false);
            name2.GetComponent<TMPro.TMP_Text>().text = "Fred is active";
            name1.GetComponent<TMPro.TMP_Text>().text = "Jimmy is inactive";
        }

        if (myNumber == 0)
        {
            name1.GetComponent<TMPro.TMP_Text>().text = "";
            name2.GetComponent<TMPro.TMP_Text>().text = "";
        }
    }

    public void OpenGate()
    {
        myGate.GetComponent<Animator>().Play("GateSwing");
    }

    public void HideButton()
    {
        // firstButton.SetActive(false);
        ding.Play();
    }

    IEnumerator MySequence() 
    {
        yield return new WaitForSeconds(0.5f);
        fadeIn.SetActive(false);
        myGate.GetComponent<Animator>().Play("GateSwing");
        yield return new WaitForSeconds(4);
        firstButton.SetActive(false);
        yield return new WaitForSeconds(2);
        hiddenSphere.SetActive(true);
        yield return new WaitForSeconds(2);
        fadeOut.SetActive(true);
    }

}
