using UnityEngine;

[CreateAssetMenu(fileName = "YeniKarakterVerisi", menuName = "Oyun/Karakter Verisi")]
public class CharacterData : ScriptableObject 
{
    [Header("Karakter Ayarları")]
    public float yercekimiGucu = 3f;

    [Header("Oyun Zorluk Ayarları")]
    public float uretimHizi = 2.5f;
    public float engelHizi = 5f;
}