using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerOverworld : MonoBehaviour
{
    [SerializeField] public float moveSpeed = 5f;
    [SerializeField] List<follower> followerList;

    [Header("thoughts")]
    [SerializeField] TextMeshProUGUI thoghts;
    [SerializeField] float TextDelay = 0.1f;
    [SerializeField] float DisplayTime = 2;
    [SerializeField] float EraseTime = 0.05f;

    [Header("Pause Menu")]
    [SerializeField] Canvas PauseMenu;
    [SerializeField] public Button MainMenuButton;
    [SerializeField] GameObject QuestMenu;
    [SerializeField] GameObject QuestHolder;
    [SerializeField] GameObject QuestPrefab;
    [SerializeField] TextMeshProUGUI QuestName;
    [SerializeField] TextMeshProUGUI QuestDescription;
    [SerializeField] float scrollIntencity;

    [Header("Player menu")]
    [SerializeField] Canvas PlayerMenu;
    [SerializeField] GameObject Inventory;
    [SerializeField] Button[] PlayerButtons;
    [SerializeField] UIItem[] PlayerItems;

    float baseTextDelay, BaseEraseDelay;
    public bool InMenu, InDialoge, InInventory, writing;

    public Vector2 movementInput;
    Vector2 lookvector;

    public SiteOfDisproportion currentSite;
    public NPC currentNPC;
    Rigidbody2D Rigidbody;
    EventSystem eventSystem;
    SceneLoader sceneLoader;
    PlayerDataHandler playerDataHandler;
    Animator animator;

    private void Awake()
    {
        Rigidbody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        eventSystem = eventSystem ?? EventSystem.current;
        sceneLoader = FindAnyObjectByType<SceneLoader>();
        playerDataHandler = FindAnyObjectByType<PlayerDataHandler>();
        baseTextDelay = TextDelay;
        BaseEraseDelay = EraseTime;
        transform.position = sceneLoader.newPlayerPos;
    }

    private void FixedUpdate()
    {
        movement();
    }

    void OnMove(InputValue value)
    {
        if (InMenu) 
        {
            if (currentSite != null)
            {
                currentSite.OnPlayerMove(value);
            }
            Rigidbody.linearVelocity = Vector2.zero;
            return; 
        }
        movementInput = value.Get<Vector2>();
        if (movementInput != Vector2.zero)
        {
            lookvector = movementInput;
        }
        Rigidbody.linearVelocity = movementInput * moveSpeed;


        animator.SetBool("IsLeft", false);
        animator.SetBool("IsRight", false);
        animator.SetBool("IsUp", false);
        animator.SetBool("IsDown", false);

        foreach (follower follower in followerList)
        {
            Animator fAnimator = follower.GetComponent<Animator>();
            fAnimator.SetBool("IsLeft", false);
            fAnimator.SetBool("IsRight", false);
            fAnimator.SetBool("IsUp", false);
            fAnimator.SetBool("IsDown", false);
        }

        if (movementInput.x > movementInput.y && movementInput.x > 0 && movementInput.y >= 0)
        {
            animator.SetBool("IsRight", true);
            foreach (follower follower in followerList)
            {
                Animator fAnimator = follower.GetComponent<Animator>();
                fAnimator.SetBool("IsRight", true);
            }
        }
        else if(movementInput.x < movementInput.y && movementInput.x < 0 && movementInput.y <= 0)
        {
            animator.SetBool("IsLeft", true);
            foreach (follower follower in followerList)
            {
                Animator fAnimator = follower.GetComponent<Animator>();
                fAnimator.SetBool("IsLeft", true);
            }
        }
        else if(movementInput.y > movementInput.x && movementInput.x >= 0 && movementInput.y > 0)
        {
            animator.SetBool("IsUp", true);
            foreach (follower follower in followerList)
            {
                Animator fAnimator = follower.GetComponent<Animator>();
                fAnimator.SetBool("IsUp", true);
            }
        }
        else if (movementInput.y < movementInput.x && movementInput.x <= 0 && movementInput.y < 0)
        {
            animator.SetBool("IsDown", true);
            foreach (follower follower in followerList)
            {
                Animator fAnimator = follower.GetComponent<Animator>();
                fAnimator.SetBool("IsDown", true);
            }
        }
        else if(movementInput.x == movementInput.y && movementInput.x > 0 || movementInput.x == -movementInput.y && movementInput.x > 0)
        {
            animator.SetBool("IsRight", true);
            foreach (follower follower in followerList)
            {
                Animator fAnimator = follower.GetComponent<Animator>();
                fAnimator.SetBool("IsRight", true);
            }

        }
        else if (movementInput.x == movementInput.y && movementInput.x < 0 || movementInput.x == -movementInput.y && movementInput.x < 0)
        {
            animator.SetBool("IsLeft", true);
            foreach (follower follower in followerList)
            {
                Animator fAnimator = follower.GetComponent<Animator>();
                fAnimator.SetBool("IsLeft", true);
            }
        }
    }

    void OnCancel()
    {
        if (InMenu && InInventory)
        {
            eventSystem.SetSelectedGameObject(PlayerButtons[0].gameObject);
            Inventory.gameObject.SetActive(false);
        }
        if (InMenu && InDialoge || currentSite == null) { return; }
        if (InMenu && currentSite != null)
        {
            currentSite.OnPlayerCancel();
        }
        else if (InMenu && currentSite.InMainTab)
        {
            currentSite = null;
        }

    }

    void OnSubmit()
    {
        if (InMenu && currentSite != null)
        {
            currentSite.OnPlayerSubmit();
        }
        else if (InMenu && InDialoge)
        {
            currentNPC.NextText();
        }
        else if (!InMenu)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position + new Vector3(lookvector.x, lookvector.y, 0), lookvector, 1);
            if (hit.collider != null && hit.transform.CompareTag("NPC"))
            {
                hit.transform.GetComponent<NPC>().Interact(this);
                currentNPC = hit.transform.GetComponent<NPC>();
                InMenu = true;
                InDialoge = true;
            } else if (hit.collider != null && hit.transform.GetComponent<ObservableObject>())
            {
                observe(hit.transform.GetComponent<ObservableObject>().Descript(playerDataHandler.playerData[0].HasDysphoria));
            }
        }
    }

    void OnEsc()
    {
        Pause();
    }

    void OnTab()
    {
        OpenPlayerMenu();
    }

    void movement()
    {
        Rigidbody.linearVelocity = movementInput * moveSpeed;
    }

    public void AddCompanion(follower followerPrefab)
    {
        playerDataHandler = FindAnyObjectByType<PlayerDataHandler>();
        //stops them from multiplying every start
        foreach(follower follower in followerList)
        {
            Destroy(follower.gameObject);
        }
        followerList.Clear();
        foreach (PlayerData player in playerDataHandler.playerData)
        {
            if(player != playerDataHandler.playerData[0])
            {
                follower newFollower = Instantiate(followerPrefab, transform.position, Quaternion.identity);
                if(followerList.Count == 0) { newFollower.Target = this.gameObject; }
                else { newFollower.Target = followerList[followerList.Count - 1].gameObject; }
                followerList.Add(newFollower);
            }
        }
    }

    void Pause()
    {
        if (InDialoge) { return; }
        if (PauseMenu.gameObject.activeSelf) 
        {
            CloseQuestMenu();
            PauseMenu.gameObject.SetActive(false); 
            InMenu = false;
            Time.timeScale = 1;
            return;
        }
        if (currentSite != null) {return; }
        PauseMenu.gameObject.SetActive(true);
        InMenu = true;
        movementInput = Vector2.zero;
        Time.timeScale = 0;
        eventSystem.SetSelectedGameObject(MainMenuButton.gameObject);
    }

    public void ToMain()
    {
        InMenu = false;
        Time.timeScale = 1;
        sceneLoader.GoToMainMenu();
    }

    public void OpenQuestMenu()
    {
        if(QuestMenu.gameObject.activeSelf || playerDataHandler.Quests.Count == 0) { return; }
        QuestMenu.gameObject.SetActive(true);

        foreach (Quest quest in playerDataHandler.Quests)
        {
            GameObject newQuest = Instantiate(QuestPrefab, QuestHolder.transform);
            newQuest.GetComponent<TextMeshProUGUI>().text = quest.Name;
            newQuest.GetComponent<UIItem>().quest = quest;
        }
    }

    public void CloseQuestMenu()
    {
        QuestMenu.gameObject.SetActive(false);
        foreach(Transform t in QuestHolder.transform)
        {
            Destroy(t.gameObject);
        }
    }

    public void MoveScroll(Transform newTransform)
    {
        RectTransform rectTransform = QuestHolder.GetComponent<RectTransform>();
        scrollIntencity = rectTransform.GetComponent<VerticalLayoutGroup>().spacing + newTransform.transform.localScale.y;
        if (lookvector.y > 0)
        {
            rectTransform.position -= new Vector3(0, scrollIntencity);
        }
        else if (lookvector.y < 0)
        {
            rectTransform.position += new Vector3(0, scrollIntencity);
        }

    }

    public void addQuestDescription(Quest quest)
    {
        QuestName.text = quest.Name;
        QuestDescription.text = quest.Description;
        QuestDescription.GetComponent<RectTransform>().sizeDelta = new Vector2(500, QuestDescription.fontSize * QuestDescription.textInfo.lineCount);
    }

    public void OpenPlayerMenu()
    {
        if (InDialoge) { return; }
        if (PlayerMenu.gameObject.activeSelf)
        {
            PlayerMenu.gameObject.SetActive(false);
            InMenu = false;
            Time.timeScale = 1;
            return;
        }
        if (currentSite != null) { return; }
        PlayerMenu.gameObject.SetActive(true);
        InMenu = true;
        movementInput = Vector2.zero;
        Time.timeScale = 0;

        int i = 0;
        foreach(Button button in PlayerButtons)
        {
            if (i < playerDataHandler.playerData.Count)
            {
                button.gameObject.SetActive(true);
                button.GetComponentInChildren<TextMeshProUGUI>().text = playerDataHandler.playerData[i].PlayerName;
            }
            else
            {
                button.gameObject.SetActive(false);
            }
            i++;
        }
        eventSystem.SetSelectedGameObject(PlayerButtons[0].gameObject);
    }

    public void OpenInventory(int playerID)
    {
        InInventory = true;
        Inventory.gameObject.SetActive(true);
        int i = 0;
        foreach(Item item in playerDataHandler.playerData[playerID].inventory)
        {
            if(item) 
            {
                PlayerItems[i].GetComponent<TextMeshProUGUI>().text = item.name;
                PlayerItems[i].item = item;
            }
            i++;
        }
        eventSystem.SetSelectedGameObject(PlayerItems[0].gameObject);
    }

    public void observe(string Text)
    {
        if (writing) { return; }
        StartCoroutine(ShowText(Text));
    }

    IEnumerator ShowText(string Text)
    {
        if (playerDataHandler.playerData[0].HasDysphoria)
        {
            TextDelay = baseTextDelay * 1.5f;
            EraseTime = BaseEraseDelay * 0.75f;
        }
        writing = true;
        string currentText;
        for (int i = 0; i < Text.Length; i++)
        {
            currentText = Text.Substring(0, i);
            thoghts.text = currentText;
            yield return new WaitForSeconds(TextDelay);
        }
        thoghts.text = Text;

        yield return new WaitForSeconds(DisplayTime);
        for (int i = Text.Length; i > 0; i--)
        {
            currentText = Text.Substring(0, i);
            thoghts.text = currentText;
            yield return new WaitForSeconds(EraseTime);
        }
        thoghts.text = "";
        writing = false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position + new Vector3(lookvector.x, lookvector.y, 0), (Vector2)transform.position + lookvector);
    }
}
