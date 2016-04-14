using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using Facebook.Unity;

public class FBManager : MonoBehaviour {

	private static FBManager _instance;

	public static FBManager Instance
	{
		get
		{
			if(_instance == null)
			{
				GameObject fbm = new GameObject ("FBManager");
				fbm.AddComponent<FBManager>();
			}

			return _instance;
		}
	}

	public bool isLoggedIn {get; set;}
	public string profileName {get; set;}
	public Sprite profilePic {get; set;}

	void Awake()
	{
		DontDestroyOnLoad(this.gameObject);
		_instance = this;

		isLoggedIn = true;
	}

	public void InitFB()
	{
		if(!FB.IsInitialized)
		{
			FB.Init(SetInit, OnHideUnity);
		}

		else
		{
			isLoggedIn = true;
		}
	}
		
	void SetInit()
	{

		if(FB.IsLoggedIn)
		{
			Debug.Log("FB is logged in");
			GetProfile();
		}

		else
		{
			Debug.Log("FB is not logged in");
		}

		isLoggedIn = true;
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

	public void GetProfile()
	{
		FB.API("/me?fields=first_name", HttpMethod.GET, DisplayUsername);
		FB.API("/me/picture?type=square&height=128&width=128", HttpMethod.GET, DisplayProfilePic);
	}

	void DisplayUsername(IResult result)
	{
		if(result.Error == null)
		{
			profileName = result.ResultDictionary["first_name"].ToString();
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
			profilePic = Sprite.Create(result.Texture, new Rect(0,0,128,128), new Vector2());
		}
	}
}
