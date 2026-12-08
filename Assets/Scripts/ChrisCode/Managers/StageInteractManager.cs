using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

#region coder & project
/// <summary>
/// NSCC GAME2065/4087/Game Development III(B)/Cameron,Jordan
/// Jam 3 :DragonCrumbs: Jangle's Sweet Journey
/// team: Chris French, Percy Hebb, Kevin Card, Myranda Roy
/// Coder current script: Chris French Second Year NSCC Game Programming 
/// Additions / annotations:
/// code review: 
/// </summary>
#endregion


public class StageInteractManager : MonoBehaviour, IInteractable
{
    [Header("References")]
    public Transform firstPersonCam;
    public ObjectButtonsInteractables objectButtonsInteractables;
    public ObjGOInteractionManager objGOInteractionManager;
    public MenuManager menuManager;
    public PieVisabilityManager pieVisabilityManager;
    public TravelMapManager travelMapManager;
    private AddAudio addAudio;
    public JangleController playerScript;
    public LayerMask RecipeButtons;
    public LayerMask EnvironmentButtons;
    public LayerMask combinedMask;
    private CharacterController characterController;
   // public ToggleMaze toggleMaze;
    public PickUpToggle pickUpToggle;
    //private string currentTargetTag = "";
    private MazeJangleController mazeJangleController;
    [Header("Settings")]
    public float checkRange = 100f;//longer range for grapple and pull
    public float switchRange = 4f; // shorter range for button and switch
    public GameObject SetprepTooltip;
    public GameObject BackToBakeryButton;
    public bool HaveQueen = false;
    public bool haAllIngredients= false;
    [Header("Collection Variables")]
    public int WheatCount = 0;
    public int AppleCount = 0;
    public int FlourCount = 0;
    public int HoneyCount = 0;
    public int FreshBakedPie = 0;

    public static StageInteractManager Instance { get; private set; }

    void Awake()
    {
        Instance = this;
        BootStrappin bootStrappin = FindFirstObjectByType<BootStrappin>();
        if (bootStrappin != null)
        {
            bootStrappin.FindManagers();
            if (objectButtonsInteractables == null) objectButtonsInteractables = bootStrappin.objectButtonsInteractables;
            if (objGOInteractionManager == null) objGOInteractionManager = bootStrappin.objGOInteractionManager;
            if (pieVisabilityManager == null) pieVisabilityManager = bootStrappin.pieVisabilityManager;
            if (menuManager == null) menuManager = bootStrappin.menuManager;
            if (travelMapManager == null) travelMapManager = bootStrappin.travelMapManager;
        }
      LoadCountsFromPersistent();
        if (addAudio == null) addAudio = FindFirstObjectByType<AddAudio>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (SetprepTooltip != null)
        {
            SetprepTooltip.SetActive(false);
        }


        if (BackToBakeryButton != null)
        {
            bool hasQueen = (ItemManager.instace != null && ItemManager.instace.HaveQueen);
            BackToBakeryButton.SetActive(hasQueen);
        }


        if (playerScript == null)
        {
            playerScript = FindFirstObjectByType<JangleController>();
        }

           TurnOnBacktoBakery();

        objectButtonsInteractables = FindFirstObjectByType<ObjectButtonsInteractables>();
        objGOInteractionManager = FindFirstObjectByType<ObjGOInteractionManager>();
        pieVisabilityManager = FindFirstObjectByType<PieVisabilityManager>();
        menuManager = MenuManager.Instance != null ? MenuManager.Instance : FindFirstObjectByType<MenuManager>();

        LoadCountsFromPersistent();

        /// Null Checks caused  issues on level 1 load  trying thr removal method of fix
        //if (objectButtonsInteractables == null)
        //{
        //    objectButtonsInteractables = FindFirstObjectByType<ObjectButtonsInteractables>();
        //}
        //if (objGOInteractionManager == null)
        //{
        //    objGOInteractionManager = FindFirstObjectByType<ObjGOInteractionManager>();
        //}
        //if (pieVisabilityManager == null)
        //{
        //    pieVisabilityManager = FindFirstObjectByType<PieVisabilityManager>();
        //}
        //if (menuManager == null)
        //{
        //    menuManager = FindFirstObjectByType<MenuManager>();
        //}
        ///
        if (objectButtonsInteractables != null)
        {
            int buildIndex = SceneManager.GetActiveScene().buildIndex; //---- Grabs  the scene manager for the scene not a cached proxy----cf
            if (buildIndex >= 1 && buildIndex <= 3)//---- defines tthe quest levels as trhe ones it pulls the scene manager from----cf 
            {
                objectButtonsInteractables.SetQuestState();
            }
            else if (buildIndex == 4)//----defines bakeryt specific call since it has multipole states---CF
            {
                if (MenuManager.Instance != null && MenuManager.Instance.hasActiveQuest)
                    objectButtonsInteractables.SetQuestState();
                else
                    objectButtonsInteractables.SetBakeryState();
            }
             objectButtonsInteractables.RefreshAllIngredientTexts();
            UpdateCheckBoxes();

            //if (SceneManager.GetActiveScene().buildIndex >= 1 && SceneManager.GetActiveScene().buildIndex <= 3)
            //{
            //    objectButtonsInteractables.SetQuestState();
            //}
            //else if (SceneManager.GetActiveScene().buildIndex == 4)
            //{
            //    if (MenuManager.Instance != null && MenuManager.Instance.hasActiveQuest)
            //        objectButtonsInteractables.SetQuestState();
            //    else
            //        objectButtonsInteractables.SetBakeryState();
            //}
        }
        CheckIngredients();
        setToolTipt();
        DisableWheatCollider();
    }

