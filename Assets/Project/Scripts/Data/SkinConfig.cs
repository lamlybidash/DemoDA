using UnityEngine;

[CreateAssetMenu(
    fileName = "NewSkin",
    menuName = "Game/Character/Skin Config"
)]
public class SkinConfig : ScriptableObject
{
    [Header("Skin Information")]
    [SerializeField] private int id;

    [Header("Skin Images")]
    [SerializeField] private Sprite faceImage;
    [SerializeField] private Sprite fullImage;

    public int Id => id;

    public Sprite FaceImage => faceImage;
    public Sprite FullImage => fullImage;
}