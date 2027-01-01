using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CombatHandler : MonoBehaviour
{
    public enum State { None, ChoosingTarget, ChoosingItem, Inspecting,  UsingItem, Teamworking }

    [Header("UI")]
    [SerializeField] TextMeshProUGUI PlayerNameText;
    [SerializeField] TextMeshProUGUI CombatLogText;
    [SerializeField] GameObject MainMenu;
    [SerializeField] float WaitTime;
    [SerializeField] float endWait;


    [Header("Fight Tab")]
    [SerializeField] Button FightButton;
    [SerializeField] GameObject FightTab;
    [SerializeField] Button action1Button;
    [SerializeField] Button action2Button;
    [SerializeField] Button action3Button;
    [SerializeField] Button action4Button;

    [Header("Items Tab")]
    [SerializeField] GameObject ItemsTab;
    [SerializeField] List<UIItem> Items;
    [SerializeField] TextMeshProUGUI ItemDescription;

    [Header("Description Tab")]
    [SerializeField] GameObject DescriptionTab;
    [SerializeField] TextMeshProUGUI DescriptionText;


    [Header("Players")]
    [SerializeField] List<PlayerCombat> players;
    [SerializeField] int CurrentActionID;
    public int CurrentCharacterID = 0;
    [SerializeField] Material OutlineMaterial;
    [SerializeField] Material DefaultMaterial;
    [SerializeField] Effects toutched;
    public int PlayersAlive;

    [Header("Enemys")]
    [SerializeField] public List<EnemyCombat> Enemies;


    [Header("Turn")]
    [SerializeField] GameObject Selector;
    [SerializeField] float SelectorHeight;
    [SerializeField] TextMeshProUGUI HPText;
    [SerializeField] TextMeshProUGUI FPText;
    [SerializeField] GameObject BuffTab;
    [SerializeField] TextMeshProUGUI BuffText;
    [SerializeField] List<Effects> BuffList;

    public State state;

    List<GameObject> Everyone = new List<GameObject>(0);
    int CurrentTargetID, CurrentBuffID, CurrentItemID;
    public int ExpReward;
    public bool ShowingBuffs, PlayerTurn;
    public bool StopNav;
    bool HasWon;

    PlayerDataHandler PlayerDataHandler;
    EventSystem eventSystem;
    SceneLoader SceneLoader;

    private void Awake()
    {
        eventSystem = GetComponentInChildren<EventSystem>();
    }

    private void Update()
    {

        if (!PlayerTurn)
        {
            FightTab.SetActive(false);
            DescriptionTab.SetActive(false);
            ItemsTab.SetActive(false);
        }
    }

    public void OnNavigate(InputValue Input)
    {
        if (StopNav) {  return; }
        TargetSelecting(Input);
    }

    public void OnSubmit()
    {
        if (StopNav) { return; }
        submitAction();
    }

    public void OnCancel()
    {
        if (StopNav) { return; }

        switch (state)
        {
            case State.Inspecting:
                FightButton.Select();
                Selector.SetActive(false);
                state = State.None;
                break;
            case State.Teamworking:
                FightButton.Select();
                Selector.SetActive(false);
                state = State.None;
                break;
            case State.ChoosingTarget:
                action1Button.Select();
                Selector.SetActive(false);
                state = State.None;
                break;
            case State.UsingItem:
                Selector.SetActive(false);
                eventSystem.SetSelectedGameObject(Items[0].gameObject);
                state = State.ChoosingItem;
                break;
            case State.None:
                FightButton.Select();
                FightTab.SetActive(false);
                DescriptionTab.SetActive(false);
                ItemsTab.SetActive(false);
                Selector.SetActive(false);
                break;

        }
    }

    public void ShowFightTab()
    {
        FightTab.SetActive(true);
        DescriptionTab.SetActive(true);
        ItemsTab.SetActive(false);
        action1Button.Select();
    }

    public void Teamwork()
    {
        state = State.Teamworking;
        StartChosing();
    }

    public void ShowItemTab()
    {
        FightTab.SetActive(false);
        DescriptionTab.SetActive(false);
        ItemsTab.SetActive(true);
        state = State.ChoosingItem;
        eventSystem.SetSelectedGameObject(Items[0].gameObject);
        int i = 0;
        foreach(Item item in players[CurrentCharacterID].inventory)
        {
            if(item == null) 
            { 
                Items[i].GetComponent<TextMeshProUGUI>().text = "------"; 
            }
            else
            {
                Items[i].item = item;
                Items[i].GetComponent<TextMeshProUGUI>().text = item.name;
            }

            i++;
        }
    }

    public void Run()
    {

        int dex = 0;
        foreach (PlayerCombat player in players)
        {
            dex += player.Nimbleness;
        }
        dex = dex / players.Count;
        if (dex >= UnityEngine.Random.Range(0, 100))
        {
            combatLog("The party managed to run away");
            SceneLoader.LoadOverworld();
        }
        else
        {
            combatLog("You couldn't get away");
            StartCoroutine(NextPlayerTurn());
        }
    }

    public void SetupPlayers(List<PlayerCombat> players)
    {
        PlayerDataHandler = FindAnyObjectByType<PlayerDataHandler>();
        SceneLoader = FindAnyObjectByType<SceneLoader>();
        this.players = players;
        SetupPlayerTabs();
        FightButton.Select();
        PlayerTurn = true;
        PlayerNameText.text = players[0].PlayerName;
    }

    public void SetupEnemies()
    {
        //adds the data to the enemys and removes the vessels without data
        List<EnemyCombat> NewEnemies = new List<EnemyCombat>();
        if (SceneLoader.Enemies == null) { return; }
        int i = 0;
        foreach (EnemyData enemy in SceneLoader.Enemies)
        {
            Enemies[i].LoadData(enemy);
            NewEnemies.Add(Enemies[i]);
            ExpReward += enemy.XPReward;
            i++;
        }
        foreach (EnemyCombat enemy in Enemies)
        {
            if (enemy.Data == null)
            {
                Destroy(enemy.gameObject);
            }
        }
        Enemies = NewEnemies;

    }

    void SetupPlayerTabs()
    {
        //sets up the UI or the current character
        if (CurrentCharacterID >= players.Count) { return; }
        TextMeshProUGUI ButtonText = action1Button.GetComponentInChildren<TextMeshProUGUI>();
        ButtonText.text = players[CurrentCharacterID].Actions[0].name;
        ButtonText = action2Button.GetComponentInChildren<TextMeshProUGUI>();
        ButtonText.text = players[CurrentCharacterID].Actions[1].name;
        ButtonText = action3Button.GetComponentInChildren<TextMeshProUGUI>();
        ButtonText.text = players[CurrentCharacterID].Actions[2].name;
        ButtonText = action4Button.GetComponentInChildren<TextMeshProUGUI>();
        ButtonText.text = players[CurrentCharacterID].Actions[3].name;
        PlayerNameText.text = players[CurrentCharacterID].PlayerName;

    }

    public void ChangeDescription(int ID)
    {
        //Take a wild guess
        if (CurrentCharacterID >= players.Count) { return; }
        DescriptionText.text = players[CurrentCharacterID].Actions[ID].Description;
    }

    public void StartChosing()
    {
        //starts the choosing off targets
        if (PlayerTurn && state == State.Teamworking)
        {
            PlaceSelector();
            eventSystem.SetSelectedGameObject(null);
            Selector.SetActive(true);
        }
        else if (PlayerTurn && state == State.UsingItem) 
        {
            PlaceSelector();
            eventSystem.SetSelectedGameObject(null);
            Selector.SetActive(true);
            CurrentTargetID = 0;
        }
    }

    public void StartChosing(int ID)
    {
        //starts the choosing off targets
        if (PlayerTurn && players[CurrentCharacterID].FP >= players[CurrentCharacterID].Actions[ID].FPCost)
        {
            CurrentActionID = ID;
            state = State.ChoosingTarget;
            PlaceSelector();
            eventSystem.SetSelectedGameObject(null);
            Selector.SetActive(true);
            CurrentTargetID = 0;
        }
    }

    public void StartInspection()
    {
        state = State.Inspecting;
        Everyone.Clear();
        foreach(PlayerCombat player in players)
        {
            Everyone.Add(player.gameObject);
        }
        foreach(EnemyCombat enemy in Enemies)
        {
            Everyone.Add(enemy.gameObject);
        }
        PlaceSelector();
        eventSystem.SetSelectedGameObject(null);
        Selector.SetActive(true);
    }

    public void PlaceSelector()
    {
        //activates the selector and puts it on the first possible target 
        switch (players[CurrentCharacterID].Actions[CurrentActionID].Target)
        {
            case Action.PossibleTarget.enemy:
                Selector.transform.position = Enemies[0].transform.position + new Vector3(0, SelectorHeight, 0);
                ShowStats(Enemies[0]);
                break;
            case Action.PossibleTarget.ally:
                Selector.transform.position = players[0].transform.position + new Vector3(0, SelectorHeight, 0);
                ShowStats(players[0]);
                break;
            case Action.PossibleTarget.self:
                Selector.transform.position = players[CurrentCharacterID].transform.position + new Vector3(0, SelectorHeight, 0);
                ShowStats(players[CurrentCharacterID]);
                break;
        }
        //activetes diffirently depending on action
        switch (state)
        {
            case State.Teamworking:
                Selector.transform.position = players[0].transform.position + new Vector3(0, SelectorHeight, 0);
                ShowStats(players[0]);
                break;
            case State.Inspecting:
                Selector.transform.position = Everyone[0].transform.position + new Vector3(0, SelectorHeight, 0);
                if (Everyone[CurrentTargetID].GetComponent<PlayerCombat>()) { ShowStats(Everyone[CurrentTargetID].GetComponent<PlayerCombat>()); }
                if (Everyone[CurrentTargetID].GetComponent<EnemyCombat>()) { ShowStats(Everyone[CurrentTargetID].GetComponent<EnemyCombat>()); }
                break;
            case State.UsingItem:
                switch (players[CurrentCharacterID].inventory[CurrentItemID].target)
                {
                    case Action.PossibleTarget.enemy:
                        Selector.transform.position = Enemies[0].transform.position + new Vector3(0, SelectorHeight, 0);
                        ShowStats(Enemies[0]);
                        break;
                    case Action.PossibleTarget.ally:
                        Selector.transform.position = players[0].transform.position + new Vector3(0, SelectorHeight, 0);
                        ShowStats(players[0]);
                        break;
                    case Action.PossibleTarget.self:
                        Selector.transform.position = players[CurrentCharacterID].transform.position + new Vector3(0, SelectorHeight, 0);
                        ShowStats(players[CurrentCharacterID]);
                        break;
                }
                break;
        }

        Selector.SetActive(false);
    }

    void submitAction()
    {
        //activates the action
        if (state == State.ChoosingTarget)
        {
            switch (players[CurrentCharacterID].Actions[CurrentActionID].Target)
            {
                case Action.PossibleTarget.enemy:
                    ActivateAction(Enemies[CurrentTargetID]);
                    break;
                case Action.PossibleTarget.ally:
                    ActivateAction(players[CurrentTargetID]);
                    break;
                case Action.PossibleTarget.self:
                    ActivateAction(players[CurrentCharacterID]);
                    break;
            }
        }
        else if (state == State.Teamworking)
        {
            if (CurrentTargetID == CurrentCharacterID) { return; }
            players[CurrentTargetID].Heal(players[CurrentCharacterID].FriendLevel[CurrentTargetID]);
            Effects effect = ScriptableObject.CreateInstance<Effects>();
            effect.copyFrom(toutched);
            players[CurrentTargetID].CurrentEffects.Add(effect);
            state = State.None;
            combatLog(players[CurrentCharacterID].name + " hugs " + players[CurrentTargetID].name);
            StartCoroutine(NextPlayerTurn());

        }
        else if (state == State.UsingItem)
        {
            switch (players[CurrentCharacterID].inventory[CurrentItemID].target)
            {
                case Action.PossibleTarget.enemy:
                    ActivateItem(Enemies[CurrentTargetID]);
                    break;
                case Action.PossibleTarget.ally:
                    ActivateItem(players[CurrentTargetID]);
                    break;
                case Action.PossibleTarget.self:
                    ActivateItem(players[CurrentCharacterID]);
                    break;
            }
        }
    }

    void TargetSelecting(InputValue Input)
    {

        //moves the selector and selects the target
        if (state == State.ChoosingTarget)
        {
            switch (players[CurrentCharacterID].Actions[CurrentActionID].Target)
            {
                case Action.PossibleTarget.enemy:
                    if (Input.Get<Vector2>().x > 0)
                    {
                        if (CurrentTargetID >= Enemies.Count - 1) { return; }
                        Selector.transform.position = Enemies[CurrentTargetID + 1].transform.position + new Vector3(0, SelectorHeight, 0);
                        CurrentTargetID++;
                        ShowStats(Enemies[CurrentTargetID]);
                    }
                    else if (Input.Get<Vector2>().x < 0)
                    {
                        if (CurrentTargetID == 0) { return; }
                        Selector.transform.position = Enemies[CurrentTargetID - 1].transform.position + new Vector3(0, SelectorHeight, 0);
                        CurrentTargetID--;
                        ShowStats(Enemies[CurrentTargetID]);
                    }
                    break;
                case Action.PossibleTarget.ally:
                    if (Input.Get<Vector2>().x > 0)
                    {
                        if (CurrentTargetID == 0) { return; }
                        Selector.transform.position = players[CurrentTargetID - 1].transform.position + new Vector3(0, SelectorHeight, 0);
                        CurrentTargetID--;
                        ShowStats(players[CurrentTargetID]);
                    }
                    else if (Input.Get<Vector2>().x < 0)
                    {
                        if (CurrentTargetID >= players.Count - 1) { return; }
                        Selector.transform.position = players[CurrentTargetID + 1].transform.position + new Vector3(0, SelectorHeight, 0);
                        CurrentTargetID++;
                        ShowStats(players[CurrentTargetID]);
                    }
                    break;
            }
        }
        else if (state == State.Teamworking)
        {
            if (Input.Get<Vector2>().x > 0)
            {
                if (CurrentTargetID == 0) { return; }
                Selector.transform.position = players[CurrentTargetID - 1].transform.position + new Vector3(0, SelectorHeight, 0);
                CurrentTargetID--;
                ShowStats(players[CurrentTargetID]);
            }
            else if (Input.Get<Vector2>().x < 0)
            {
                if (CurrentTargetID >= players.Count - 1) { return; }
                Selector.transform.position = players[CurrentTargetID + 1].transform.position + new Vector3(0, SelectorHeight, 0);
                CurrentTargetID++;
                ShowStats(players[CurrentTargetID]);
            }
        }
        else if (state == State.Inspecting)
        {
            CurrentBuffID = 0;
            if (Input.Get<Vector2>().x > 0)
            {
                if (CurrentTargetID == 0) { return; }
                Selector.transform.position = Everyone[CurrentTargetID - 1].transform.position + new Vector3(0, SelectorHeight, 0);
                CurrentTargetID--;
            }
            else if (Input.Get<Vector2>().x < 0)
            {
                if (CurrentTargetID >= Everyone.Count - 1) { return; }
                Selector.transform.position = Everyone[CurrentTargetID + 1].transform.position + new Vector3(0, SelectorHeight, 0);
                CurrentTargetID++;
            }

            if (Everyone[CurrentTargetID].GetComponent<PlayerCombat>()) { ShowStats(Everyone[CurrentTargetID].GetComponent<PlayerCombat>()); }
            if (Everyone[CurrentTargetID].GetComponent<EnemyCombat>()) { ShowStats(Everyone[CurrentTargetID].GetComponent<EnemyCombat>()); }

            if (Input.Get<Vector2>().x > 0)
            {
                if(CurrentBuffID == 0) { return; }
                CurrentBuffID--;
                BuffText.text = BuffList[CurrentBuffID].Description;
            }
            else if (Input.Get<Vector2>().x < 0)
            {
                if (CurrentBuffID >= BuffList.Count - 1) { return; }
                CurrentBuffID++;
                BuffText.text = BuffList[CurrentBuffID].Description;
            }

        }
        else if (state == State.UsingItem)
        {
            switch (players[CurrentCharacterID].inventory[CurrentItemID].target)
            {
                case Action.PossibleTarget.enemy:
                    if (Input.Get<Vector2>().x > 0)
                    {
                        if (CurrentTargetID >= Enemies.Count - 1) { return; }
                        Selector.transform.position = Enemies[CurrentTargetID + 1].transform.position + new Vector3(0, SelectorHeight, 0);
                        CurrentTargetID++;
                        ShowStats(Enemies[CurrentTargetID]);
                    }
                    else if (Input.Get<Vector2>().x < 0)
                    {
                        if (CurrentTargetID == 0) { return; }
                        Selector.transform.position = Enemies[CurrentTargetID - 1].transform.position + new Vector3(0, SelectorHeight, 0);
                        CurrentTargetID--;
                        ShowStats(Enemies[CurrentTargetID]);
                    }
                    break;
                case Action.PossibleTarget.ally:
                    if (Input.Get<Vector2>().x > 0)
                    {
                        if (CurrentTargetID == 0) { return; }
                        Selector.transform.position = players[CurrentTargetID - 1].transform.position + new Vector3(0, SelectorHeight, 0);
                        CurrentTargetID--;
                        ShowStats(players[CurrentTargetID]);
                    }
                    else if (Input.Get<Vector2>().x < 0)
                    {
                        if (CurrentTargetID >= players.Count - 1) { return; }
                        Selector.transform.position = players[CurrentTargetID + 1].transform.position + new Vector3(0, SelectorHeight, 0);
                        CurrentTargetID++;
                        ShowStats(players[CurrentTargetID]);
                    }
                    break;
            }
        }
    }

    void ShowStats(EnemyCombat enemy)
    {
        HPText.text = "HP:" + enemy.HP.ToString();
        FPText.text = "FP:" + enemy.FP.ToString();
        if(enemy.CurrentEffects.Count != 0)
        {
            BuffTab.SetActive(true);
            ShowingBuffs = true;
            BuffList = enemy.CurrentEffects;
            BuffText.text = enemy.CurrentEffects[CurrentBuffID].Description;
        }
        else
        {
            BuffTab.SetActive(false);
            ShowingBuffs = false;
        }


    }

    void ShowStats(PlayerCombat player)
    {
        HPText.text = "HP:" + player.HP.ToString();
        FPText.text = "FP:" + player.FP.ToString();
        if (player.CurrentEffects.Count != 0)
        {
            BuffTab.SetActive(true);
            ShowingBuffs = true;
            BuffList = player.CurrentEffects;
            BuffText.text = player.CurrentEffects[CurrentBuffID].Description;
        }
        else
        {
            BuffTab.SetActive(false);
            ShowingBuffs = false;
        }
    }

    public void ActivateAction(EnemyCombat Tarrget)
    {
        //activats the action on the chosen enemy
        Tarrget.UseAction(players[CurrentCharacterID].Actions[CurrentActionID], players[CurrentCharacterID].CurrentEffects, players[CurrentCharacterID]);
        state = State.None;
        players[CurrentCharacterID].UseFP(players[CurrentCharacterID].Actions[CurrentActionID].FPCost);
        combatLog(players[CurrentCharacterID].name + " uses " + players[CurrentCharacterID].Actions[CurrentActionID].name + " on " + Tarrget.name);
        StartCoroutine(NextPlayerTurn());
    }

    public void ActivateAction(PlayerCombat Tarrget)
    {
        //activats the action on the chosen ally/self
        if (players[CurrentCharacterID].Actions[CurrentActionID].Target == Action.PossibleTarget.self && players[CurrentCharacterID].gameObject == Tarrget.gameObject)
        {
            Tarrget.UseAction(players[CurrentCharacterID].Actions[CurrentActionID], players[CurrentCharacterID].CurrentEffects, players[CurrentCharacterID]);
        }
        else if (players[CurrentCharacterID].Actions[CurrentActionID].Target == Action.PossibleTarget.ally && players[CurrentCharacterID].gameObject != Tarrget)
        {
            Tarrget.UseAction(players[CurrentCharacterID].Actions[CurrentActionID], players[CurrentCharacterID].CurrentEffects, players[CurrentCharacterID]);
        }
        state = State.None;
        players[CurrentCharacterID].UseFP(players[CurrentCharacterID].Actions[CurrentActionID].FPCost);
        combatLog(players[CurrentCharacterID].name + " uses " + players[CurrentCharacterID].Actions[CurrentActionID].name + " on " + Tarrget.name);
        StartCoroutine(NextPlayerTurn());
    }

    public void ActivateItem(EnemyCombat Tarrget)
    {
        //activats the action on the chosen enemy
        Tarrget.UseItem(players[CurrentCharacterID].inventory[CurrentItemID]);
        state = State.None;
        combatLog(players[CurrentCharacterID].name + " uses " + players[CurrentCharacterID].inventory[CurrentItemID].name + " on " + Tarrget.name);

        players[CurrentCharacterID].inventory[CurrentItemID] = null;

        StartCoroutine(NextPlayerTurn());
    }

    public void ActivateItem(PlayerCombat Tarrget)
    {
        //activats the action on the chosen ally/self
        if (players[CurrentCharacterID].inventory[CurrentItemID].target == Action.PossibleTarget.self && players[CurrentCharacterID].gameObject == Tarrget.gameObject)
        {
            Tarrget.UseItem(players[CurrentCharacterID].inventory[CurrentItemID]);
        }
        else if (players[CurrentCharacterID].inventory[CurrentItemID].target == Action.PossibleTarget.ally)
        {
            Tarrget.UseItem(players[CurrentCharacterID].inventory[CurrentItemID]);
        }
        state = State.None;

        players[CurrentCharacterID].inventory[CurrentItemID] = null;

        combatLog(players[CurrentCharacterID].name + " uses " + players[CurrentCharacterID].inventory[CurrentItemID].name + " on " + Tarrget.name);
        StartCoroutine(NextPlayerTurn());
    }

    public void ItemSelect(int ID)
    {
        if (players[CurrentCharacterID].inventory[ID] != null)
        {
            ItemDescription.text = players[CurrentCharacterID].inventory[ID].Description;
        }
        else
        {
            ItemDescription.text = null;
        }
    }

    public void UseItem(int ID)
    {
        if (players[CurrentCharacterID].inventory[ID] != null)
        {
            CurrentItemID = ID;
            state = State.UsingItem;
            StartChosing();
        } 
    }

    IEnumerator StartEnemyTurn()
    {
        //checks win
        if (Enemies.Count == 0)
        {
            StopCoroutine(StartEnemyTurn());
        }
        //activates the enemys turns
        foreach (EnemyCombat enemy in Enemies)
        {
            foreach (var effect in enemy.CurrentEffects)
            {
                effect.duration--;
                if (effect.duration <= 0) 
                {
                    Debug.Log("s");
                    enemy.CurrentEffects.Remove(effect); 
                }
            }
            yield return new WaitForSeconds(WaitTime);
            enemy.UseTurn(players, Enemies);
            yield return new WaitForSeconds(WaitTime);
        }
        StartPlayerTurn();
    }

    void EffectActivationPreAction()
    {
        //activates effects that happen before the players action
        if (players[CurrentCharacterID].IsDead) { StartCoroutine(NextPlayerTurn()); }
        foreach (Effects effect in players[CurrentCharacterID].CurrentEffects)
        {
            if(effect.activation == Effects.ActivationType.preAction)
            {
                combatLog(effect.Log(players[CurrentCharacterID].gameObject));

            }
            
        }
        float i = UnityEngine.Random.value;
        if (PlayerDataHandler.playerData[CurrentCharacterID].HasDysphoria && i < PlayerDataHandler.playerData[CurrentCharacterID].SkipChans)
        {
            combatLog(players[CurrentCharacterID].name + " seems like they don't want to fight.");
            StartCoroutine(NextPlayerTurn());
        }
    }

    void StartPlayerTurn()
    {
        if (HasWon) { return; }
        //ticks down effects and restarts round
        foreach(var player in players)
        {
            foreach(var effect in player.CurrentEffects)
            {
                effect.duration--;
                if (effect.duration <= 0) { player.CurrentEffects.Remove(effect); }
            }
        }
        MainMenu.SetActive(true);
        CurrentCharacterID = 0;
        PlayerTurn = true;
        SetupPlayerTabs();
        FightButton.Select();
        EffectActivationPreAction();
    }

    IEnumerator NextPlayerTurn()
    {
        if (HasWon) { yield return null; }
        MainMenu.SetActive(false);
        Selector.SetActive(false);
        FightButton.Select();
        FightTab.SetActive(false);
        DescriptionTab.SetActive(false);
        ItemsTab.SetActive(false);
        yield return new WaitForSeconds(WaitTime);
        CurrentCharacterID++;
        if (CurrentCharacterID >= players.Count)
        {
            if (Enemies.Count == 0)
            {
                yield return null;
            }
            PlayerTurn = false;
            StartCoroutine(StartEnemyTurn());
        }
        else
        {
            MainMenu.SetActive(true);
            FightButton.Select();
            EffectActivationPreAction();
            SetupPlayerTabs();
        }
    }

    public void combatLog(string text)
    {
        CombatLogText.text += "\n \n" + text;
    }

    public void EnemyDeath(EnemyCombat enemy)
    {
        //takes the enemy out off the arrray an checks win
        Enemies.Remove(enemy);
        if (Enemies.Count == 0)
        {

            StartCoroutine(EndCombat());
        }
    }

    public void PlayerDeath()
    {
        PlayersAlive = 0;
        foreach (PlayerCombat player in players)
        {
            if (!player.IsDead)
            {
                PlayersAlive++;
            }
        }
        if (PlayersAlive <= 0)
        {
            StartCoroutine(Loss());
        }
    }

    IEnumerator Loss()
    {
        combatLog("All combatands fell uncontius");
        HasWon = true;
        yield return new WaitForSeconds(endWait);
        PlayerDataHandler.Respawn();
    }

    IEnumerator EndCombat()
    {
        PlayerDataHandler.giveExp(ExpReward);
        HasWon = true;
        yield return new WaitForSeconds(WaitTime);
        combatLog("Victory, party gaind " + ExpReward + "XP");

        //PlayerDataHandler.UpdateData();
        SceneLoader.LoadOverworld();
    }

}

