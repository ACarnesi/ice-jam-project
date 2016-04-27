using UnityEngine;
using System.Collections;

public class MusicManager : MonoBehaviour {

	public AudioSource aS;
	public AudioClip aC;
	private static MusicManager _instance;

	public static MusicManager Instance
	{
		get
		{
			if(_instance == null)
			{
				GameObject mm = new GameObject ("MusicManager");
				mm.AddComponent<MusicManager>();
			}

			return _instance;
		}
	}

	void Awake () {
		DontDestroyOnLoad(this.gameObject);
		aS = this.gameObject.AddComponent<AudioSource>();
		aS.loop = true;
		if(Resources.Load("Audio/MainTheme") != null)
			aC = Resources.Load("Audio/MainTheme") as AudioClip;
		aS.clip = aC;
		aS.Play();
		_instance = this;
	}
}
