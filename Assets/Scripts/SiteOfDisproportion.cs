using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SiteOfDisproportion : MonoBehaviour
{

    [SerializeField] Canvas canvas;
    [SerializeField] public Vector2 PlayerRespawnPos = Vector2.right;

    [Header("Main Tab")]
    [SerializeField] GameObject MainTab;
    [SerializeField] UnityEngine.UI.Button[] PlayerButtons;

    [Header("Player Tab")]
    [SerializeField] GameObject PlayerTab;
    [SerializeField] GameObject LevelUpButton;

    [Header("Stat Tab")]
    [SerializeField] GameObject StatTab;
    [SerializeField] TextMeshProUGUI LevelText;
    [SerializeField] TextMeshProUGUI ExpText;
    [SerializeField] TextMeshProUGUI ExpToNextLevelText;
    [SerializeField] TextMeshProUGUI SkillPointsText;

    [SerializeField] TextMeshProUGUI VitalityText;
    [SerializeField] TextMeshProUGUI MentalityText;
    [SerializeField] TextMeshProUGUI FortitudeText;
    [SerializeField] TextMeshProUGUI PhysicalPowerText;
    [SerializeField] TextMeshProUGUI NimblenessText;
    [SerializeField] TextMeshProUGUI BrillianceText;
    [SerializeField] TextMeshProUGUI HopeText;

    [Header("Action Tab")]
    [SerializeField] GameObject ActionTab;
    [SerializeField] TextMeshProUGUI[] EquippedActions;
    [SerializeField] float scrollIntencity;
    [SerializeField] public float blinkTime;

    [SerializeField] TextMeshProUGUI ActionName;
    [SerializeField] TextMeshProUGUI HealText;
    [SerializeField] TextMeshProUGUI FPcostText;
    [SerializeField] TextMeshProUGUI ScalingText;
    [SerializeField] TextMeshProUGUI Description;

    GameObject FirstAction, ActionToChange;
    UIItem ReplacingAction;
    string ReplacingActionName;
    bool changingActions, IsBlinking, TextIsVisable;
    Vector3 actionHolderPlace;


    [SerializeField] GameObject actionHolder;
    [SerializeField] GameObject actionItemPrefab;

    Vector2 moveVector;


    [Header("UI Navigation")]
    List<GameObject> StatText = new List<GameObject>(0);

    public bool levelingUp, InMainTab, inActionTab, selectingPlayer;
    int selectedStatIndex, currentPlayer, tempSP, currentSelect;
    List<int> orgStats = new List<int>(0);
    List<int> tempStats;

    PlayerOverworld player;
    PlayerDataHandler playerDataHandler;
    EventSystem eventSystem;

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.gameObject.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            player = other.collider.GetComponent<PlayerOverworld>();
            player.currentSite = this;
            player.movementInput = Vector2.zero;
            eventSystem = FindAnyObjectByType<EventSystem>();
            canvas.gameObject.SetActive(true);
            playerDataHandler = FindAnyObjectByType<PlayerDataHandler>();
            playerDataHandler.Rest(this);
            Setup();
            StatText.Clear();
            StatText.Add(VitalityText.gameObject);
            StatText.Add(MentalityText.gameObject);
            StatText.Add(FortitudeText.gameObject);
            StatText.Add(PhysicalPowerText.gameObject);
            StatText.Add(NimblenessText.gameObject);
            StatText.Add(BrillianceText.gameObject);
            StatText.Add(HopeText.gameObject);
            player.InMenu = true;
            InMainTab = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.gameObject.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            player = other.GetComponent<PlayerOverworld>();
            player.currentSite = this;
            player.movementInput = Vector2.zero;
            eventSystem = FindAnyObjectByType<EventSystem>();
            canvas.gameObject.SetActive(true);
            playerDataHandler = FindAnyObjectByType<PlayerDataHandler>();
            playerDataHandler.Rest(this);
            Setup();
            StatText.Clear();
            StatText.Add(VitalityText.gameObject);
            StatText.Add(MentalityText.gameObject);
            StatText.Add(FortitudeText.gameObject);
            StatText.Add(PhysicalPowerText.gameObject);
            StatText.Add(NimblenessText.gameObject);
            StatText.Add(BrillianceText.gameObject);
            StatText.Add(HopeText.gameObject);
            player.InMenu = true;
            InMainTab = true;
        }     
    }

    void Setup()
    {
        MainTab.SetActive(true);
        TextMeshProUGUI text;
        int i = 0;
        foreach(UnityEngine.UI.Button button in PlayerButtons)
        {
            text = PlayerButtons[i].GetComponentInChildren<TextMeshProUGUI>();
            if (i >= playerDataHandler.playerData.Count)
            {
                button.gameObject.SetActive(false);
                continue;
            } else
            {
                text.text = playerDataHandler.playerData[i].PlayerName;
            }
            i++;
        }
        PlayerButtons[0].Select();
    }

    public void SetupPlayerTab(int playerID)
    {
        selectingPlayer = true;
        PlayerTab.SetActive(true);
        MainTab.SetActive(false);
        eventSystem.SetSelectedGameObject(LevelUpButton);
        currentPlayer = playerID;
    }

    public void SetupPlayerStats()
    {
        selectingPlayer = false;
        PlayerTab.SetActive(false);
        StatTab.SetActive(true);
        selectedStatIndex = 0;
        tempSP = playerDataHandler.playerData[currentPlayer].SkillPoints;
        orgStats.Clear();
        orgStats.Add(playerDataHandler.playerData[currentPlayer].Vitality);
        orgStats.Add(playerDataHandler.playerData[currentPlayer].Mentality);
        orgStats.Add(playerDataHandler.playerData[currentPlayer].Fortitude);
        orgStats.Add(playerDataHandler.playerData[currentPlayer].PhysicalPower);
        orgStats.Add(playerDataHandler.playerData[currentPlayer].Nimbleness);
        orgStats.Add(playerDataHandler.playerData[currentPlayer].Brilliance);
        orgStats.Add(playerDataHandler.playerData[currentPlayer].Hope);
        tempStats = orgStats;
        LevelText.text = playerDataHandler.playerData[currentPlayer].Level.ToString();
        ExpText.text = playerDataHandler.playerData[currentPlayer].Exp.ToString();
        ExpToNextLevelText.text = playerDataHandler.playerData[currentPlayer].ExpToNextLevel.ToString();
        SkillPointsText.text = tempSP.ToString();
        VitalityText.text = orgStats[0].ToString();
        MentalityText.text = orgStats[1].ToString();
        FortitudeText.text = orgStats[2].ToString();
        PhysicalPowerText.text = orgStats[3].ToString();
        NimblenessText.text = orgStats[4].ToString();
        BrillianceText.text = orgStats[5].ToString();
        HopeText.text = orgStats[6].ToString();
        levelingUp = true;
        InMainTab = false;
        currentSelect = 0;

        VitalityText.GetComponent<Selectable>().Select();
    }

    public void SetupPlayerActionTab()
    {
        selectingPlayer = false;
        ActionTab.SetActive(true);
        PlayerTab.SetActive(false);
        EquippedActions[0].text = playerDataHandler.playerData[currentPlayer].Actions[0].name;
        EquippedActions[1].text = playerDataHandler.playerData[currentPlayer].Actions[1].name;
        EquippedActions[2].text = playerDataHandler.playerData[currentPlayer].Actions[2].name;
        EquippedActions[3].text = playerDataHandler.playerData[currentPlayer].Actions[3].name;
        eventSystem.SetSelectedGameObject(EquippedActions[0].gameObject);

        foreach(Action action in playerDataHandler.playerData[currentPlayer].LernedActions)
        {
            GameObject newAction = Instantiate(actionItemPrefab, actionHolder.transform);
            newAction.GetComponent<TextMeshProUGUI>().text = action.name;
            newAction.GetComponent<UIItem>().action = action;
            if(FirstAction == null) { FirstAction = newAction; }
        }
        inActionTab = true;
        InMainTab = false;
        actionHolderPlace = actionHolder.transform.position;
    }

    public void IncreseStat(int statID)
    {
        if (tempSP > 0 && tempStats[statID] < 99)
        {
            tempSP--;
            tempStats[statID]++;
            StatText[statID].GetComponent<TextMeshProUGUI>().text = tempStats[statID].ToString();
            SkillPointsText.text = tempSP.ToString();
        }
    }

    public void DecreseStat(int statID)
    {
        if (tempStats[statID] > 0 && tempStats[statID] == orgStats[statID])
        {
            tempSP++;
            tempStats[statID]--;
            StatText[statID].GetComponent<TextMeshProUGUI>().text = tempStats[statID].ToString();
            SkillPointsText.text = tempSP.ToString();
        }
    }

    public void comfirm()
    {
        playerDataHandler.playerData[currentPlayer].Vitality = tempStats[0];
        playerDataHandler.playerData[currentPlayer].Mentality = tempStats[1];
        playerDataHandler.playerData[currentPlayer].Fortitude = tempStats[2];
        playerDataHandler.playerData[currentPlayer].PhysicalPower = tempStats[3];
        playerDataHandler.playerData[currentPlayer].Nimbleness = tempStats[4];
        playerDataHandler.playerData[currentPlayer].Brilliance = tempStats[5];
        playerDataHandler.playerData[currentPlayer].Hope = tempStats[6];
        playerDataHandler.playerData[currentPlayer].SkillPoints = tempSP;
        playerDataHandler.playerData[currentPlayer].UppdateStats();
        ExitLeveling();
    }

    public void OnPlayerCancel()
    {
        if (levelingUp)
        {
            ExitLeveling();
        }
        else if (selectingPlayer)
        {
            selectingPlayer = false;
            PlayerTab.SetActive(false);
            MainTab.SetActive(true);
            PlayerButtons[0].Select();
        }
        else if (InMainTab)
        {
            canvas.gameObject.SetActive(false);
            InMainTab = false;
            player.InMenu = false;
            player.currentSite = null;
            playerDataHandler.Rest(this);
        }
        else if (changingActions)
        {
            CancelInvoke("Blink");
            ActionToChange.GetComponent<TextMeshProUGUI>().text = ReplacingActionName;
            changingActions = false;
            eventSystem.SetSelectedGameObject(ActionToChange);
            actionHolder.transform.position = actionHolderPlace;
        }
        else if (inActionTab)
        {
            ExitActionTab();
        }
    }

    public void OnPlayerMove(InputValue input)
    {

        moveVector = input.Get<Vector2>().normalized;
        switch (eventSystem.currentSelectedGameObject.name.Substring(eventSystem.currentSelectedGameObject.name.Length - 1))
        {
            case "0":
                currentSelect = 0;
                break;
            case "1":
                currentSelect = 1;
                break;
            case "2":
                currentSelect = 2;
                break;
            case "3":
                currentSelect = 3;
                break;
            case "4":
                currentSelect = 4;
                break;
            case "5":
                currentSelect = 5;
                break;
            case "6":
                currentSelect = 6;
                break;
        }


        if (levelingUp && input.Get<Vector2>().x > 0 && currentSelect != StatText.Count)
        {
            IncreseStat(currentSelect);
        }
        else if(levelingUp && input.Get<Vector2>().x < 0 && currentSelect != StatText.Count)
        {
            DecreseStat(currentSelect);
        }
    }

    public void OnPlayerSubmit()
    {
        if (inActionTab && !changingActions)
        {
            ActionToChange = eventSystem.currentSelectedGameObject;
            eventSystem.SetSelectedGameObject(FirstAction.gameObject);
            ReplacingActionName = FirstAction.name;
            TextIsVisable = true;
            IsBlinking = true;
            InvokeRepeating("Blink", 0, blinkTime);
            changingActions = true;
        }
        else if (inActionTab && changingActions)
        {
            int i = 0;
            foreach (TextMeshProUGUI action in EquippedActions)
            {
                if (action.gameObject == ActionToChange)
                {


                    CancelInvoke("Blink");
                    changingActions = false;
                    actionHolder.transform.position = actionHolderPlace;

                    playerDataHandler.playerData[currentPlayer].Actions[i] = eventSystem.currentSelectedGameObject.GetComponent<UIItem>().action;
                    ActionToChange.GetComponent<TextMeshProUGUI>().text = playerDataHandler.playerData[currentPlayer].Actions[i].name;

                    eventSystem.SetSelectedGameObject(ActionToChange);
                }
                i++;
            }

        }

    }

    void Blink()
    {
        if (TextIsVisable)
        {
            ReplacingActionName = ActionToChange.GetComponent<TextMeshProUGUI>().text;
            ActionToChange.GetComponent<TextMeshProUGUI>().text = " ";
            TextIsVisable = false;
        }
        else
        {
            ActionToChange.GetComponent<TextMeshProUGUI>().text = ReplacingActionName;
            TextIsVisable = true;
        }
    }

    public void AddDiscription(Action action)
    {
        ActionName.text = action.name;

        FPcostText.text = "FP cost: " + action.FPCost.ToString();
        ScalingText.text = "Vit " + action.VitalityScale.ToString() + "\n" + "Men " + action.MentalityScale.ToString() + "\n" + "For " + action.FortitudeScale.ToString() + "\n" + "Phy " + action.PhysicalStrengthScale.ToString() + "\n" + "Nim " + action.NimblenessScale.ToString() + "\n" + "Bri " + action.BrillianceScale.ToString() + "\n" + "Hop " + action.HopeScale.ToString();
        Description.text = action.Description;
    }

    public void MoveScroll(Transform newTransform)
    {
        RectTransform rectTransform = actionHolder.GetComponent<RectTransform>();
        scrollIntencity = rectTransform.GetComponent<VerticalLayoutGroup>().spacing + newTransform.transform.localScale.y;
        if (moveVector.y > 0)
        {
            rectTransform.position -= new Vector3(0, scrollIntencity);
        }
        else if (moveVector.y < 0)
        {
            rectTransform.position += new Vector3(0, scrollIntencity);
        }

    }

    void ExitLeveling()
    {
        MainTab.SetActive(true);
        StatTab.SetActive(false);
        InMainTab = true;
        levelingUp = false;
        PlayerButtons[0].Select();
    }

    void ExitActionTab()
    {
        foreach (TextMeshProUGUI child in actionHolder.GetComponentsInChildren<TextMeshProUGUI>())
        {
            Destroy(child.gameObject);
        }
        MainTab.SetActive(true);
        ActionTab.SetActive(false);
        InMainTab = true;
        inActionTab = false;
        PlayerButtons[0].Select();
    }

}
