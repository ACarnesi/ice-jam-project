using UnityEngine;
using System.Collections;

public class InstructionsScr : MonoBehaviour {

	void OnMouseDown() { //must have a collider
		Destroy(gameObject);
	}
}
