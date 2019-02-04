using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class door4Script : MonoBehaviour {


    public int door4_Count = 0;
    public GameObject player;

    void Update() {

    }

    private void OnTriggerEnter(Collider other) {
        if (other.tag == ("Droid")) {
            door4_Count++;
            player.GetComponent<PlayerManager>().levelCounter[4] = door4_Count;
        }
    }

    private void OnTriggerExit(Collider other) {
        if (other.tag == ("Droid")) {
            door4_Count--;
            player.GetComponent<PlayerManager>().levelCounter[4] = door4_Count;
        }
    }
}
