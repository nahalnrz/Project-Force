using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour {

    public int healthCnt = 200;

	void Start () {
		
	}


    void Update()
    {


    }

	// This section should keep count how often the player gets hit by laser beams from the training droids	
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Beam") {
            healthCnt--;
        }
    }

}
