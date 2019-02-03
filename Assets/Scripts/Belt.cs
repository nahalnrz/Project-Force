using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Belt : MonoBehaviour {

    public bool isMounted;
    private bool lighsaberActive;

    public GameObject lightsaber_belt;
    public GameObject controller_right;
    public GameObject controller_left;

    private void Update() {

        if (lightsaber_belt.activeSelf) {

            isMounted = true;
        }
        else {
            isMounted = false;
        }

        //test
        if (Input.GetKey(KeyCode.Alpha0)){

            lightsaber_belt.SetActive(false);
        }

    }

    //this section checks whether a collision happens between either controller and mounts or dismounts the lightsaber 
    //depending on the state of isMount

    private void OnTriggerStay(Collider other) {

        if (isMounted) {
            /*** here you need to add the trigger pressing condition for the controller */
            if (other.name == "Controller (left)") {
                controller_left.GetComponent<controllerManager>().lightsaberActivate = true;
                lightsaber_belt.SetActive(false);
            }
            if (other.name == "Controller (right)") {
                controller_right.GetComponent<controllerManager>().lightsaberActivate = true;
                lightsaber_belt.SetActive(false);
            }
        }
        /*** here you need to add the trigger pressing condition for the controller */
        if(!isMounted){
            if (other.name == "Controller (left)") {
                if (!controller_left.GetComponent<controllerManager>().isBeamActive) {
                    controller_left.GetComponent<controllerManager>().lightsaberActivate = false;
                    lightsaber_belt.SetActive(true);
                }
                else {

                    Debug.Log("Can not mount lightsaber to belt, deactivate beam first!");
                }
            }
            if (other.name == "Controller (right)") {
                if (!controller_right.GetComponent<controllerManager>().isBeamActive) {
                    controller_right.GetComponent<controllerManager>().lightsaberActivate = false;
                    lightsaber_belt.SetActive(true);
                }
                else {

                    Debug.Log("Can not mount lightsaber to belt, deactivate beam first!");
                }

            }


        }


    }
}
