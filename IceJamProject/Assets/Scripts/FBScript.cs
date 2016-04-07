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
		if(!FB.IsInitialized)
		{
			FB.Init(SetInit, OnHideUnity);
		}

		else
		{
			HandleFBMenus(FB.IsLoggedIn);
		}
	}

	void SetInit()
	{

		if(FB.IsLoggedIn)
		{
			Debug.Log("FB is logged in");
		}
			
		else
		{
			Debug.Log("FB is not logged in");
		}

		HandleFBMenus(FB.IsLoggedIn);
	}

	void OnHideUnity(bool isGameShown)
	{
		if(!isGameShown)
		{
			Time.timeScale = 0;
		}

		else
		{
			Time.timeScale = 1;
		}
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

			FB.API("/me?fields=first_name", HttpMethod.GET, DisplayUsername);
			FB.API("/me/picture?type=square&height=128&width=128", HttpMethod.GET, DisplayProfilePic);
		}

		else
		{
			loggedInPanel.SetActive(false);
			loggedOutPanel.SetActive(true);
		}
	}

	void DisplayUsername(IResult result)
	{

		Text username = usernameText.GetComponent<Text>();

		if(result.Error == null)
		{
			username.text = "Hi there, " + result.ResultDictionary["first_name"];
		}

		else
		{
			Debug.Log(result.Error);
		}

	}

	void DisplayProfilePic(IGraphResult result)
	{

		if(result.Texture != null)
		{

			Image profilePic = profileImage.GetComponent<Image>();

			profilePic.sprite = Sprite.Create(result.Texture, new Rect(0,0,128,128), new Vector2());

		}
	}
}
