using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class LoadSceneScript : MonoBehaviour {

	public string name; //name of the level

	void Start () { // get the sprites stored in the gloabal object
		GlobalSprite[] images = FindObjectsOfType(typeof(GlobalSprite)) as GlobalSprite[];
		foreach (GlobalSprite image in images) {
			if (name == "") {
				GetComponent<Image>().sprite = image.disabledPic;
			} else {
				GetComponent<Image>().sprite = image.buttonPic; 
			}
		}
	}

	public void LoadLvL () { //goes to the level stored in name
		if (name == "") {
			Debug.Log("Empty");
		} else { 
			Application.LoadLevel(name); //	This does not check if the name exist! If the level does not match the string then there will be errors!
		}
	}

	public void Quit () { // quits the game
		#if UNITY_EDITOR
		{
			UnityEditor.EditorApplication.isPlaying = false;
		}
		#else
		Application.Quit;
		#endif
	}
}
