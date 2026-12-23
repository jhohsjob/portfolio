#if UNITY_EDITOR
using UnityEditor;
#endif
using System;
using UnityEngine;


public enum SkillAimMode
{
    Forward,   // 액터가 바라보는 방향 (용병 기본)
    Target,    // 목표(플레이어)를 향해
    Fixed,     // angleOffset 방향 고정 (0 = 오른쪽, 반시계 방향)
}

[CreateAssetMenu(menuName = "GameDefinition/SkillDefinition")]
public class SkillDefinition : ScriptableObject
{
    public int id;
#if UNITY_EDITOR
    public MonoScript behaviourScript;
#endif
    [HideInInspector]
    public string behaviourTypeName;

    public ProjectileDefinition[] projectileData;

    [Header("연사 횟수")]
    public int fireCount = 1;
    [Header("1회 발사 개수")]
    public int multiShotCount = 1;
    [Header("발사 각도")]
    public float spreadAngle = 0f;
    public float shotDelay;
    [Tooltip("한 번 사용을 시작한 뒤 다음 사용을 시작할 수 있을 때까지의 간격 (예고, 경직 시간 포함)")]
    public float reloadTime;

    [Header("예고 / 경직 (0이면 즉시 발동)")]
    public float windupTime = 0f;
    public float recoverTime = 0f;
    [Tooltip("예고 중 액터를 이 배율까지 키운다. 1이면 사용하지 않음")]
    public float windupScale = 1f;

    [Header("사용 조건")]
    [Tooltip("목표와의 거리가 이 값 이하일 때만 사용. 0이면 제한 없음")]
    public float range = 0f;
    [Tooltip("목표와의 거리가 이 값 이상일 때만 사용. 0이면 제한 없음 (너무 가까우면 쓰지 않을 때)")]
    public float minRange = 0f;

    [Header("조준")]
    public SkillAimMode aimMode = SkillAimMode.Forward;
    [Tooltip("Fixed일 때 시작 각도(도). 십자 = 0, 엑스 = 45")]
    public float angleOffset = 0f;

    [Header("범위 공격 (AreaSlamSkill)")]
    public float areaRadius = 2.5f;
    public float areaDamageMultiplier = 1f;

    [Header("돌진 (ChargeSkill)")]
    public float chargeSpeed = 6f;
    [Tooltip("돌진 시작 시점의 목표 위치를 지나쳐 더 가는 거리")]
    public float chargeOvershoot = 1f;

    public Sprite icon;

    private Type _cachedBehaviourType;

    public Type behaviourType
    {
        get
        {
            if (_cachedBehaviourType != null)
            {
                return _cachedBehaviourType;
            }

            if (string.IsNullOrEmpty(behaviourTypeName))
            {
                return null;
            }

            _cachedBehaviourType = Type.GetType(behaviourTypeName);
            if (_cachedBehaviourType == null)
            {
                Debug.LogError($"Cannot load type from behaviourTypeName: {behaviourTypeName}");
            }

            return _cachedBehaviourType;
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (behaviourScript != null)
        {
            var targetClass = behaviourScript.GetClass();

            // MonoScript.GetClass()는 MonoBehaviour/ScriptableObject가 아닌 일반 클래스에서는 null일 수 있다.
            // 스킬은 일반 클래스이므로 파일 이름(= 클래스 이름)으로 다시 찾는다.
            targetClass ??= Type.GetType($"{behaviourScript.name}, Assembly-CSharp");

            if (targetClass != null)
            {
                behaviourTypeName = targetClass.AssemblyQualifiedName;
            }
            else
            {
                Debug.LogWarning($"[{name}] Cannot find class type from the specified script file. (Please check if the class name matches the file name.)");
                behaviourTypeName = null;
            }
        }
        else
        {
            behaviourTypeName = null;
        }

        _cachedBehaviourType = null;
    }
#endif

    private string LocalKey(string prefix) => $"{prefix}_{id}";

    public string GetNameKey() => LocalKey("name");
    public string GetDescKey() => LocalKey("desc");
}
