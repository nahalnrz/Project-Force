using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShieldScript : MonoBehaviour {
    private GameObject Shield;
    public bool isShield;

	void Start () {
        Shield = GameObject.Find("Camera (eye)");
	}
	

	void Update () {

        Shield.GetComponent<PlayerManager>().isShield = isShield;
        //Debug.Log(Shield.GetComponent<PlayerManager>().isShield);
	}
    private void OnTriggerEnter(Collider other) {
        if (other.name == "Controller (right)" || other.name == "Controller (left)") {
            isShield = true;
        }

    }
    private void OnTriggerExit(Collider other) {
        if (other.name == "Controller (right)" || other.name == "Controller (left)") {
            isShield = false;
        }

    }
}
