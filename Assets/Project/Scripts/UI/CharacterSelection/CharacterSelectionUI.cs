using UnityEngine;
using UnityEngine.UI;

public class CharacterSelectionUI : MonoBehaviour
{


    [Header("Database")]
    [SerializeField]
    private CharacterDatabase characterDatabase;

    [Header("Panels")]
    [SerializeField]
    private GameObject characterPanel;

    [SerializeField]
    private GameObject skinPanel;

    [Header("Character Slots")]
    [SerializeField]
    private GameObject[] characterSlots;

    [Header("Skin Slots")]
    [SerializeField]
    private GameObject[] skinSlots;

    [SerializeField] private TMPro.TextMeshProUGUI characterNameTextChan;
    [SerializeField] private TMPro.TextMeshProUGUI characterNameTextI4;

    [Header("Character Information")]
    [SerializeField]
    private Slider attribute1Slider;

    [SerializeField]
    private Slider attribute2Slider;

    [SerializeField]
    private Slider attribute3Slider;

    [Header("Character Information in Skin Panel")]
    [SerializeField]
    private Slider slider1;

    [SerializeField]
    private Slider slider2;

    [SerializeField]
    private Slider slider3;

    [Header("Image Select")]
    [SerializeField] private Sprite selectedSprite;
    [SerializeField] private Sprite nonSelectedSprite;

    [Header("Preview")]
    [SerializeField] private Image fullCharacterImage;
    [SerializeField] private Image fullSkinImage;

    private CharacterConfig selectedCharacter;

    private SkinConfig selectedSkin;

    // Thứ tự skin của nhân vật đang chọn.
    // Bắt đầu từ 1.
    private int selectedSkinIndex;

    public CharacterConfig SelectedCharacter =>
        selectedCharacter;

    public SkinConfig SelectedSkin =>
        selectedSkin;

    public int SelectedSkinIndex =>
        selectedSkinIndex;

    private void Start()
    {
        InitializeSelection();
    }

    // =========================================
    // INITIALIZE
    // =========================================

    private void InitializeSelection()
    {
        if (characterDatabase == null)
        {
            Debug.LogError("CharacterDatabase is missing.");
            return;
        }

        InitializeSliders();

        RefreshCharacterSlots();

        HideAllSkinSlots();

        if (characterPanel != null)
        {
            characterPanel.SetActive(true);
        }

        if (skinPanel != null)
        {
            skinPanel.SetActive(false);
        }

        // Mặc định chọn nhân vật có ID = 1.
        SelectCharacterById(1);
    }

    private void InitializeSliders()
    {
        Slider[] sliders =
        {
            attribute1Slider,
            attribute2Slider,
            attribute3Slider,
            slider1,
            slider2,
            slider3
        };

        foreach (Slider slider in sliders)
        {
            if (slider == null)
            {
                continue;
            }

            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.interactable = false;
        }
    }

    // =========================================
    // CHARACTER SELECTION
    // =========================================

    public void OnCharacterSlotClicked(string slotName)
    {
        if (!TryGetIndexFromName(slotName, "char", out int characterId))
        {
            return;
        }
        SelectCharacterById(characterId);
    }

    public void SelectCharacterById(int characterId)
    {
        CharacterConfig character = characterDatabase.GetCharacterById(characterId);

        if (character == null)
        {
            Debug.LogWarning( $"Character ID {characterId} not found.");
            return;
        }
        string oldObjectName = selectedCharacter != null ? $"char{selectedCharacter.Id}" : "char1";
        selectedCharacter = character;
        string newObjectName = selectedCharacter != null ? $"char{selectedCharacter.Id}" : "char1";

        if (oldObjectName != "None")
        {
            bool a = false;
            bool b = false;

            foreach (GameObject slot in characterSlots)
            {
                if (slot != null && slot.name == oldObjectName &&  !a)
                {
                    // Reset lại màu sắc của ô nhân vật cũ.
                    Image image = slot.transform.GetComponent<Image>();
                    if (image != null)
                    {
                        image.sprite = nonSelectedSprite; // Khung mặc định
                        a = true;
                    }
                    
                }

                if (slot != null && slot.name == newObjectName && !b)
                {
                    Image image = slot.transform.GetComponent<Image>();
                    if (image != null)
                    {
                        image.sprite = selectedSprite; // Khung chon
                        b = true;
                    }
                }

                if (a && b)
                {
                    break;
                }
            }
        }

        // Khi đổi nhân vật, reset skin cũ.
        selectedSkin = null;
        selectedSkinIndex = 0;

        UpdateCharacterInformation();

        UpdateFullImage(character.FullImage);

        // Kiểm tra và chọn skin đầu tiên nếu có.
        SelectDefaultSkin();
    }

