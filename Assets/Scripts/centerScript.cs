using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class centerScript : MonoBehaviour {

    public int center_Count = 0;
    public GameObject player;

	void Update () {
		
	}

    private void OnTriggerEnter(Collider other) {
        if (other.tag == ("Droid")) {
            center_Count++;
            player.GetComponent<PlayerManager>().levelCounter[0] = center_Count;
            
        }
    }

    private void OnTriggerExit(Collider other) {
        if (other.tag == ("Droid")) {
            center_Count--;
            player.GetComponent<PlayerManager>().levelCounter[0] = center_Count;
        }
    }
}
