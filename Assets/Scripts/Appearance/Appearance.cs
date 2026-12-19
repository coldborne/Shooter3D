using System;
using System.Collections.Generic;
using UnityEngine;

public class Appearance : MonoBehaviour
{
    public const string BodyModelName = "Model";
    public const string TorsoName = "Torso";

    private const string RemovedSuffix = " (Removed)";

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    [SerializeField] private CharacterLook _look;
    [SerializeField] private FaceSet _faceSet;
    [SerializeField] private Transform _bodySocket;
    [SerializeField] private Weapon _weapon;

    private readonly List<SkinSlot> _skinSlots = new List<SkinSlot>();

    private GameObject _body;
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
            AttachFaces(_bodySocket, false);
            Remove(_body);
        }

        _look = look;
        _body = Instantiate(look.Body, _bodySocket);
        _body.name = BodyModelName;
        _body.transform.localPosition = Vector3.zero;
        _body.transform.localRotation = Quaternion.identity;
        LayerChanger.SetLayer(_body, gameObject.layer);

        Transform torso = FindChild(_body.transform, TorsoName);
        AttachFaces(torso != null ? torso : _bodySocket, true);

        _skinColor = look.SkinMaterial != null ? look.SkinMaterial.GetColor(BaseColorId) : Color.white;
        CollectSkinSlots(look.SkinMaterial);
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

    private static Transform FindChild(Transform parent, string childName)
    {
        foreach (Transform child in parent.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == childName)
            {
                return child;
            }
        }

        return null;
    }

    private static void Remove(GameObject target)
    {
        target.name += RemovedSuffix;
        target.SetActive(false);
        Destroy(target);
    }

    private void ClearPreview()
    {
        foreach (Transform child in _bodySocket)
        {
            Remove(child.gameObject);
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

    private void AttachFaces(Transform parent, bool keepWorldPosition)
    {
        foreach (GameObject face in _faces)
        {
            face.transform.SetParent(parent, keepWorldPosition);

            if (keepWorldPosition == false)
            {
                face.transform.localPosition = Vector3.zero;
                face.transform.localRotation = Quaternion.identity;
            }
        }
    }

    private void CollectSkinSlots(Material skinMaterial)
    {
        _skinSlots.Clear();

        foreach (Renderer bodyRenderer in _body.GetComponentsInChildren<Renderer>(true))
        {
            int materialIndex = Array.IndexOf(bodyRenderer.sharedMaterials, skinMaterial);

            if (materialIndex >= 0)
            {
                _skinSlots.Add(new SkinSlot(bodyRenderer, materialIndex));
            }
        }
    }

    private void ApplySkinTint()
    {
        if (_stageIndex < 0)
        {
            return;
        }

        FaceStage stage = _faceSet.Stages[_stageIndex];
        _propertyBlock.SetColor(BaseColorId, Color.Lerp(_skinColor, stage.SkinTint, stage.SkinTintStrength));

        foreach (SkinSlot slot in _skinSlots)
        {
            slot.Renderer.SetPropertyBlock(_propertyBlock, slot.MaterialIndex);
        }
    }

    private readonly struct SkinSlot
    {
        public readonly Renderer Renderer;
        public readonly int MaterialIndex;

        public SkinSlot(Renderer renderer, int materialIndex)
        {
            Renderer = renderer;
            MaterialIndex = materialIndex;
        }
    }
}
