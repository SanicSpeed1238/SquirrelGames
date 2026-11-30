using UnityEngine;
using TMPro;

public class CustomizedPlayer : MonoBehaviour
{
    public enum CustomizationReference
    {
        Player,
        NPC,
    }
    [Header("Reference for Customization Data")]
    public CustomizationReference customizationReference = CustomizationReference.Player;

    [Header("Player Settings")]
    [Range(0, 4)]
    public int playerID = 0;

    [Header("NPC Settings")]
    public bool randomizeCustomizations;
    public int hatOption;
    public int bodyOption;

    [Header("Customization Objects")]
    public GameObject squirrelHats;
    public GameObject squirrelBodies;

    [Header("Squirrel Mesh Renders")]
    public SkinnedMeshRenderer[] squirrelBodyParts;

    // Chosen Customizations
    [HideInInspector] public string currentName = "PLAYER";
    [HideInInspector] public int currentHat = 0;
    [HideInInspector] public int currentBody = 0;

    private void Start()
    {
        if (ValidPlayerController())
            playerID = GetComponentInParent<Base_PlayerController>().playerID;

        ApplyAppearance();
        ApplyName();
    }

    private void ApplyAppearance()
    {
        switch (customizationReference)
        {
            case CustomizationReference.Player:
                if (ValidJoinData())
                {
                    // Apply Body
                    currentBody = PlayerJoinData.Instance.playerCustomizations[playerID - 1].bodyOption;
                    Material newMat = squirrelBodies.transform.GetChild(currentBody).GetComponent<MeshRenderer>().material;
                    foreach (SkinnedMeshRenderer bodyPart in squirrelBodyParts) { bodyPart.material = newMat; }

                    // Apply Hat
                    currentHat = PlayerJoinData.Instance.playerCustomizations[playerID - 1].hatOption;
                    squirrelHats.transform.GetChild(0).gameObject.SetActive(false);
                    squirrelHats.transform.GetChild(currentHat).gameObject.SetActive(true);
                }
                break;      

            case CustomizationReference.NPC:
                break;
        }
    }
    private void ApplyName()
    {
        switch (customizationReference)
        {
            case CustomizationReference.Player:
                if (ValidJoinData() && ValidPlayerController())
                {
                    // Get Name from PlayerData
                    string playerTextObject = "Player" + playerID;
                    currentName = PlayerJoinData.Instance.playerCustomizations[playerID - 1].playerName;

                    // Apply Name to UI
                    GameObject uiName = MG_GameManager.Instance.scoresUI.transform.Find(playerTextObject).Find("Name").gameObject;
                    uiName.GetComponent<TextMeshProUGUI>().text = currentName;
                }
                break;

            case CustomizationReference.NPC:
                break;
        }
    }

    private bool ValidJoinData()
    {
        if (PlayerJoinData.Instance != null) return true;
        else return false;
    }
    private bool ValidPlayerController()
    {
        if (GetComponentInParent<Base_PlayerController>() != null) return true;
        else return false;
    }
}