using UnityEngine;


// 목표를 받아 움직이는 이동 방식
public interface ITargetMove
{
    void Setup(Transform target, float stopDistance);
}
