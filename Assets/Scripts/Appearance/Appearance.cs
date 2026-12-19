using System;
using UnityEngine;

public class Appearance : MonoBehaviour
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    [SerializeField] private CharacterLook _look;
    [SerializeField] private FaceSet _faceSet;
    [SerializeField] private Transform _bodySocket;
    [SerializeField] private Weapon _weapon;

    private GameObject _body;
    private Renderer _bodyRenderer;
    private int _skinMaterialIndex = -1;
    private Color _skinColor;
    private GameObject[] _faces;
    private int _stageIndex = -1;
    private MaterialPropertyBlock _propertyBlock;

    public event Action<CharacterLook> LookChanged;
    public event Action<int> FaceChanged;

    public CharacterLook Look => _look;
    public FaceStage CurrentStage => _stageIndex >= 0 ? _faceSet.Stages[_stageIndex] : null;
    public int StageIndex => _stageIndex;
    public WeaponConfig WeaponConfig => _weapon != null ? _weapon.Config : null;

    private void Awake()
    {
        _propertyBlock = new MaterialPropertyBlock();
        ClearPreview();
        CreateFaces();

        if (_look != null)
        {
            SetLook(_look);
        }

        ShowHealth(1f);
    }

    public void SetLook(CharacterLook look)
    {
        if (_body != null)
        {
            Destroy(_body);
        }

        _look = look;
        _body = Instantiate(look.Body, _bodySocket);
        _body.transform.localPosition = Vector3.zero;
        _body.transform.localRotation = Quaternion.identity;
        LayerChanger.SetLayer(_body, gameObject.layer);

        _bodyRenderer = _body.GetComponentInChildren<Renderer>();
        _skinMaterialIndex = Array.IndexOf(_bodyRenderer.sharedMaterials, look.SkinMaterial);
        _skinColor = look.SkinMaterial != null ? look.SkinMaterial.GetColor(BaseColorId) : Color.white;

        ApplySkinTint();
        LookChanged?.Invoke(look);
    }

    public void SetWeapon(WeaponConfig config)
    {
        _weapon.Equip(config);
    }

    public void ShowHealth(float healthRatio)
    {
        int stageIndex = _faceSet.FindStageIndex(healthRatio);

        if (stageIndex == _stageIndex)
        {
            return;
        }

        _stageIndex = stageIndex;

        for (int faceIndex = 0; faceIndex < _faces.Length; faceIndex++)
        {
            _faces[faceIndex].SetActive(faceIndex == stageIndex);
        }

        ApplySkinTint();
        FaceChanged?.Invoke(stageIndex);
    }

    private void ClearPreview()
    {
        foreach (Transform child in _bodySocket)
        {
            Destroy(child.gameObject);
        }
    }

    private void CreateFaces()
    {
        _faces = new GameObject[_faceSet.Stages.Count];

        for (int stageIndex = 0; stageIndex < _faces.Length; stageIndex++)
        {
            GameObject face = Instantiate(_faceSet.Stages[stageIndex].Face, _bodySocket);
            face.transform.localPosition = Vector3.zero;
            face.transform.localRotation = Quaternion.identity;
            face.SetActive(false);
            LayerChanger.SetLayer(face, gameObject.layer);
            _faces[stageIndex] = face;
        }
    }

    private void ApplySkinTint()
    {
        if (_bodyRenderer == null || _skinMaterialIndex < 0 || _stageIndex < 0)
        {
            return;
        }

        FaceStage stage = _faceSet.Stages[_stageIndex];
        _propertyBlock.SetColor(BaseColorId, Color.Lerp(_skinColor, stage.SkinTint, stage.SkinTintStrength));
        _bodyRenderer.SetPropertyBlock(_propertyBlock, _skinMaterialIndex);
    }
}
