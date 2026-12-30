using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkyboxDriver : MonoBehaviour {
	public Material sceneSkybox;
	Vector3 startPosition = Vector3.zero;
	// Use this for initialization
	void Start () {
		startPosition = gameObject.transform.position;
	}
	
	// Update is called once per frame
	void LateUpdate () {
		if (sceneSkybox)
		{
			Vector3 offsetPos = gameObject.transform.position - startPosition;
			sceneSkybox.SetVector("_CameraOffset", new Vector4(offsetPos.x, offsetPos.y, offsetPos.z, 0));
		}
	}
}
