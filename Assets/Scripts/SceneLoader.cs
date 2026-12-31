using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public List<EnemyData> Enemies;
    public List<string> BeatenEnemies;


    public bool Incombat, newOScene;

    bool FirstLoad = true;

    public Vector2 newPlayerPos;
    int OldSceneID;

    CombatHandler combatHandler;
    PlayerOverworld playerOverworld;
    CinemachineBrain MainCamera;
    CinemachineCamera Camera;
    PlayerDataHandler playerDataHandler;
    public CombatTrigger CurrentCombatTrigger;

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
            SceneManager.sceneLoaded += OnSceneLoaded;
            playerOverworld = FindAnyObjectByType<PlayerOverworld>();
            MainCamera = FindAnyObjectByType<CinemachineBrain>();
            Camera = FindAnyObjectByType<CinemachineCamera>();
            playerDataHandler = FindAnyObjectByType<PlayerDataHandler>();
            FirstLoad = false;
            playerDataHandler.AddCopmanionsOverworld(); 
        }

    }

    public void LoadCombatScene(List<EnemyData> enemies)
    {
        playerOverworld = FindAnyObjectByType<PlayerOverworld>();
        Enemies = enemies;
        OldSceneID = SceneManager.GetActiveScene().buildIndex;
        newPlayerPos = playerOverworld.transform.position;
        SceneManager.LoadScene("CombatScene C");
    }

    public void LoadCombatScene(List<EnemyData> enemies, CombatTrigger combatTrigger)
    {
        if (BeatenEnemies.Contains(combatTrigger.gameObject.name))
        {
            return;
        }
        CurrentCombatTrigger = combatTrigger;
        CurrentCombatTrigger.DontHurt = true;
        BeatenEnemies.Add(CurrentCombatTrigger.gameObject.name);

        playerOverworld = FindAnyObjectByType<PlayerOverworld>();
        Enemies = enemies;
        OldSceneID = SceneManager.GetActiveScene().buildIndex;
        newPlayerPos = playerOverworld.transform.position;
        SceneManager.LoadScene("CombatScene C");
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
        if (FirstLoad) { return; }

        StartCoroutine(NewScene());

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

    IEnumerator NewScene()
    {


        yield return new WaitForSeconds(1);
        if (!playerDataHandler) { playerDataHandler = FindAnyObjectByType<PlayerDataHandler>(); }
        playerOverworld = FindAnyObjectByType<PlayerOverworld>();
        MainCamera = FindAnyObjectByType<CinemachineBrain>();
        Camera = FindAnyObjectByType<CinemachineCamera>();
        if (playerOverworld)
        {
            SceneManager.MoveGameObjectToScene(playerOverworld.gameObject, SceneManager.GetActiveScene());
            SceneManager.MoveGameObjectToScene(MainCamera.gameObject, SceneManager.GetActiveScene());
            SceneManager.MoveGameObjectToScene(Camera.gameObject, SceneManager.GetActiveScene());


            playerOverworld.transform.position = newPlayerPos;
            playerDataHandler.AddCopmanionsOverworld();
        }

        switch (SceneManager.GetActiveScene().name.Substring(SceneManager.GetActiveScene().name.Length - 1))
        {
            case "C":
                Incombat = true;
                playerDataHandler.ActivateCombat();
                combatHandler = FindAnyObjectByType<CombatHandler>();
                combatHandler.SetupEnemies();
                break;
            case "O":
                Incombat = false;
                combatHandler = null;
                playerDataHandler.DeactivateCombat();

                foreach(CombatTrigger combatTrigger in FindObjectsByType<CombatTrigger>())
                {
                    if(BeatenEnemies.Contains(combatTrigger.gameObject.name))
                    {
                        combatTrigger.Defeted();
                    }
                }

                break;
            case "MainMenu":
                //FindAnyObjectByType(typeof(MainMenu)).GetComponent<MainMenu>().Setup(this);
                break;
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
