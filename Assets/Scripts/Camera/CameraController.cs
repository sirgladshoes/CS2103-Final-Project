using Unity.Cinemachine;
using UnityEngine;

[ExecuteAlways]
[SaveDuringPlay]
public class CameraController : CinemachineExtension
{
    [SerializeField] private float minHeightPixels = 0.0f;

    private void Reset()
    {
        minHeightPixels = 0.0f;
    }

    protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
    {
        if (stage == CinemachineCore.Stage.Body)
        {
            state.RawPosition.x = 0.0f;
            state.RawPosition.y = Mathf.Max(state.RawPosition.y, minHeightPixels * PixelSizeUtils.PixelSize);
        }
    }
}
