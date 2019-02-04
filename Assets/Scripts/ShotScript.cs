using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShotScript : MonoBehaviour {

    private GameObject player;
    private Rigidbody rig;

    public float lifeTime = 2f;
    public float speed;


    private void Start()
    {
        rig = GetComponent<Rigidbody>();
    }

    void Update () {
        player = GameObject.Find("Camera (eye)");
        if (player.GetComponent<PlayerManager>().isShield) {
            this.gameObject.GetComponent<Collider>().isTrigger = false;
        }
        else {
            this.gameObject.GetComponent<Collider>().isTrigger = true;
        }

        rig.velocity = transform.TransformDirection(Vector3.forward * speed);
        Destroy(this.gameObject, lifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "lightSaber")
        {
            this.gameObject.transform.Rotate(0,180,0);
            //GameObject parentDroid = GameObject.FindGameObjectWithTag("Droid");
            //Vector3 Direction = this.gameObject.transform.position - parentDroid.transform.position;
            //rig.velocity = transform.TransformDirection(Direction * speed);
            //rig.MovePosition(Vector3.Lerp(transform.position, parentDroid.transform.position, Time.deltaTime));
            //transform.position = Vector3.MoveTowards(transform.position, GameObject.FindWithTag("Droid").transform.position, speed*Time.deltaTime);
            //this.gameObject.transform.Rotate(Direction.x,Direction.y,Direction.z);
            //Destroy(this.gameObject.transform.parent, lifeTime);
        }
    }
    private void OnCollisionEnter(Collision collision) {
        if (collision.collider.tag == "Shield") {

            Debug.Log("Hitting shield");
            this.gameObject.transform.Rotate(0, 180, 0);
        }
    }
}
