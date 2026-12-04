using UnityEngine;
using System.Collections;

public class Mode_Automatic : MonoBehaviour {

    public GameObject[] BlockColours;
    public bool flag;
    private Coroutine myCoroutine;

    //Corrutina(IEnumerator)
    private IEnumerator AutomaticFunction() {
        ChangeRed();
        yield return new WaitForSeconds(2.5f);

        ChangeYellow();
        yield return new WaitForSeconds(2.5f);

        ChangeGreen();
        yield return new WaitForSeconds(2.5f);

        flag = false;
        StartAutomatic();

    }

    //LLamada a la Corrutina
    public void StartAutomatic() {

        if(flag == false) {
            flag = true;
            myCoroutine = StartCoroutine(AutomaticFunction());

        }
    }

    //Parar una Corrutina especifica
    public void StopOneCoroutine() {
        StopCoroutine(myCoroutine);
        flag = false;
        myCoroutine = null;

    }
    
    public void ChangeRed() {
        BlockColours[0].SetActive(true);
        BlockColours[1].SetActive(false);
        BlockColours[2].SetActive(false);

    }

    public void ChangeYellow() {
        BlockColours[0].SetActive(false);
        BlockColours[1].SetActive(true);
        BlockColours[2].SetActive(false);

    }

    public void ChangeGreen() {
        BlockColours[0].SetActive(false);
        BlockColours[1].SetActive(false);
        BlockColours[2].SetActive(true);

    }
}