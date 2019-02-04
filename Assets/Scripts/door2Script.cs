using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class door2Script : MonoBehaviour {


    public int door2_Count = 0;
    public GameObject player;

    void Update() {

    }

    private void OnTriggerEnter(Collider other) {
        if (other.tag == ("Droid")) {
            door2_Count++;
            player.GetComponent<PlayerManager>().levelCounter[2] = door2_Count;
        }
    }

    private void OnTriggerExit(Collider other) {
        if (other.tag == ("Droid")) {
            door2_Count--;
            player.GetComponent<PlayerManager>().levelCounter[2] = door2_Count;
        }
    }
}