    void Update()
    {

        UpdateCheckBoxes();
        CheckIngredients();
        setToolTipt();
    }

   

    public void LoadCountsFromPersistent()
    {
        if (ItemManager.instace != null)
        {
            AppleCount = ItemManager.instace.GetItemCountDirect("apple");
            WheatCount = ItemManager.instace.GetItemCountDirect("wheat");
            FlourCount = ItemManager.instace.GetItemCountDirect("flour");
            HoneyCount = ItemManager.instace.GetItemCountDirect("honey");
            //mazeJangleController.HaveQueen = ItemManager.instace.GetItemCountDirect("Queen");

            }
    }

    public void SaveCountsToPersistent()
    {
        if (ItemManager.instace != null)
        {
            ItemManager.instace.SetItemCountDirect("apple", AppleCount);
            ItemManager.instace.SetItemCountDirect("wheat", WheatCount);
            ItemManager.instace.SetItemCountDirect("flour", FlourCount);
            ItemManager.instace.SetItemCountDirect("honey", HoneyCount);
            //ItemManager.instace.SetItemCountDirect("Queen", mazeJangleController.HaveQueen);

        }
    }

    public void AddCollectedItem(string itemName)
    {
        if (string.IsNullOrEmpty(itemName)) return;
        // if (objectButtonsInteractables == null) objectButtonsInteractables = FindFirstObjectByType<ObjectButtonsInteractables>();
       
        if (objectButtonsInteractables == null || !objectButtonsInteractables.gameObject.scene.isLoaded)// ensure we always grab the current active scene's hud not a cached proxy----cf
        {
            objectButtonsInteractables = FindFirstObjectByType<ObjectButtonsInteractables>();
        }

        switch (itemName.Trim().ToLower())
        {
            case "apple":
                AppleCount = Mathf.Min(AppleCount + 1, 5);
                if (objectButtonsInteractables != null) objectButtonsInteractables.SetApple_TXT();
                break;

            case "wheat":
                WheatCount = Mathf.Min(WheatCount + 1, 5);
                if (objectButtonsInteractables != null) objectButtonsInteractables.SetWheat_TXT();
                break;

            case "flour":
                FlourCount = Mathf.Min(FlourCount + 1, 1);
                if (objectButtonsInteractables != null) objectButtonsInteractables.SetFlour_TXT();
                break;

            case "honey":
                HoneyCount = Mathf.Min(HoneyCount + 1, 1);
                if (objectButtonsInteractables != null) objectButtonsInteractables.SetHoney_TXT();
                break;
        }

        SaveCountsToPersistent();

        if (objectButtonsInteractables != null)//--- updates the check boxes in combination with the counts so there are no mismatches---cf
        {
            UpdateCheckBoxes();
        }

        if (addAudio != null) addAudio.OnPickupSound();
    }

