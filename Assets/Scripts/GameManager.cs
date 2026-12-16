using RedLadyGames.Player;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace RedLadyGames {
    [NoAutoStaticsCleanup]
	public class GameManager : MonoBehaviour {
		public static GameManager Instance { get; private set; }
        public static BasePlayer Player { get; private set; }
		public static Camera MainCamera { get; private set; }
		private void Awake()
		{
            // If this doesn't exist then allow it to exist and set to never destroy on scene changes
            // Otherwise delete this as we have 2 and only 1 can exist
			if (Instance == null)
			{
				Instance = this;
				DontDestroyOnLoad(gameObject);
			}
			else
			{
				Destroy(gameObject);
			}
		}

		private void Start()
		{
            // Lock the cursor to center and hidden
			LockCursor();
            // Create a globally managedd player instance so we can reference the player from anywhere
            Player = GameObject.FindGameObjectWithTag("Player").GetComponent<BasePlayer>();
			MainCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();

		}
		
		public void LockCursor()
		{
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
		}

    }
}