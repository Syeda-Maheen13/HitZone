// File: CharacterData.cs
using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacterData", menuName = "FightingGame/CharacterData")]
public class CharacterData : ScriptableObject
{
    public string characterName;
    public Sprite characterImage;
    public Sprite characterPortrait;
    public Sprite characterFullBody;
}