    public bool HasEnoughOfItem(string itemName)
    {
        if (string.IsNullOrEmpty(itemName)) return false;

        switch (itemName.Trim().ToLower())
        {
            case "apple": return AppleCount >= 5;
            case "wheat": return WheatCount >= 5;
            case "flour": return FlourCount >= 1;
            case "honey": return HoneyCount >= 1;
            default: return false;
        }
    }

    public void UpdateCheckBoxes()
    {
        if (objectButtonsInteractables == null) return;
        if (AppleCount >= 5)
        {
            if (objectButtonsInteractables.CheckMark1 != null) objectButtonsInteractables.CheckMark1.SetActive(true);
            if (objectButtonsInteractables.CrossOut1 != null) objectButtonsInteractables.CrossOut1.SetActive(false);
        }
        else
        {
            if (objectButtonsInteractables.CheckMark1 != null) objectButtonsInteractables.CheckMark1.SetActive(false);
            if (objectButtonsInteractables.CrossOut1 != null) objectButtonsInteractables.CrossOut1.SetActive(true);
        }
        if (FlourCount >= 1)
        {
            if (objectButtonsInteractables.CheckMark2 != null) objectButtonsInteractables.CheckMark2.SetActive(true);
            if (objectButtonsInteractables.CrossOut2 != null) objectButtonsInteractables.CrossOut2.SetActive(false);
        }
        else
        {
            if (objectButtonsInteractables.CheckMark2 != null) objectButtonsInteractables.CheckMark2.SetActive(false);
            if (objectButtonsInteractables.CrossOut2 != null) objectButtonsInteractables.CrossOut2.SetActive(true);
        }
        if (HoneyCount >= 1)
        {
            if (objectButtonsInteractables.CheckMark3 != null) objectButtonsInteractables.CheckMark3.SetActive(true);
            if (objectButtonsInteractables.CrossOut3 != null) objectButtonsInteractables.CrossOut3.SetActive(false);
        }
        else
        {
            if (objectButtonsInteractables.CheckMark3 != null) objectButtonsInteractables.CheckMark3.SetActive(false);
            if (objectButtonsInteractables.CrossOut3 != null) objectButtonsInteractables.CrossOut3.SetActive(true);
        }
       

        if (FreshBakedPie <= 0 && objectButtonsInteractables.BakedApplePieB != null) objectButtonsInteractables.BakedApplePieB.SetActive(false);
        if (AppleCount <= 0 && objectButtonsInteractables.IngredientAP1A != null) objectButtonsInteractables.IngredientAP1A.SetActive(false);
        if (AppleCount <= 0 && objectButtonsInteractables.IngredientAP1B != null) objectButtonsInteractables.IngredientAP1B.SetActive(false);
        if (AppleCount <= 0 && objectButtonsInteractables.IngredientAP1C != null) objectButtonsInteractables.IngredientAP1C.SetActive(false);
        if (AppleCount <= 0 && objectButtonsInteractables.IngredientAP1D != null) objectButtonsInteractables.IngredientAP1D.SetActive(false);
        if (AppleCount <= 0 && objectButtonsInteractables.IngredientAP1E != null) objectButtonsInteractables.IngredientAP1E.SetActive(false);
        if (FlourCount <= 0 && objectButtonsInteractables.IngredientAP2A != null) objectButtonsInteractables.IngredientAP2A.SetActive(false);
        if (HoneyCount <= 0 && objectButtonsInteractables.IngredientAP3A != null) objectButtonsInteractables.IngredientAP3A.SetActive(false);
        if (WheatCount <= 0 && objectButtonsInteractables.IngredientWheat1A != null) objectButtonsInteractables.IngredientWheat1A.SetActive(false);
        if (WheatCount <= 0 && objectButtonsInteractables.IngredientWheat1B != null) objectButtonsInteractables.IngredientWheat1B.SetActive(false);
        if (WheatCount <= 0 && objectButtonsInteractables.IngredientWheat1C != null) objectButtonsInteractables.IngredientWheat1C.SetActive(false);
        if (WheatCount <= 0 && objectButtonsInteractables.IngredientWheat1D != null) objectButtonsInteractables.IngredientWheat1D.SetActive(false);
        if (WheatCount <= 0 && objectButtonsInteractables.IngredientWheat1E != null) objectButtonsInteractables.IngredientWheat1E.SetActive(false); 
        if (AppleCount >= 1 && objectButtonsInteractables.IngredientAP1A != null) objectButtonsInteractables.IngredientAP1A.SetActive(true);
        if (AppleCount >= 2 && objectButtonsInteractables.IngredientAP1B != null) objectButtonsInteractables.IngredientAP1B.SetActive(true);
        if (AppleCount >= 3 && objectButtonsInteractables.IngredientAP1C != null) objectButtonsInteractables.IngredientAP1C.SetActive(true);
        if (AppleCount >= 4 && objectButtonsInteractables.IngredientAP1D != null) objectButtonsInteractables.IngredientAP1D.SetActive(true);
        if (AppleCount >= 5 && objectButtonsInteractables.IngredientAP1E != null) objectButtonsInteractables.IngredientAP1E.SetActive(true);
        if (FlourCount >= 1 && objectButtonsInteractables.IngredientAP2A != null) objectButtonsInteractables.IngredientAP2A.SetActive(true);
        if (HoneyCount >= 1 && objectButtonsInteractables.IngredientAP3A != null) objectButtonsInteractables.IngredientAP3A.SetActive(true);
        if (WheatCount >= 1 && objectButtonsInteractables.IngredientWheat1A != null) objectButtonsInteractables.IngredientWheat1A.SetActive(true);
        if (WheatCount >= 2 && objectButtonsInteractables.IngredientWheat1B != null) objectButtonsInteractables.IngredientWheat1B.SetActive(true);
        if (WheatCount >= 3 && objectButtonsInteractables.IngredientWheat1C != null) objectButtonsInteractables.IngredientWheat1C.SetActive(true);
        if (WheatCount >= 4 && objectButtonsInteractables.IngredientWheat1D != null) objectButtonsInteractables.IngredientWheat1D.SetActive(true);
        if (WheatCount >= 5 && objectButtonsInteractables.IngredientWheat1E != null) objectButtonsInteractables.IngredientWheat1E.SetActive(true); 
        if (FreshBakedPie >= 1 && objectButtonsInteractables.BakedApplePieB != null) objectButtonsInteractables.BakedApplePieB.SetActive(true);

        if (WheatCount <= 5 && objectButtonsInteractables.RecipeMillStone != null) objectButtonsInteractables.RecipeMillStone.SetActive(false);
        if (WheatCount >= 5 && objectButtonsInteractables.RecipeMillStone != null) objectButtonsInteractables.RecipeMillStone.SetActive(true);

        objectButtonsInteractables.UpdateQuestCard();
    }
    public void HandleInteraction(string targetTag)
    {
        switch (targetTag)
        {
            case "MillStone":
                Debug.Log("Interacted with MillStone");
                InteractMillStone();
                break;
            case "NextLevelDebug":
                Debug.Log("Interacted with NextLevelDebug");
                InteractNextLevelDebug();
                break;
        }
    }
    public void WheatCollect()
    {
        WheatCount++;
        SaveCountsToPersistent();
        if (objectButtonsInteractables != null)
            objectButtonsInteractables.SetWheat_TXT();
    }
    public void InteractMillStone()
    {
        if (WheatCount >= 5)
        {
            if (addAudio == null) addAudio = FindFirstObjectByType<AddAudio>();
            if (addAudio != null)
            {
                addAudio.OnMillFlour();
            }
            WheatCount = 0;
            FlourCount = 1;
        
            SaveCountsToPersistent();
        }
        if (objectButtonsInteractables != null)
        {
            objectButtonsInteractables.SetWheat_TXT();
            objectButtonsInteractables.SetFlour_TXT();
        }
    }
    public void InteractBeeHive()
    {
        //addAudio.OnBeeHive();
        //HoneyCount = 1;
        if (addAudio == null) addAudio = FindFirstObjectByType<AddAudio>();
        if (addAudio != null)
        {
            addAudio.OnSuccess();
        }
        Debug.Log("Adding honey count");
        HoneyCount = 1;

        if (HoneyCount >= 1) Debug.Log("honey added succedssfully to countt");
        else Debug.Log("No Honey herre ya looser");



        SaveCountsToPersistent();
        if (objectButtonsInteractables != null)
            objectButtonsInteractables.SetHoney_TXT();
    }
    public void InteractSythe()
    {
        if (addAudio == null) addAudio = FindFirstObjectByType<AddAudio>();
        if (addAudio != null)
        {
            addAudio.OnSuccess();
        }
        EnableWheatCollider();
    }

