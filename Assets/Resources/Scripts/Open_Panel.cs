using UnityEngine;

public class Open_Panel : MonoBehaviour {

    public bool isOpen = false;
    public bool isOpneButtonAuto = true;
    public bool isOpneButtonManual = false;
    public bool isOpenButtonGroup = true;


    public GameObject optionPanel;
    public GameObject showButtonAuto;
    public GameObject showButtonManual;
    public GameObject showButtonGroup;

    void Start() {
        isOpen = false;
        isOpneButtonAuto = true;
        isOpneButtonManual = false;
        isOpenButtonGroup = true;


        optionPanel.SetActive(false);
        showButtonAuto.SetActive(true);
        showButtonManual.SetActive(false);
        showButtonGroup.SetActive(true);


    }
                   
    public void OpenOptionsPanel() {
        if(isOpen == false) {
            isOpen = true;
                
            optionPanel.SetActive(true);

        } else {
            isOpen = false;

            optionPanel.SetActive(false);

        }
    }

    public void ShowAuto() {
        if (isOpneButtonAuto == true) {
            isOpneButtonAuto = false;
            isOpneButtonManual = true;
            isOpenButtonGroup = false;


            showButtonAuto.SetActive(false);
            showButtonManual.SetActive(true);
            showButtonGroup.SetActive(false);


        } else {
            isOpneButtonAuto = true;
            isOpneButtonManual = false;
            isOpenButtonGroup = true;


            showButtonAuto.SetActive(true);
            showButtonManual.SetActive(false);
            showButtonGroup.SetActive(true);

        }
    }

    public void ShowManual() {
        if (isOpneButtonAuto == false) {
            isOpneButtonAuto = true;
            isOpneButtonManual = false;
            isOpenButtonGroup = true;


            showButtonAuto.SetActive(true);
            showButtonManual.SetActive(false);
            showButtonGroup.SetActive(true);


        }
        else {
            isOpneButtonAuto = false;
            isOpneButtonManual = true;
            isOpenButtonGroup = false;


            showButtonAuto.SetActive(false);
            showButtonManual.SetActive(true);
            showButtonGroup.SetActive(false);


        }
    }
}