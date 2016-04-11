using UnityEngine;
using System.Collections;

public class GoalBlock : Block {

	private float goalDist; 
	private bool isShrinking;

	void Awake()
	{
		isShrinking = false;
	}

	void Update()
	{
		if(isMoving)
		{
			MoveBlock();
		}
		else if(isShrinking)
		{
			Shrink();
		}
	}

	void OnTriggerStay2D(Collider2D col)
	{
		if(isMoving)
		{
			if(col.tag == "Goal")
			{
				if((col.transform.position - transform.position).magnitude <= .2f)
				{
					transform.position = col.transform.position;
					isMoving = false;
					isShrinking = true;

					GUIControl[] thing = FindObjectsOfType(typeof(GUIControl)) as GUIControl[];
					foreach (GUIControl things in thing) {
						things.GameOverbool = true; 
					}
				}
			}
		}
	}

	private void Shrink()
	{
		if(isShrinking)
		{
			if(transform.localScale.magnitude >= .05f)
			{
				transform.localScale -= Vector3.one * Time.deltaTime;
			}
			else
			{
				NotificationCenter.Default.PostNotification("OnGameOver", null);
			}
		}
	}
}
