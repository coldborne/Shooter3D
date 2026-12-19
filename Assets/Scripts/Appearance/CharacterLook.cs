using UnityEngine;

[CreateAssetMenu(fileName = "Character Look", menuName = "Emoji Shooter/Character Look")]
public class CharacterLook : ScriptableObject
{
    [SerializeField] private string _title;
    [SerializeField] private Sprite _icon;
    [SerializeField] private GameObject _body;
    [SerializeField] private Material _skinMaterial;

    public string Title => _title;
    public Sprite Icon => _icon;
    public GameObject Body => _body;
    public Material SkinMaterial => _skinMaterial;
}
