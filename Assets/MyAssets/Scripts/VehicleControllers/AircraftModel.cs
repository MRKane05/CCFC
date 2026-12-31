using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//A base class for setting up the apparence of one of our models. This handles things like colour and maybe later textures
public class AircraftModel : MonoBehaviour {
	public GameObject modelBase;	//This'll be a LOD group
	public GameObject outlineBase;  //And this'll be a LOD group

	public Material modelMat;
	public Material outlineMat;

	public GameObject[] CannonEmpties; //these are the empties attached to our aircraft that denote cannons
	public AttachedGun[] ourGunMP;
	public Engine[] engines; //well this is either as simple or as complicated as we want to make it really...

	//PROBLEM: The secondaries need better handling (way better handling!)
	public List<SecondaryWeaponAttachment> AvaliableSecondaryWeapons = new List<SecondaryWeaponAttachment>();
	public SecondaryWeapon_Base attachedSecondary;


	int cannon_current = 0;

	void Start () {
		//Sort out our materials

		LODGroup lodGroup = modelBase.GetComponent<LODGroup>();
		if (lodGroup)
        {
			modelMat = new Material(modelBase.transform.GetChild(0).GetComponent<Renderer>().sharedMaterial);
			foreach (Transform child in modelBase.transform)
            {
				child.GetComponent<Renderer>().material = modelMat;
            }
        } else
        {
			modelMat = new Material(modelBase.GetComponent<Renderer>().sharedMaterial);
			modelBase.GetComponent<Renderer>().material = modelMat;
		}
		//And our outline (which will be used for targeting)
		LODGroup outlineLodGroup = modelBase.GetComponent<LODGroup>();
		if (outlineLodGroup)
		{
			outlineMat = new Material(outlineBase.transform.GetChild(0).GetComponent<Renderer>().sharedMaterial);
			foreach (Transform child in outlineBase.transform)
			{
				child.GetComponent<Renderer>().material = outlineMat;
			}
		}
		else
		{
			outlineMat = new Material(outlineBase.GetComponent<Renderer>().sharedMaterial);
			outlineBase.GetComponent<Renderer>().material = modelMat;
		}
	}

	public virtual void setAircraftColor(Color newColor)
    {
		if (modelMat)
        {
			modelMat.SetColor("_AircraftCol", newColor);
        }
    }

	public virtual void DoVehicleSetup(AircraftController aircraftController)
    {

		ourGunMP = new AttachedGun[CannonEmpties.Length];
		for (int i = 0; i < ourGunMP.Length; i++)
		{
			ourGunMP[i] = CannonEmpties[i].GetComponent<AttachedGun>();
			ourGunMP[i].baseVehicle = gameObject;
			ourGunMP[i].setController(aircraftController);
		}

		engines = gameObject.GetComponentsInChildren<Engine>(); //gets all of these...
	}

	public void SetEnginePitch(float toThis)
    {
		if (engines.Length == 0) { return; }
		for (int i = 0; i < engines.Length; i++)
		{
			engines[i].setPitch(toThis); //almost doesn't seem dynamic enough...
		}
	}

	public void FireCannons()
    {
		ourGunMP[cannon_current].doFireEffect();
		cannon_current++;
		cannon_current = cannon_current % ourGunMP.Length;
	}

	public void SetAsTarget(bool bIsPlayerTarget)
    {
		if (outlineMat)
			outlineMat.SetColor("_Color", bIsPlayerTarget ? Color.red : Color.black);
	}
}
