using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class trainingManager : MonoBehaviour {

    public GameObject trainingDroidPrefab;
    private GameObject trainingDroid;
    public GameObject[] spawnSpots;

    public bool isDroid;

    private void Start() {
        spawnSpots[0].transform.position = this.gameObject.transform.position;
    }
    void Update () {

        trainingDroid = GameObject.Find("Training Droid(Clone)");
        if (trainingDroid) {
            isDroid = true;
        }
        else {
            Debug.Log("Droid is destroyed and a new one hasn't been spawned yet!");
            isDroid = false;
        }

        if (!isDroid) {
            GameObject.Instantiate(trainingDroidPrefab, spawnSpots[Random.Range(1,4)].transform.position, spawnSpots[Random.Range(0, 3)].transform.rotation);
            GameObject.Find("Training Droid(Clone)").GetComponent<DroidBehavior>().inPosition = true;
        }
    }



}
