using RedLadyGames.Player;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace RedLadyGames {
    [NoAutoStaticsCleanup]
	public class GameManager : MonoBehaviour {
		public static GameManager Instance { get; private set; }
        public static BasePlayer Player { get; private set; }
		private void Awake()
		{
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
			Application.targetFrameRate = -1;
			LockCursor();
            Debug.Log(GameObject.FindGameObjectWithTag("Player"));
            Player = GameObject.FindGameObjectWithTag("Player").GetComponent<BasePlayer>();
            Debug.Log(Player);
		}
		
		public void LockCursor()
		{
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
		}

    }
}