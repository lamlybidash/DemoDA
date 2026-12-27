using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CharacterSkinData
{
    [Header("Skin Information")]
    [SerializeField] private string skinId;
    [SerializeField] private string skinName;

    [TextArea(2, 5)]
    [SerializeField] private string description;

    [Header("Skin Images")]
    [SerializeField] private Sprite avatar;
    [SerializeField] private Sprite fullBodyImage;

    [Header("Unlock")]
    [SerializeField] private bool unlockedByDefault = true;

    public string SkinId => skinId;
    public string SkinName => skinName;
    public string Description => description;
    public Sprite Avatar => avatar;
    public Sprite FullBodyImage => fullBodyImage;
    public bool UnlockedByDefault => unlockedByDefault;
}

[CreateAssetMenu(fileName = "NewCharacterConfig", menuName = "Game/Character/Character Config")]
public class CharacterConfig : ScriptableObject
{
    [Header("Character Information")]
    [SerializeField] private string characterId;
    [SerializeField] private string characterName;

    [Header("Character Images")]
    [SerializeField] private Sprite avatar;
    [SerializeField] private Sprite fullBodyImage;

    [Header("Character Stats")]
    [SerializeField, Range(0f, 100f)]
    private float power = 50f;

    [SerializeField, Range(0f, 100f)]
    private float baseHealth = 50f;

    [SerializeField, Range(0f, 100f)]
    private float luck = 50f;

    [Header("Unlock")]
    [SerializeField] private bool unlockedByDefault = true;

    [Header("Skins")]
    [SerializeField] private List<CharacterSkinData> skins = new List<CharacterSkinData>();

    public string CharacterId => characterId;
    public string CharacterName => characterName;

    public Sprite Avatar => avatar;
    public Sprite FullBodyImage => fullBodyImage;

    public float Power => power;
    public float BaseHealth => baseHealth;
    public float Luck => luck;

    public bool UnlockedByDefault => unlockedByDefault;

    public IReadOnlyList<CharacterSkinData> Skins => skins;
}