    private void UpdateCharacterInformation()
    {
        if (selectedCharacter == null)
        {
            return;
        }

        if (attribute1Slider != null)
        {
            attribute1Slider.SetValueWithoutNotify(selectedCharacter.Attribute1);
            slider1.SetValueWithoutNotify(selectedCharacter.Attribute1);
        }

        if (attribute2Slider != null)
        {
            attribute2Slider.SetValueWithoutNotify(selectedCharacter.Attribute2);
            slider2.SetValueWithoutNotify(selectedCharacter.Attribute2);
        }

        if (attribute3Slider != null)
        {
            attribute3Slider.SetValueWithoutNotify(selectedCharacter.Attribute3);
            slider3.SetValueWithoutNotify(selectedCharacter.Attribute3);
        }

        if (characterNameTextChan != null)
        {
            characterNameTextChan.text = selectedCharacter.CharacterName;
        }

        if (characterNameTextI4 != null)
        {
            characterNameTextI4.text = selectedCharacter.CharacterName;
        }
    }

    // =========================================
    // CHARACTER SLOT AVATARS
    // =========================================

    public void RefreshCharacterSlots()
    {
        if (characterSlots == null)
        {
            return;
        }

        foreach (GameObject slot in characterSlots)
        {
            if (slot == null)
            {
                continue;
            }

            if (!TryGetIndexFromName(slot.name, "char", out int characterId))
            {
                slot.SetActive(false);
                continue;
            }

            CharacterConfig character = characterDatabase.GetCharacterById(characterId);

            if (character == null)
            {
                slot.SetActive(false);
                continue;
            }

            slot.SetActive(true);
            Debug.Log(character.FaceImage);
            Debug.Log(slot);
            SetSlotImage(slot, character.FaceImage);
        }
    }

    // =========================================
    // SKIN SELECTION
    // =========================================

    public void OnContinueButtonClicked()
    {
        if (selectedCharacter == null)
        {
            Debug.LogWarning("No character selected.");
            return;
        }

        RefreshSkinSlots();

        if (characterPanel != null)
        {
            characterPanel.SetActive(false);
        }

        if (skinPanel != null)
        {
            skinPanel.SetActive(true);
        }
    }

    private void SelectDefaultSkin()
    {
        if (selectedCharacter == null || selectedCharacter.SkinIds.Count == 0)
        {
            selectedSkin = null;
            selectedSkinIndex = 0;
            return;
        }
        SelectSkinByIndex(1);
    }

    public void OnSkinSlotClicked(string slotName)
    {
        if (!TryGetIndexFromName(slotName, "sk", out int skinIndex))
        {
            return;
        }
        SelectSkinByIndex(skinIndex);
    }

    public void SelectSkinByIndex(int skinIndex)
    {
        if (selectedCharacter == null)
        {
            return;
        }

        int skinCount = selectedCharacter.SkinIds.Count;

        // Tên object bắt đầu từ sk1.
        // List trong C# bắt đầu từ 0.
        if (skinIndex < 1 || skinIndex > skinCount)
        {
            Debug.LogWarning($"Skin index {skinIndex} is invalid.");
            return;
        }

        int skinId = selectedCharacter.SkinIds[skinIndex - 1];

        SkinConfig skin = characterDatabase.GetSkinById(skinId);

        if (skin == null)
        {
            Debug.LogWarning($"Skin ID {skinId} not found.");

            return;
        }

        selectedSkin = skin;

        selectedSkinIndex = skinIndex;

        // Chỉ thay ảnh skin khi đang ở panel skin.
        if (skinPanel != null && skinPanel.activeSelf)
        {
            Debug.Log($"Updating full image to skin: {skin.FullImage}");
            UpdateFullSkinImage(skin.FullImage);
        }
    }

