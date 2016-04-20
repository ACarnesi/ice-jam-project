using UnityEngine;
using System.Collections;

public class Options {

	public int latestLevelBeat {get; set;}

	private static Options _instance = new Options();

	public static Options Instance
	{
		get
		{
			if(_instance == null)
			{
				Options Options = new Options();
			}

			return _instance;
		}
	}

	void Awake()
	{
		_instance = this;
		InitializePrefs();
	}

	//Initializes options by loading from PlayerPref, or setting to default values if a key doesn't exist already in PlayerPref
	public void InitializePrefs()
	{
		if(PlayerPrefs.HasKey("LatestLevelBeat"))
		{
			latestLevelBeat = PlayerPrefs.GetInt("LatestLevelBeat");
		}
	}

	//Sets and saves PlayerPref settings
	public void SavePrefs()
	{
		PlayerPrefs.SetInt("LatestLevelBeat", latestLevelBeat);
	}
}