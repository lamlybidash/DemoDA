using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "CharacterDatabase",
    menuName = "Game/Character/Character Database"
)]
public class CharacterDatabase : ScriptableObject
{
    [Header("Characters")]
    [SerializeField]
    private List<CharacterConfig> characters =
        new List<CharacterConfig>();

    [Header("Skins")]
    [SerializeField]
    private List<SkinConfig> skins =
        new List<SkinConfig>();

    public IReadOnlyList<CharacterConfig> Characters =>
        characters;

    public IReadOnlyList<SkinConfig> Skins =>
        skins;

    public CharacterConfig GetCharacterById(int id)
    {
        for (int i = 0; i < characters.Count; i++)
        {
            if (characters[i] != null &&
                characters[i].Id == id)
            {
                return characters[i];
            }
        }

        return null;
    }

    public SkinConfig GetSkinById(int id)
    {
        for (int i = 0; i < skins.Count; i++)
        {
            if (skins[i] != null && skins[i].Id == id)
            {
                return skins[i];
            }
        }

        return null;
    }
}