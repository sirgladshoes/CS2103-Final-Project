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
    [SerializeField] private CrossSceneReference<Transform> target;

    [SerializeField] private FollowFlags followFlags = FollowFlags.X | FollowFlags.Y;

    /// <summary>
    ///sets position to the target transform's position after it updates 
    /// </summary>
    private void LateUpdate()
    {
        Transform targetTransform = target.Value;

        if (targetTransform == null)
        {
            return;
        }
        Vector3 position = transform.position;
        
        if (followFlags.HasFlag(FollowFlags.X))
        {
            position.x = PixelSizeUtils.RoundToPixelSize(targetTransform.position.x);
        }
        if(followFlags.HasFlag(FollowFlags.Y))
        {
            position.y = PixelSizeUtils.RoundToPixelSize(targetTransform.position.y);
        }

        transform.position = position;
    }
}