    public void InteractBasket()
    {
        if (addAudio == null) addAudio = FindFirstObjectByType<AddAudio>();
        if (addAudio != null)
        {
            addAudio.OnSuccess();
        }
        EnableAppleCollider();
    }

  


    public void InteractNextLevelDebug()
    {
        if (menuManager == null) menuManager = MenuManager.Instance;
        if (menuManager == null) menuManager = FindFirstObjectByType<MenuManager>();

        if (menuManager != null)
        {
            menuManager.onLoadNextLevel();
        }
        else
        {
            Debug.LogWarning("StageInteractManager: MenuManager not found!");
        }
    }
    public void DisableWheatCollider()
    {
          foreach (BoxCollider2D boxCollider2D in FindObjectsByType<BoxCollider2D>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (boxCollider2D.gameObject.name == "Wheat")
            {
                boxCollider2D.enabled = false;
            }

            
        }

        
    }
    public void EnableWheatCollider()
    {
        foreach (BoxCollider2D boxCollider2D in FindObjectsByType<BoxCollider2D>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (boxCollider2D.gameObject.name == "Wheat")
            {
                boxCollider2D.enabled = true;

            }

        }
    }
 public void EnableAppleCollider()
    {
        foreach (BoxCollider2D boxCollider2D in FindObjectsByType<BoxCollider2D>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (boxCollider2D.gameObject.name == "apple")
            {
                boxCollider2D.enabled = true;

            }

        }

    }
    public void Interact()
    {
        if (gameObject.CompareTag("PassiveInteractable"))
        {
            Debug.Log("Interacted with " + gameObject.name);
            if (gameObject.name == "Wheat")
            {
                if (addAudio == null) addAudio = FindFirstObjectByType<AddAudio>();
                if (addAudio != null)
                {
                    addAudio.OnPickupSound();
                }
                WheatCount++;
                SaveCountsToPersistent();
            }
            Destroy(gameObject);
            if (objectButtonsInteractables != null)
            {
                objectButtonsInteractables.SetWheat_TXT();
            }
        }
        else if (gameObject.CompareTag("Apple"))
        {
            Debug.Log("Interacted with " + gameObject.name);
            if (gameObject.name == "apple")
            {
                if (addAudio == null) addAudio = FindFirstObjectByType<AddAudio>();
                if (addAudio != null)
                {
                    addAudio.OnPickupSound();
                }
                AppleCount++;
                SaveCountsToPersistent();
            }
            Destroy(gameObject);
            if (objectButtonsInteractables != null)
            {
                objectButtonsInteractables.SetApple_TXT();
            }
        }
    }
    public void OnMakePie()
    {
        if (AppleCount >= 5 && FlourCount >= 1 && HoneyCount >= 1)
        {
            AppleCount = 0;
            FlourCount = 0;
            HoneyCount = 0;
            SaveCountsToPersistent();
            if (objectButtonsInteractables != null)
            {
                objectButtonsInteractables.RefreshAllIngredientTexts();
            }
            setPieVisibility();
        }
    }
    public void PieForDangle()
    {
        if (pieVisabilityManager == null) return;
        pieVisabilityManager.RawApplePieProxy.SetActive(false);
        pieVisabilityManager.ProxyOvenRawPie.SetActive(false);
        pieVisabilityManager.ProxyBakedPie.SetActive(false);
        FreshBakedPie = 1;
    }
    public void IntaDaOven()
    {
        if (pieVisabilityManager == null) return;
        pieVisabilityManager.RawApplePieProxy.SetActive(false);
        pieVisabilityManager.ProxyOvenRawPie.SetActive(true);
        pieVisabilityManager.ProxyBakedPie.SetActive(false);
    }
  
