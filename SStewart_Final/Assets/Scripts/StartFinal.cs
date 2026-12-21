using UnityEngine;
using UnityEngine.SceneManagement;

public class StartFinal : MonoBehaviour
{
	public string sceneToLoad = "Game";


	public void LoadGame ()
	{
		SceneManager.LoadScene(sceneToLoad);
	}
}
