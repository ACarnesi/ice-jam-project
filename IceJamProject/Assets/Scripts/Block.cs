using UnityEngine;
using System.Collections;

public class Block : MonoBehaviour 
{
	public enum MoveDirection {Horizontal, Vertical};

	public MoveDirection moveDir = MoveDirection.Horizontal;
	public float speed = 3.0f;

	public bool isMoving = false;
	public float raycastOffset;
	public Vector3 direction;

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
	public void ActivateBlock(Vector3 d)
	{
		if(!isMoving)
		{
			direction = d;
			isMoving = true;
		}
	}

	private void MoveBlock()
	{
		Vector3 moveDist = direction * speed * Time.deltaTime;

		RaycastHit2D hitInfo;

		hitInfo = Physics2D.Raycast(new Vector2(this.transform.position.x, this.transform.position.y), )

		if(hitInfo.collider != null)
		{
			transform.position += (direction * (hitInfo.distance - raycastOffset - .0001f));
			Debug.Log(hitInfo.distance);
			isMoving = false;
		}
		else
		{
			transform.position += moveDist;
		}
	}
}
