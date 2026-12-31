using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudViewOcclusion : MonoBehaviour {

	// Use this for initialization
	void Start () {
		
	}

    private void OnTriggerEnter(Collider other)
    {
        Debug.LogError("Object entered cloud");
    }
}
