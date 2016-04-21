using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using Facebook.Unity;

public class FBScript : MonoBehaviour {

	public GameObject loggedInPanel;
	public GameObject loggedOutPanel;
	public GameObject usernameText;
	public GameObject profileImage;

	void Awake()
	{
		FBManager.Instance.InitFB();
		HandleFBMenus(FB.IsLoggedIn);
	}

	public void FBlogin()
	{
		List<string> permissions = new List<string>();
		permissions.Add("public_profile");

		FB.LogInWithReadPermissions(permissions, AuthCallBack);
	}

	void AuthCallBack(IResult result)
	{

		if(result.Error != null)
		{
			Debug.Log(result.Error);
		}

		else
		{
			if(FB.IsLoggedIn)
			{
				FBManager.Instance.isLoggedIn = true;
				FBManager.Instance.GetProfile();
				Debug.Log("FB is logged in");
			}

			else
			{
				Debug.Log("FB is not logged in");
			}

			HandleFBMenus(FB.IsLoggedIn);
		}
	}

	void HandleFBMenus(bool isLoggedIn)
	{
		if(isLoggedIn)
		{
			loggedInPanel.SetActive(true);
			loggedOutPanel.SetActive(false);

			if(FBManager.Instance.profileName != null)
			{
				Text userName = usernameText.GetComponent<Text>();
				userName.text = "Hi, " + FBManager.Instance.profileName;
			}

			else
			{
				StartCoroutine("WaitForProfileName");
			}

			if(FBManager.Instance.profilePic != null)
			{
				Image profilePic = profileImage.GetComponent<Image>();
				profilePic.sprite = FBManager.Instance.profilePic;
			}

			else
			{
				StartCoroutine("WaitForProfilePic");
			}
		}

		else
		{
			loggedInPanel.SetActive(false);
			loggedOutPanel.SetActive(true);
		}
	}

	IEnumerator WaitForProfileName()
	{
		while(FBManager.Instance.profileName == null)
		{
			yield return null;
		}

		HandleFBMenus(FBManager.Instance.isLoggedIn);
	}

	IEnumerator WaitForProfilePic()
	{
		while(FBManager.Instance.profilePic == null)
		{
			yield return null;
		}

		HandleFBMenus(FBManager.Instance.isLoggedIn);
	}
}
