using UnityEngine;
using System.Collections;

//we're extending this a little to be able to handle anything that's positioned on screen
public class NGUI_ObjectTracker : MonoBehaviour {
	
	public Camera gameCamera;
	public GameObject trackingObject; //should be private I suppose...
	public RectTransform rectTrans;

	//The camera that renders the canvas, which is NOT the game camera. For a Screen Space - Overlay canvas this
	//must be null: given a camera, ScreenPointToLocalPointInRectangle raycasts from it onto the canvas plane,
	//which only lands correctly when that camera faces the plane (the "one hemisphere" bug).
	protected Camera uiCamera;
	bool bUISetup = false;
	bool bVisible = true;

	void Start()
    {
		SetupUI();
    }

	//Derived classes with their own Start() hide this one, so this is also called lazily before positioning
	protected void SetupUI()
	{
		if (bUISetup) return;
		bUISetup = true;

		if (!rectTrans)
        {
			rectTrans = transform.parent.GetComponent<RectTransform>();
        }

		Canvas canvas = GetComponentInParent<Canvas>();
		if (canvas != null)
		{
			canvas = canvas.rootCanvas;
			uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
		}
	}

	//Only touches the children when visibility actually changes, so we're not calling SetActive every frame
	protected void SetVisible(bool bShow)
	{
		if (bShow == bVisible) return;
		bVisible = bShow;
		foreach (Transform thisTran in transform)
			thisTran.gameObject.SetActive(bShow);
	}

	public virtual GameObject trackObject {
		get { return trackingObject; }
		set { trackingObject = value; }
	}

	//float width=480, height = 360;
	// Update is called once per frame

	void LateUpdate () {
		if (trackingObject!=null)
			positionObject();
		else { //we need to annull this objects visibility
			SetVisible(false);
		}
	}


	//position our sight visually.
	public void positionObject()
	{
		positionAtWorldPoint(trackingObject.transform.position);
	}

	//Places this UI element over a world position as seen by the game camera
	protected void positionAtWorldPoint(Vector3 worldPos)
	{
		SetupUI();

		// Get screen location of node. The game camera is right here: it's what sees the world.
		Vector3 screenPos = gameCamera.WorldToScreenPoint(worldPos);

		// Behind the camera the x/y come back mirrored, so hide rather than draw it in the wrong place
		bool bInFront = screenPos.z > 0F;
		SetVisible(bInFront);
		if (!bInFront) return;

		screenPos.z = 0F;
		Vector2 localPoint;
		// uiCamera, not gameCamera: null for an Overlay canvas
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTrans, screenPos, uiCamera, out localPoint))
		{
			// Move to node
			transform.localPosition = localPoint;
		}
	}
}
