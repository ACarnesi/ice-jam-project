using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SceneController : MonoBehaviour 
{
	private RaycastHit hitInfo;
	private BlockMover blockMover;

	void Update()
	{

		#if UNITY_EDITOR
		if(Input.GetMouseButtonDown(0) || Input.GetMouseButtonUp(0))
		{
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			if(Physics.Raycast(ray, out hitInfo))
			{
				GameObject touchedObject = hitInfo.transform.gameObject;

				if(Input.GetMouseButtonUp(0))
				{
//					NotificationCenter.Default.PostNotification("TouchUp", touchedObject);
					Debug.Log("TouchUp");
				}

				if(Input.GetMouseButtonDown(0))
				{
//					NotificationCenter.Default.PostNotification("TouchUp", touchedObject);
					Debug.Log("TouchDown");
				}
			}
		}
		#endif
		
	}
}
