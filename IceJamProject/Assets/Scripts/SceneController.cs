using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SceneController : MonoBehaviour 
{
	private RaycastHit hitInfo;
	GameObject touchedObject;

	void start()
	{
		
	}

	void Update()
	{
		//If running in the unity editor, use mouse inputs
		#if UNITY_EDITOR
		if(Input.GetMouseButtonDown(0))
		{
			
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			if(Physics.Raycast(ray, out hitInfo))
			{
				touchedObject = hitInfo.transform.gameObject;

				if(touchedObject.tag == "MoveHoriz" || touchedObject.tag == "MoveVert")
				{
					Block currentBlock = touchedObject.GetComponent<Block>();
					NotificationCenter.Default.PostNotification("TouchDown", currentBlock);
					Debug.Log("Notificatin Posted Down");
				}
				else return;
			}
		}

		if(Input.GetMouseButtonUp(0))
		{
			if(touchedObject.tag == "MoveHoriz" || touchedObject.tag == "MoveVert")
			{
				Block currentBlock = touchedObject.GetComponent<Block>();
				NotificationCenter.Default.PostNotification("TouchUp", currentBlock);
				Debug.Log("Notification Posted Up");
			}
		}
		#endif

		//Otherwise use touch input
		for(int i = 0; i < Input.touchCount; i++)
		{
			Touch myTouch = Input.GetTouch(0);
			if(myTouch.phase == TouchPhase.Began)
			{
				Ray ray = Camera.main.ScreenPointToRay(myTouch.position);
				if(Physics.Raycast(ray, out hitInfo))
				{
					touchedObject = hitInfo.transform.gameObject;
					
					if(touchedObject.tag == "MoveHoriz" || touchedObject.tag == "MoveVert")
					{
						Block currentBlock = touchedObject.GetComponent<Block>();
						NotificationCenter.Default.PostNotification("TouchDown", currentBlock);
						Debug.Log("Notificatin Posted Down");
					}
					else return;
				}
			}
			
			if(myTouch.phase == TouchPhase.Ended)
			{
				if(touchedObject.tag == "MoveHoriz" || touchedObject.tag == "MoveVert")
				{
					Block currentBlock = touchedObject.GetComponent<Block>();
					NotificationCenter.Default.PostNotification("TouchUp", currentBlock);
					Debug.Log("Notification Posted Up");
				}
			}
		}

	}
}
