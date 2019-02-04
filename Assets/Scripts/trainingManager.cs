using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class trainingManager : MonoBehaviour {

    public GameObject trainingDroidPrefab;
    private GameObject trainingDroid;
    public GameObject[] spawnSpots;

    public bool isDroid;

    public float timer;
    public float timeLimit;
   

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
        //if (GameObject.Find("Training Droid(Clone)") && GameObject.Find("Training Droid(Clone)").GetComponent<DroidBehavior>().isHalfLife && isDroid) {
        //    GameObject.Instantiate(trainingDroidPrefab, spawnSpots[Random.Range(1, 4)].transform.position, spawnSpots[Random.Range(0, 3)].transform.rotation);
        //    GameObject.Find("Training Droid(Clone)").GetComponent<DroidBehavior>().isHalfLife = false;
        //    //timer += Time.deltaTime;
        //    //if (timer > timeLimit) {
        //    //    GameObject.Find("Training Droid(Clone)").GetComponent<DroidBehavior>().inPosition = true;
        //    //    timer = 0;
        //    //}
        //}
        ////if (GameObject.Find("Training Droid(Clone)") && GameObject.Find("Training Droid(Clone)").GetComponent<DroidBehavior>().isDestroyed) {
        ////    GameObject.Find("Training Droid(Clone)").GetComponent<DroidBehavior>().inPosition = true;
        ////    GameObject.Find("Training Droid(Clone)").GetComponent<DroidBehavior>().isDestroyed = false;
        ////}

        if (!isDroid) {
            GameObject.Instantiate(trainingDroidPrefab, spawnSpots[Random.Range(1,4)].transform.position, spawnSpots[Random.Range(0, 3)].transform.rotation);
            GameObject.Find("Training Droid(Clone)").GetComponent<DroidBehavior>().inPosition = true;
        }
    }



}
