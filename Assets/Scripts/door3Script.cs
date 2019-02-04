using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class door3Script : MonoBehaviour {


    public int door3_Count = 0;
    public GameObject player;

    void Update() {

    }

    private void OnTriggerEnter(Collider other) {
        if (other.tag == ("Droid")) {
            door3_Count++;
            player.GetComponent<PlayerManager>().levelCounter[3] = door3_Count;
        }
    }

    private void OnTriggerExit(Collider other) {
        if (other.tag == ("Droid")) {
            door3_Count--;
            player.GetComponent<PlayerManager>().levelCounter[3] = door3_Count;
        }
    }
}
