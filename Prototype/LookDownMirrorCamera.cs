using UnityEngine;

/// <summary>
/// Unity-side proof of concept for a downward-facing right blind-spot mirror.
/// NOT a drop-in Truckers of Europe 3 mod.
/// Requires a Unity scene with a mirror Renderer and a supported way to
/// attach this component to the vehicle.
/// </summary>
[DisallowMultipleComponent]
public sealed class LookDownMirrorCamera : MonoBehaviour
{
    [Header("Scene references")]
    [SerializeField] private Camera mirrorCamera;
    [SerializeField] private Renderer mirrorSurface;

    [Header("Camera output")]
    [SerializeField, Min(128)] private int textureWidth = 512;
    [SerializeField, Min(128)] private int textureHeight = 512;
    [SerializeField, Range(20f, 100f)] private float fieldOfView = 58f;
    [SerializeField, Min(0.01f)] private float nearClip = 0.05f;
    [SerializeField, Min(1f)] private float farClip = 35f;

    [Header("Mount calibration")]
    [Tooltip("Position relative to this vehicle/cab transform.")]
    [SerializeField] private Vector3 localCameraPosition =
        new Vector3(0.95f, 2.35f, 1.15f);

    [Tooltip("Local Euler angles. Tune to look down and slightly outward.")]
    [SerializeField] private Vector3 localCameraEuler =
        new Vector3(58f, 18f, 0f);

    private RenderTexture mirrorTexture;
    private MaterialPropertyBlock propertyBlock;
    private static readonly int MainTex = Shader.PropertyToID("_MainTex");
    private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");

    private void Awake()
    {
        if (mirrorCamera == null || mirrorSurface == null)
        {
            Debug.LogError(
                "LookDownMirrorCamera: assign Mirror Camera and Mirror Surface.",
                this);
            enabled = false;
            return;
        }

        propertyBlock = new MaterialPropertyBlock();
        CreateTexture();
        ConfigureCamera();
        ApplyTextureToSurface();
    }

    private void LateUpdate()
    {
        if (mirrorCamera == null) return;

        mirrorCamera.transform.SetPositionAndRotation(
            transform.TransformPoint(localCameraPosition),
            transform.rotation * Quaternion.Euler(localCameraEuler));
    }

    private void CreateTexture()
    {
        if (mirrorTexture != null)
        {
            mirrorTexture.Release();
            Destroy(mirrorTexture);
        }

        mirrorTexture = new RenderTexture(
            textureWidth, textureHeight, 16, RenderTextureFormat.ARGB32)
        {
            name = "TOE3_LookDownMirror_RT",
            useMipMap = false,
            autoGenerateMips = false
        };

        mirrorTexture.Create();
        mirrorCamera.targetTexture = mirrorTexture;
    }

    private void ConfigureCamera()
    {
        mirrorCamera.enabled = true;
        mirrorCamera.fieldOfView = fieldOfView;
        mirrorCamera.nearClipPlane = nearClip;
        mirrorCamera.farClipPlane = farClip;
        mirrorCamera.allowHDR = false;
        mirrorCamera.allowMSAA = false;
        mirrorCamera.depthTextureMode = DepthTextureMode.None;
    }

    private void ApplyTextureToSurface()
    {
        mirrorSurface.GetPropertyBlock(propertyBlock);
        propertyBlock.SetTexture(MainTex, mirrorTexture);
        propertyBlock.SetTexture(BaseMap, mirrorTexture);
        mirrorSurface.SetPropertyBlock(propertyBlock);
    }

    private void OnDestroy()
    {
        if (mirrorCamera != null && mirrorCamera.targetTexture == mirrorTexture)
            mirrorCamera.targetTexture = null;

        if (mirrorTexture != null)
        {
            mirrorTexture.Release();
            Destroy(mirrorTexture);
            mirrorTexture = null;
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        textureWidth = Mathf.Max(128, textureWidth);
        textureHeight = Mathf.Max(128, textureHeight);
        nearClip = Mathf.Max(0.01f, nearClip);
        farClip = Mathf.Max(nearClip + 0.1f, farClip);
    }
#endif
}
