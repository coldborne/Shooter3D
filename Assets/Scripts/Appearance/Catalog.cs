using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Catalog", menuName = "Emoji Shooter/Catalog")]
public class Catalog : ScriptableObject
{
    [SerializeField] private List<WeaponConfig> _weapons = new List<WeaponConfig>();
    [SerializeField] private List<CharacterLook> _looks = new List<CharacterLook>();

    public IReadOnlyList<WeaponConfig> Weapons => _weapons;
    public IReadOnlyList<CharacterLook> Looks => _looks;
}
