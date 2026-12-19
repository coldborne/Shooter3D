using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class AnimationBuilder
{
    private const string AnimationsFolder = "Animations";
    private const string AnimationsPath = "Assets/Resources/" + AnimationsFolder;
    private const string ControllerPath = AnimationsPath + "/Character.controller";
    private const string IdleClipPath = AnimationsPath + "/Idle.anim";
    private const string WalkClipPath = AnimationsPath + "/Walk.anim";
    private const string IdleStateName = "Idle";
    private const string WalkStateName = "Walk";
    private const string BodyPath = "Body";
    private const string WeaponPath = "Weapon";
    private const string StepFunctionName = "Step";
    private const string LegPrefix = "Leg";
    private const string ArmPrefix = "Arm";

    private const float IdleDuration = 2.4f;
    private const float WalkDuration = 0.5f;
    private const int IdleSampleCount = 24;
    private const int WalkSampleCount = 20;
    private const float TransitionDuration = 0.15f;
    private const float StepEventOffset = 0.02f;

    private const float LegSwing = 30f;
    private const float ArmSwing = 24f;
    private const float ArmInward = 12f;
    private const float TorsoLean = 4f;
    private const float TorsoTwist = 3f;
    private const float TorsoRoll = 2f;
    private const float HoldBob = 2f;
    private const float BreathLift = 0.012f;
    private const float BreathLean = 1.5f;
    private const float IdleArmSway = 2.5f;
    private const float GripOffset = 0.04f;

    public static RuntimeAnimatorController Build(GameObject bodyModel, Vector3 weaponSocketPosition)
    {
        Rig rig = new Rig(bodyModel, weaponSocketPosition);

        if (rig.IsValid == false)
        {
            Debug.LogError($"Body {bodyModel.name} needs Torso, two legs and two arms to be animated");
            return null;
        }

        CreateFolder();
        AnimationClip idle = CreateClip(IdleClipPath, rig, IdleDuration, IdleSampleCount, rig.IdlePose);
        AnimationClip walk = CreateClip(WalkClipPath, rig, WalkDuration, WalkSampleCount, rig.WalkPose);
        AnimationUtility.SetAnimationEvents(walk, new[]
        {
            new AnimationEvent { time = StepEventOffset, functionName = StepFunctionName },
            new AnimationEvent { time = WalkDuration * 0.5f + StepEventOffset, functionName = StepFunctionName },
        });

        AnimatorController controller = CreateController(idle, walk);
        AssetDatabase.SaveAssets();
        return controller;
    }

    private static void CreateFolder()
    {
        if (AssetDatabase.IsValidFolder(AnimationsPath) == false)
        {
            AssetDatabase.CreateFolder("Assets/Resources", AnimationsFolder);
        }
    }

    private static AnimationClip CreateClip(string path, Rig rig, float duration, int sampleCount, System.Func<float, Pose> sample)
    {
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);

        if (clip == null)
        {
            clip = new AnimationClip();
            AssetDatabase.CreateAsset(clip, path);
        }

        clip.ClearCurves();
        Pose[] poses = Enumerable.Range(0, sampleCount).Select(index => sample((float)index / sampleCount)).ToArray();

        WritePosition(clip, BodyPath, poses.Select(pose => pose.BodyOffset).ToArray(), duration);
        WritePosition(clip, WeaponPath, poses.Select(pose => rig.WeaponSocketPosition + pose.WeaponOffset).ToArray(), duration);
        WritePosition(clip, rig.TorsoPath, poses.Select(pose => rig.TorsoPosition + pose.TorsoOffset).ToArray(), duration);
        WriteRotation(clip, rig.TorsoPath, poses.Select(pose => pose.Torso).ToArray(), duration);
        WriteRotation(clip, rig.LeftLegPath, poses.Select(pose => pose.LeftLeg).ToArray(), duration);
        WriteRotation(clip, rig.RightLegPath, poses.Select(pose => pose.RightLeg).ToArray(), duration);
        WriteRotation(clip, rig.FreeArmPath, poses.Select(pose => pose.FreeArm).ToArray(), duration);
        WriteRotation(clip, rig.HoldingArmPath, poses.Select(pose => pose.HoldingArm).ToArray(), duration);
        clip.EnsureQuaternionContinuity();

        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        EditorUtility.SetDirty(clip);
        return clip;
    }

    private static void WritePosition(AnimationClip clip, string path, Vector3[] values, float duration)
    {
        for (int axis = 0; axis < 3; axis++)
        {
            float[] samples = values.Select(value => value[axis]).ToArray();
            SetCurve(clip, path, $"m_LocalPosition.{"xyz"[axis]}", samples, duration);
        }
    }

    private static void WriteRotation(AnimationClip clip, string path, Quaternion[] values, float duration)
    {
        for (int index = 1; index < values.Length; index++)
        {
            if (Quaternion.Dot(values[index - 1], values[index]) < 0f)
            {
                Quaternion value = values[index];
                values[index] = new Quaternion(-value.x, -value.y, -value.z, -value.w);
            }
        }

        for (int axis = 0; axis < 4; axis++)
        {
            float[] samples = values.Select(value => value[axis]).ToArray();
            SetCurve(clip, path, $"m_LocalRotation.{"xyzw"[axis]}", samples, duration);
        }
    }

    private static void SetCurve(AnimationClip clip, string path, string property, float[] samples, float duration)
    {
        int count = samples.Length;
        float step = duration / count;
        Keyframe[] keys = new Keyframe[count + 1];

        for (int index = 0; index <= count; index++)
        {
            float previous = samples[(index - 1 + count) % count];
            float next = samples[(index + 1) % count];
            float tangent = (next - previous) / (2f * step);
            keys[index] = new Keyframe(index * step, samples[index % count], tangent, tangent);
        }

        EditorCurveBinding binding = EditorCurveBinding.FloatCurve(path, typeof(Transform), property);
        AnimationUtility.SetEditorCurve(clip, binding, new AnimationCurve(keys));
    }

    private static AnimatorController CreateController(AnimationClip idle, AnimationClip walk)
    {
        AssetDatabase.DeleteAsset(ControllerPath);
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        controller.AddParameter(CharacterAnimator.IsMovingParameter, AnimatorControllerParameterType.Bool);
        controller.AddParameter(new AnimatorControllerParameter
        {
            name = CharacterAnimator.MoveSpeedParameter,
            type = AnimatorControllerParameterType.Float,
            defaultFloat = 1f,
        });

        AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
        AnimatorState idleState = stateMachine.AddState(IdleStateName);
        idleState.motion = idle;

        AnimatorState walkState = stateMachine.AddState(WalkStateName);
        walkState.motion = walk;
        walkState.speedParameterActive = true;
        walkState.speedParameter = CharacterAnimator.MoveSpeedParameter;

        stateMachine.defaultState = idleState;
        AddTransition(idleState, walkState, AnimatorConditionMode.If);
        AddTransition(walkState, idleState, AnimatorConditionMode.IfNot);
        return controller;
    }

    private static void AddTransition(AnimatorState from, AnimatorState to, AnimatorConditionMode mode)
    {
        AnimatorStateTransition transition = from.AddTransition(to);
        transition.hasExitTime = false;
        transition.duration = TransitionDuration;
        transition.AddCondition(mode, 0f, CharacterAnimator.IsMovingParameter);
    }

    private struct Pose
    {
        public Vector3 BodyOffset;
        public Vector3 TorsoOffset;
        public Vector3 WeaponOffset;
        public Quaternion Torso;
        public Quaternion LeftLeg;
        public Quaternion RightLeg;
        public Quaternion FreeArm;
        public Quaternion HoldingArm;
    }

    private class Rig
    {
        private readonly float _legLength;
        private readonly float _freeArmSide;
        private readonly Quaternion _holdRotation = Quaternion.identity;

        public Rig(GameObject bodyModel, Vector3 weaponSocketPosition)
        {
            WeaponSocketPosition = weaponSocketPosition;
            Dictionary<string, Transform> parts = bodyModel.GetComponentsInChildren<Transform>(true)
                .GroupBy(part => part.name)
                .ToDictionary(group => group.Key, group => group.First());

            if (parts.TryGetValue(Appearance.TorsoName, out Transform torso) == false)
            {
                return;
            }

            Transform[] legs = parts.Values.Where(part => part.name.StartsWith(LegPrefix)).OrderBy(part => part.localPosition.x).ToArray();
            Transform[] arms = parts.Values.Where(part => part.name.StartsWith(ArmPrefix)).ToArray();

            if (legs.Length != 2 || arms.Length != 2)
            {
                return;
            }

            float weaponSide = Mathf.Sign(weaponSocketPosition.x);
            Transform holdingArm = arms.First(arm => Mathf.Sign(GetCharacterPosition(arm, bodyModel.transform).x) == weaponSide);
            Transform freeArm = arms.First(arm => arm != holdingArm);

            TorsoPath = GetPath(torso, bodyModel.transform);
            TorsoPosition = torso.localPosition;
            LeftLegPath = GetPath(legs[0], bodyModel.transform);
            RightLegPath = GetPath(legs[1], bodyModel.transform);
            HoldingArmPath = GetPath(holdingArm, bodyModel.transform);
            FreeArmPath = GetPath(freeArm, bodyModel.transform);

            _legLength = -GetBounds(legs[0]).min.y;
            _freeArmSide = Mathf.Sign(GetCharacterPosition(freeArm, bodyModel.transform).x);

            Vector3 restDirection = GetBounds(holdingArm).center;
            Vector3 grip = weaponSocketPosition + new Vector3(0f, -GripOffset, -GripOffset);
            Vector3 targetDirection = grip - GetCharacterPosition(holdingArm, bodyModel.transform);
            _holdRotation = Quaternion.FromToRotation(restDirection, targetDirection);
            IsValid = true;
        }

        public bool IsValid { get; }
        public Vector3 WeaponSocketPosition { get; }
        public Vector3 TorsoPosition { get; }
        public string TorsoPath { get; }
        public string LeftLegPath { get; }
        public string RightLegPath { get; }
        public string HoldingArmPath { get; }
        public string FreeArmPath { get; }

        public Pose IdlePose(float phase)
        {
            float breath = Mathf.Sin(phase * Mathf.PI * 2f);
            float lift = (breath + 1f) * 0.5f * BreathLift;
            Quaternion torso = Quaternion.Euler(BreathLean * breath, 0f, 0f);

            return new Pose
            {
                BodyOffset = Vector3.zero,
                TorsoOffset = new Vector3(0f, lift, 0f),
                WeaponOffset = new Vector3(0f, lift, 0f),
                Torso = torso,
                LeftLeg = Quaternion.identity,
                RightLeg = Quaternion.identity,
                FreeArm = Quaternion.Euler(IdleArmSway * breath, 0f, -_freeArmSide * ArmInward * 0.5f),
                HoldingArm = Quaternion.Inverse(torso) * _holdRotation,
            };
        }

        public Pose WalkPose(float phase)
        {
            float cycle = Mathf.Cos(phase * Mathf.PI * 2f);
            float leftLegAngle = -LegSwing * cycle;
            float drop = -_legLength * (1f - Mathf.Cos(leftLegAngle * Mathf.Deg2Rad));
            float freeLegAngle = _freeArmSide < 0f ? leftLegAngle : -leftLegAngle;
            float bob = HoldBob * Mathf.Sin(phase * Mathf.PI * 4f);
            Quaternion torso = Quaternion.Euler(TorsoLean, TorsoTwist * cycle, TorsoRoll * Mathf.Sin(phase * Mathf.PI * 2f));

            return new Pose
            {
                BodyOffset = new Vector3(0f, drop, 0f),
                TorsoOffset = Vector3.zero,
                WeaponOffset = new Vector3(0f, drop, 0f),
                Torso = torso,
                LeftLeg = Quaternion.Euler(leftLegAngle, 0f, 0f),
                RightLeg = Quaternion.Euler(-leftLegAngle, 0f, 0f),
                FreeArm = Quaternion.Euler(-freeLegAngle * ArmSwing / LegSwing, 0f, -_freeArmSide * ArmInward),
                HoldingArm = Quaternion.Inverse(torso) * _holdRotation * Quaternion.Euler(bob, 0f, 0f),
            };
        }

        private static string GetPath(Transform part, Transform root)
        {
            return $"{BodyPath}/{Appearance.BodyModelName}/{AnimationUtility.CalculateTransformPath(part, root)}";
        }

        private static Vector3 GetCharacterPosition(Transform part, Transform root)
        {
            Vector3 position = Vector3.zero;

            for (Transform current = part; current != root && current != null; current = current.parent)
            {
                position += current.localPosition;
            }

            return position;
        }

        private static Bounds GetBounds(Transform part)
        {
            MeshFilter meshFilter = part.GetComponent<MeshFilter>();
            return meshFilter != null && meshFilter.sharedMesh != null ? meshFilter.sharedMesh.bounds : new Bounds(Vector3.down * 0.4f, Vector3.one);
        }
    }
}
