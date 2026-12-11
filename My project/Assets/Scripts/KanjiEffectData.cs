using UnityEngine;

// Š¿š‚ÌŒø‰Ê‚Ìí—Ş
public enum KanjiEffectType
{
    Heal,   // HP‰ñ•œ
    Damage  // HPƒ_ƒ[ƒW
}

[CreateAssetMenu(
    fileName = "KanjiEffectData",
    menuName = "Game/Kanji Effect Data"
)]
public class KanjiEffectData : ScriptableObject
{
    [Header("Œø‰Êİ’è")]
    public KanjiEffectType effectType;

    [Header("Œø‰Ê—Ê")]
    public int effectAmount = 20;
}