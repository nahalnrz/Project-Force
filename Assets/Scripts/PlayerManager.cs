using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour {

    public int healthCnt = 200;
    public int healLimit;
    private bool isMounted;
    private bool lowPower;

    public GameObject controller_left;
    public GameObject controller_right;

	void Start () {
		
	}

    void Update()
    {
        if (healthCnt < healLimit) {
            lowPower = true;
            controller_left.GetComponent<controllerManager>().lowPower = true;
            controller_right.GetComponent<controllerManager>().lowPower = true;
        }

    }

	
    private void OnTriggerEnter(Collider other)
    {
        // This statement should keep count how often the player gets hit by laser beams from the training droids	
        if (other.tag == "Beam") {
            healthCnt--;
        }
    }


}
