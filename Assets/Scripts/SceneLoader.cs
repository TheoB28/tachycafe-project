using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public List<EnemyData> Enemies;
    [SerializeField] PlayerDataHandler playerDataHandler;
    public bool Incombat, newOScene;

    public Vector2 newPlayerPos;
    int OldSceneID;

    CombatHandler combatHandler;
    PlayerOverworld playerOverworld;
    CinemachineBrain MainCamera;
    CinemachineCamera Camera;


    void Start()
    {
        int SceneLoaderCount = FindObjectsOfType<SceneLoader>().Length;
        if (SceneLoaderCount > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
        SceneManager.sceneLoaded += OnSceneLoaded;
        playerOverworld = FindAnyObjectByType<PlayerOverworld>();
        MainCamera = FindAnyObjectByType<CinemachineBrain>();
        Camera = FindAnyObjectByType<CinemachineCamera>();
    }

    public void LoadCombatScene(List<EnemyData> enemies)
    {
        Enemies = enemies;
        OldSceneID = SceneManager.GetActiveScene().buildIndex;
        newPlayerPos = playerOverworld.transform.position;
        SceneManager.LoadScene("CombatScene");
    }

    public void LoadOverworld()
    {
        playerDataHandler?.UpdateData();
        LoadScene(OldSceneID);
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }


    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!playerDataHandler) { playerDataHandler = FindAnyObjectByType<PlayerDataHandler>(); }
        playerOverworld = FindAnyObjectByType<PlayerOverworld>();
        MainCamera = FindAnyObjectByType<CinemachineBrain>();
        Camera = FindAnyObjectByType<CinemachineCamera>();
        if (playerOverworld)
        {
            SceneManager.MoveGameObjectToScene(playerOverworld.gameObject, SceneManager.GetActiveScene());
            SceneManager.MoveGameObjectToScene(MainCamera.gameObject, SceneManager.GetActiveScene());
            SceneManager.MoveGameObjectToScene(Camera.gameObject, SceneManager.GetActiveScene());

            playerDataHandler.AddCopmanionsOverworld();
        }

        switch (scene.name)
        {
            case "CombatScene":
                Incombat = true;
                playerDataHandler.ActivateCombat();
                combatHandler = FindAnyObjectByType<CombatHandler>();
                combatHandler.SetupEnemies();
                break;
            case "Overworld":
                Incombat = false;
                combatHandler = null;
                playerDataHandler.DeactivateCombat();
                break;
            case "MainMenu":
                //FindAnyObjectByType(typeof(MainMenu)).GetComponent<MainMenu>().Setup(this);
                break;
        }
    }

    public void LoadScene(string sceneName, Vector2 pos, Color color)
    {
        newPlayerPos = pos;
        newOScene = true;
        DontDestroyOnLoad(playerOverworld);
        DontDestroyOnLoad(MainCamera);
        MainCamera.GetComponent<Camera>().backgroundColor = color;
        DontDestroyOnLoad(Camera);
        SceneManager.LoadScene(sceneName);
    }

    public void LoadScene(int buildID, Vector2 pos)
    {
        newPlayerPos = pos;
        newOScene = true;
        if (playerOverworld != null)
        {
            DontDestroyOnLoad(playerOverworld);
            DontDestroyOnLoad(MainCamera);
            DontDestroyOnLoad(Camera);
        }
        SceneManager.LoadScene(buildID);
    }

    public void LoadScene(int buildID)
    {
        newOScene = true;
        if(playerOverworld != null)
        {
            DontDestroyOnLoad(playerOverworld);
            DontDestroyOnLoad(MainCamera);
            DontDestroyOnLoad(Camera);
        }
        SceneManager.LoadScene(buildID);
    }

    public int GetSceneID()
    {
        return SceneManager.GetActiveScene().buildIndex;
    }
}
