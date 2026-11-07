using Sirenix.OdinInspector;
using System;
using UnityEngine;

public class TransformFollower : MonoBehaviour
{
    [Flags]
    public enum FollowFlags
    {
        X = 1 << 0,
        Y = 1 << 1
    }


    [Required]
    [SerializeField] private Transform target;

    [SerializeField] private FollowFlags followFlags = FollowFlags.X | FollowFlags.Y;

    private void LateUpdate()
    {
        if(target == null)
            return;

        Vector3 position = transform.position;

        if(followFlags.HasFlag(FollowFlags.X))
            position.x = PixelSizeUtils.RoundToPixelSize(target.position.x);
        if(followFlags.HasFlag(FollowFlags.Y))
            position.y = PixelSizeUtils.RoundToPixelSize(target.position.y);

        transform.position = position;
    }
}
