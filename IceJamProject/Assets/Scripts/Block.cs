using UnityEngine;
using System.Collections;

public class Block : MonoBehaviour 
{
	public enum MoveDirection {Horizontal, Vertical};

	public MoveDirection moveDir = MoveDirection.Horizontal;
	public float speed = 3.0f;

	public bool isMoving = false;
	public float raycastOffset;
	public Vector2 direction;

	void Start () 
	{
		isMoving = false;

		if(this.tag == "MoveHoriz")
		{
			moveDir = MoveDirection.Horizontal;
			raycastOffset = transform.localScale.x / 2;
		}

		else if(this.tag == "MoveVert")
		{
			moveDir = MoveDirection.Vertical;
			raycastOffset = transform.localScale.y / 2;
		}
	}

	void Update()
	{
		if(isMoving)
		{
			MoveBlock();
		}
	}

	//Move the block in the direction of the Vector passed in until it collides with another object
	public void ActivateBlock(Vector2 d)
	{
		if(!isMoving)
		{
			direction = d;
			isMoving = true;
			NotificationCenter.Default.PostNotification("OnBlockEvent", null);
			Debug.Log("dong");
		}
	}

	private void MoveBlock()
	{
		Vector3 vec3Dir = new Vector3(1*direction.x, 1*direction.y, 0);

		Vector3 moveDist = vec3Dir * speed * Time.deltaTime;

		RaycastHit2D hitInfo;

		hitInfo = Physics2D.Raycast(new Vector2(this.transform.position.x + (direction.x * (raycastOffset + .0001f)), this.transform.position.y + (direction.y * (raycastOffset + .0001f))), direction, moveDist.magnitude);
		if(hitInfo.collider != null)
		{
			transform.position += (vec3Dir * (hitInfo.distance - .0001f));
			isMoving = false;
			NotificationCenter.Default.PostNotification("OnBlockEvent", null);
			Debug.Log("DING");
		}
		else
		{
			transform.position += moveDist;
		}
	}
}
