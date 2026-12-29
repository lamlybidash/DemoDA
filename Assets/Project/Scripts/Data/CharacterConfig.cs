using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewCharacter",
    menuName = "Game/Character/Character Config"
)]
public class CharacterConfig : ScriptableObject
{
    [Header("Character Information")]
    [SerializeField] private int id;
    [SerializeField] private string characterName;

    [Header("Attributes")]
    [SerializeField, Range(0f, 1f)]
    private float attribute1;

    [SerializeField, Range(0f, 1f)]
    private float attribute2;

    [SerializeField, Range(0f, 1f)]
    private float attribute3;

    [Header("Images")]
    [SerializeField] private Sprite faceImage;
    [SerializeField] private Sprite fullImage;

    [Header("Skin IDs")]
    [SerializeField]
    private List<int> skinIds = new List<int>();

    public int Id => id;

    public string CharacterName => characterName;

    public float Attribute1 => attribute1;
    public float Attribute2 => attribute2;
    public float Attribute3 => attribute3;

    public Sprite FaceImage => faceImage;
    public Sprite FullImage => fullImage;

    public IReadOnlyList<int> SkinIds => skinIds;
}