    public void OnBakingTime()
    {
        if (pieVisabilityManager != null)
        {
            pieVisabilityManager.RawApplePieProxy.SetActive(false);
        }

        if (playerScript != null)
        {
            playerScript.StartBaking(5f, () =>
            {
                if (pieVisabilityManager != null)
                {
                    pieVisabilityManager.ProxyOvenRawPie.SetActive(false);
                    pieVisabilityManager.ProxyBakedPie.SetActive(true);
                }
            });
        }
    }

    public void setPieVisibility()
    {
        if (pieVisabilityManager == null) return;
        pieVisabilityManager.RawApplePieProxy.SetActive(true);
        pieVisabilityManager.ProxyOvenRawPie.SetActive(false);
        pieVisabilityManager.ProxyBakedPie.SetActive(false);
    }
    public void interactDangle()
    {
        if (addAudio == null) addAudio = FindFirstObjectByType<AddAudio>();
        if (addAudio != null)
        {
            addAudio.OnVoiceDangle();
        }
        else
        {
            Debug.LogError("AddAudio could not be found in the scene!");
        }

        if (ItemManager.instace != null) ItemManager.instace.HaveQueen = false;
        if (FreshBakedPie == 1)
        {
            FreshBakedPie = 0;
            MenuManager.Instance.hasActiveQuest = false;
            if (objectButtonsInteractables != null && objectButtonsInteractables.DangleExit != null)
            {
                objectButtonsInteractables.DangleExit.SetActive(true);
            }
            if (MenuManager.Instance != null) MenuManager.Instance.hasSeenDangleBegin = true;
            objectButtonsInteractables.SetBakeryState();
        }
    }
    public void CheckIngredients()
    {
        haAllIngredients = (AppleCount >= 5 && FlourCount >= 1 && HoneyCount >= 1);
    }

