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

        rig.velocity = transform.TransformDirection(Vector3.forward * speed);
        //this.gameObject.transform.position += transform.forward * 7.0f * Time.smoothDeltaTime;
        Destroy(this.gameObject, lifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "lightSaber")
        {
            //Debug.Log("hit");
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
}
