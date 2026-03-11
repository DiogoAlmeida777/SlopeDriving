using UnityEngine;

public class SwitchCamera : MonoBehaviour
{
    public Camera thirdPerson;
    public Camera firstPerson;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        thirdPerson.enabled = true;
        firstPerson.enabled = false;
    }

    void OnCameraChange()
    {
        thirdPerson.enabled = !thirdPerson.enabled;
        firstPerson.enabled = !firstPerson.enabled;
    }

}
