using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "CharacterDatabase",
    menuName = "Game/Character/Character Database"
)]
public class CharacterDatabase : ScriptableObject
{
    [SerializeField]
    private List<CharacterConfig> characters =
        new List<CharacterConfig>();

    public IReadOnlyList<CharacterConfig> Characters => characters;

    public CharacterConfig GetCharacterById(string characterId)
    {
        for (int i = 0; i < characters.Count; i++)
        {
            CharacterConfig character = characters[i];

            if (character != null &&
                character.CharacterId == characterId)
            {
                return character;
            }
        }

        return null;
    }
}