    public void setToolTipt()
    {
        if (SetprepTooltip == null) return;

        bool hasQuest = (menuManager != null && menuManager.hasActiveQuest) ||
                        (MenuManager.Instance != null && MenuManager.Instance.hasActiveQuest);

        SetprepTooltip.SetActive(hasQuest && haAllIngredients);
    }
    public void BACK2theBakery()
    {
        AppleCount = 5;
        FlourCount = 1;
        HoneyCount = 1;
        SaveCountsToPersistent();

        if (menuManager == null) menuManager = MenuManager.Instance;
        if (menuManager != null)
        {
            menuManager.hasActiveQuest = true;
            menuManager.onBakery();
        }
       
       
    }

    public void BeeSearch()
    {
        if (menuManager == null) menuManager = MenuManager.Instance;
        if (menuManager != null)
            if (addAudio == null) addAudio = FindFirstObjectByType<AddAudio>();
        if (addAudio != null)
        {
            addAudio.OnBeeHive();
        }
        menuManager.onMaze();
    }

    public void TurnOnBacktoBakery()
    {
        if (ItemManager.instace != null && ItemManager.instace.HaveQueen)
        {
            if (BackToBakeryButton != null && !BackToBakeryButton.activeSelf)
            {
                BackToBakeryButton.SetActive(true);
                Debug.Log("BackToBakeryButton turned ON!");
            }
        }
    }

    public void ReturnToKeeper()
    {
        if (ItemManager.instace != null)
        {
            ItemManager.instace.HaveQueen = true;
            Debug.Log($"Found queen is now: {ItemManager.instace.HaveQueen}");
        }
        else
        {
            Debug.LogError("ItemManager.instace is null! Could not save HaveQueen.");
        }

        InteractBeeHive();

        if (addAudio == null) addAudio = FindFirstObjectByType<AddAudio>();
        if (addAudio != null)
        {
            addAudio.StopBeeHive();
        }

        if (menuManager == null) menuManager = MenuManager.Instance;
        if (menuManager != null)
        {
            menuManager.onLevel3();
        }
        //    if (menuManager == null) menuManager = MenuManager.Instance;
        //    if (menuManager != null)
        //        HoneyCount = 1;

        //    menuManager.onLevel3(); 
        //    if (addAudio != null) addAudio.StopBeeHive();  
        //    mazeJangleController.HaveQueen = true;

        //    Debug.Log($"Found queen is now: {mazeJangleController.HaveQueen}");
        //    InteractBeeHive();
    }




    public void farm2fix()
    {
        menuManager.onLevel2();
    }

    public void farm3fix()
    {
        menuManager.onLevel3();
    }
}