    // =========================================
    // SKIN SLOT AVATARS
    // =========================================

    public void RefreshSkinSlots()
    {
        if (skinSlots == null || selectedCharacter == null)
        {
            return;
        }

        int skinCount = selectedCharacter.SkinIds.Count;

        foreach (GameObject slot in skinSlots)
        {
            if (slot == null)
            {
                continue;
            }

            if (!TryGetIndexFromName( slot.name, "sk", out int skinIndex))
            {
                slot.SetActive(false);
                continue;
            }

            // Ẩn những ô vượt quá số skin của nhân vật.
            if (skinIndex < 1 || skinIndex > skinCount)
            {
                slot.SetActive(false);
                continue;
            }

            int skinId = selectedCharacter.SkinIds[skinIndex - 1];

            SkinConfig skin = characterDatabase.GetSkinById(skinId);

            if (skin == null)
            {
                slot.SetActive(false);

                Debug.LogWarning($"Skin ID {skinId} not found.");

                continue;
            }

            slot.SetActive(true);

            SetSlotImage(slot, skin.FaceImage);
        }

        // Khi mở panel skin, hiển thị skin đang chọn.
        if (selectedSkin != null)
        {
            UpdateFullSkinImage(selectedSkin.FullImage);
        }
    }

    private void HideAllSkinSlots()
    {
        if (skinSlots == null)
        {
            return;
        }

        foreach (GameObject slot in skinSlots)
        {
            if (slot != null)
            {
                slot.SetActive(false);
            }
        }
    }

    // =========================================
    // UI UTILITY
    // =========================================

    private void SetSlotImage(GameObject slot, Sprite sprite)
    {
        Image image = slot.transform.Find("Avt").GetComponent<Image>();
        if (image == null)
        {
            Debug.LogWarning( $"{slot.name} has no Image component.");
            return;
        }
        image.sprite = sprite;
    }

    private void UpdateFullImage(Sprite sprite)
    {
        if (fullCharacterImage == null)
        {
            return;
        }
        fullCharacterImage.sprite = sprite;

        fullCharacterImage.enabled = sprite != null;
    }

    private void UpdateFullSkinImage(Sprite sprite)
    {
        if (fullSkinImage == null)
        {
            return;
        }
        fullSkinImage.sprite = sprite;

        fullSkinImage.enabled = sprite != null;
    }
    private bool TryGetIndexFromName(string objectName, string prefix, out int index)
    {
        index = 0;

        if (string.IsNullOrEmpty(objectName))
        {
            return false;
        }

        if (!objectName.StartsWith(prefix))
        {
            return false;
        }

        string numberText = objectName.Substring(prefix.Length);

        if (!int.TryParse(numberText, out index))
        {
            Debug.LogWarning( $"Invalid selection object name: {objectName}");

            return false;
        }

        return index > 0;
    }

    // =========================================
    // BACK
    // =========================================

    public void OnBackButtonClicked()
    {
        if (skinPanel != null &&
            skinPanel.activeSelf)
        {
            skinPanel.SetActive(false);

            if (characterPanel != null)
            {
                characterPanel.SetActive(true);
            }

            if (selectedCharacter != null)
            {
                UpdateFullImage(selectedCharacter.FullImage);
            }
        }
    }

    // =========================================
    // START GAME
    // =========================================

    public void OnStartButtonClicked()
    {
        if (selectedCharacter == null)
        {
            Debug.LogWarning("No character selected.");
            return;
        }

        if (selectedSkin == null)
        {
            Debug.LogWarning("No skin selected.");
            return;
        }

        SaveSelection();

        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager not found.");
            return;
        }

        GameManager.Instance.SceneLoader.LoadGameplay();
    }

    private void SaveSelection()
    {
        PlayerPrefs.SetInt(
            "SelectedCharacterId",
            selectedCharacter.Id
        );

        PlayerPrefs.SetInt(
            "SelectedSkinId",
            selectedSkin.Id
        );

        PlayerPrefs.SetInt(
            "SelectedSkinIndex",
            selectedSkinIndex
        );

        PlayerPrefs.Save();

        Debug.Log(
            $"Character: {selectedCharacter.Id} | " +
            $"Skin ID: {selectedSkin.Id} | " +
            $"Skin Index: {selectedSkinIndex}"
        );
    }
}