using Unity.Cinemachine;
using UnityEngine;

[ExecuteAlways]
[SaveDuringPlay]
public class CameraController : CinemachineExtension
{
    [SerializeField] private CrossSceneReference<Transform> target;
    [SerializeField] private float minHeightPixels = 0.0f;

    private void Reset()
    {
        minHeightPixels = 0.0f;
    }

    protected override void OnEnable()
    {
        ComponentOwner.Follow = target.Value;
    }

    protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
    {
        if (stage == CinemachineCore.Stage.Body)
        {
            state.RawPosition.x = 0.0f;
            state.RawPosition.y = Mathf.Max(state.RawPosition.y, minHeightPixels * PixelSizeUtils.PixelSize);
        }
    }

    public override void PrePipelineMutateCameraStateCallback(CinemachineVirtualCameraBase vcam, ref CameraState curState, float deltaTime)
    {
        vcam.Follow = target.Value;
    }
}
