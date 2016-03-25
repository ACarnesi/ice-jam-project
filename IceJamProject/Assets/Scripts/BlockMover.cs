using UnityEngine;
using System.Collections;

public class BlockMover : MonoBehaviour {

	enum MoveDirection {Horizontal, Vertical};

	private MoveDirection moveDir;
	private SceneController sC;
	private Vector2 mouseDownPos;

	void Start()
	{
		if(this.tag == "Horizontal")
		{
			moveDir = MoveDirection.Horizontal;
		}
		else
		{
			moveDir = MoveDirection.Vertical;
		}
	}

	private void OnClickDown()
	{
		mouseDownPos.x = Input.mousePosition.x;
		mouseDownPos.y = Input.mousePosition.y;
	}

	private void MoveBlock()
	{
		if(moveDir == MoveDirection.Horizontal)
		{
				
		}
	}
}
