using System.Collections.Generic;
using UnityEngine;

public class PlayerDataHandler : MonoBehaviour
{
    [SerializeField] public List<PlayerData> playerData;
    [SerializeField] public List<PlayerCombat> playerCombat;
    [SerializeField] public List<Quest> Quests;
    [SerializeField] public List<Quest> CompletedQuests;

    [Header("Respawn")]
    public Vector2 RespawnPos = Vector2.zero;
    int LastSaveSceneID = 1;

    int tick;


    SceneLoader sceneLoader;
    CombatHandler combatHandler;
    PlayerOverworld playerOverworld;

    private void Awake()
    {
        
        int playerDataHolderCount = FindObjectsOfType<PlayerDataHandler>().Length;
        if (playerDataHolderCount > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
        
    }

    private void Start()
    {
        sceneLoader = FindAnyObjectByType<SceneLoader>();
        foreach (PlayerData player in playerData)
        {
            player.uppdateFriendList(this);
        }
    }

    public void UpdateData()
    {
        int i = 0;
        foreach (PlayerCombat player in playerCombat) 
        {
            playerData[i].HP = player.HP;
            playerData[i].FP = player.FP;
            playerData[i].MaxHP = player.MaxHP;
            playerData[i].MaxFP = player.MaxFP;
            playerData[i].inventory = player.inventory;
            playerData[i].IsDead = player.IsDead;
            i++;
        }
    }

    public void UpdateCombat()
    {
        //loads each player with its data
        int i = 0;
        foreach (PlayerCombat player in playerCombat)
        {
            player.PlayerName = playerData[i].PlayerName;
            player.gameObject.name = playerData[i].PlayerName;
            player.Actions = playerData[i].Actions;
            player.HP = playerData[i].HP;
            player.FP = playerData[i].FP;
            player.MaxHP = playerData[i].MaxHP;
            player.MaxFP = playerData[i].MaxFP;
            player.FriendLevel = playerData[i].FriendLevel;

            player.Vitality = playerData[i].Vitality;
            player.Mentality = playerData[i].Mentality;
            player.Fortitude = playerData[i].Fortitude;
            player.PhysicalPower = playerData[i].PhysicalPower;
            player.Nimbleness = playerData[i].Nimbleness;
            player.Brilliance = playerData[i].Brilliance;
            player.Hope = playerData[i].Hope;

            player.inventory = playerData[i].inventory;
            i++;
        }
    }

    public void DeactivateCombat()
    {
        foreach (PlayerCombat player in playerCombat)
        {
            if (player == null) { return; }
            player.gameObject.SetActive(false);
        }
    }

    public void ActivateCombat()
    {

        foreach (PlayerCombat player in playerCombat)
        {
            if (player == null) { return; }
            player.gameObject.SetActive(true);
            UpdateCombat();
            player.Animator.Play(player.IdleAnimation.name);
        }
        combatHandler = FindAnyObjectByType<CombatHandler>();

        // No clue how this works but sometimes playercompat gets sent as empty
        if (playerCombat.Count == 0)
        {
            return;
        }
        combatHandler.SetupPlayers(playerCombat);
    }

    public void giveExp(int XP)
    {
        foreach (PlayerData player in playerData)
        {
            player.GiveXP(XP);
        }
    }
    
    public void Rest()
    {
        foreach(PlayerData player in playerData)
        {
            player.Rest();          
        }
        RespawnPos = FindAnyObjectByType<PlayerOverworld>().transform.position;
        sceneLoader = FindAnyObjectByType<SceneLoader>();
        LastSaveSceneID = sceneLoader.GetSceneID();
    }

    public void Rest(SiteOfDisproportion site)
    {
        foreach (PlayerData player in playerData)
        {
            player.Rest();
        }
        RespawnPos = site.transform.position + new Vector3(site.PlayerRespawnPos.x, site.PlayerRespawnPos.y);
        sceneLoader = FindAnyObjectByType<SceneLoader>();
        LastSaveSceneID = sceneLoader.GetSceneID();
    }

    public void Respawn()
    {
        foreach (PlayerData player in playerData)
        {
            player.Rest();
        }
        sceneLoader = FindAnyObjectByType<SceneLoader>();
        sceneLoader.LoadScene(LastSaveSceneID, RespawnPos);
    }

    public void AddQuest(Quest newQuest)
    {
        foreach (Quest quest in Quests)
        {
            if(quest == newQuest) {  return; }
        }
        foreach (Quest quest in CompletedQuests)
        {
            if (quest == newQuest) { return; }
        }
        Quests.Add(newQuest);
        switch (newQuest.type)
        {
            case (Quest.QuestType.fetch):
                newQuest.Activate();
                break;
        } 
    }

    public void CompleteQuest(Quest Quest)
    {
        Quests.Remove(Quest);
        CompletedQuests.Add(Quest);
        Quest.Completed = true;
        foreach(PlayerData playerData in playerData)
        {
            playerData.GiveXP(Quest.XPReward);
        }
    }

    public void AddCopmanionsOverworld()
    {
        playerOverworld = FindAnyObjectByType<PlayerOverworld>();
        foreach(PlayerData player in playerData)
        {
            if(player != playerData[0])
            {
                playerOverworld.AddCompanion(player.Prefab);
            }
        }

    }

}
