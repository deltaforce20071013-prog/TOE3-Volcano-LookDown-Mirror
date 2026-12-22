using UnityEngine;

/// <summary>
/// Two-camera Unity prototype for the Volcano blind-spot mirror concept.
/// NOT a drop-in TOE3 mod. Requires an authorized integration path,
/// the actual vehicle prefab, two mirror renderers, and two camera objects.
/// </summary>
[DisallowMultipleComponent]
public sealed class TwoMirrorRig : MonoBehaviour
{
    [System.Serializable]
    public sealed class Mirror
    {
        public string label = "Mirror";
        public Camera camera;
        public Renderer surface;
        [Min(128)] public int textureWidth = 512;
        [Min(128)] public int textureHeight = 512;
        [Range(20f, 100f)] public float fieldOfView = 62f;
        public Vector3 localPosition;
        public Vector3 localEuler;
        [Min(0.01f)] public float nearClip = 0.05f;
        [Min(1f)] public float farClip = 24f;

        [HideInInspector] public RenderTexture texture;
        [HideInInspector] public MaterialPropertyBlock block;
    }

    [Header("Independent mirror cameras")]
    public Mirror frontDown = new Mirror
    {
        label = "Front Down",
        localPosition = new Vector3(0f, 2.95f, -1.9f),
        localEuler = new Vector3(62f, 0f, 0f),
        fieldOfView = 68f
    };

    public Mirror rightDown = new Mirror
    {
        label = "Right Down",
        localPosition = new Vector3(1.22f, 2.92f, -1.25f),
        localEuler = new Vector3(58f, 18f, 0f),
        fieldOfView = 62f
    };

    private static readonly int MainTex = Shader.PropertyToID("_MainTex");
    private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");

    private void Awake()
    {
        if (!Initialize(frontDown) || !Initialize(rightDown))
        {
            Debug.LogError("TwoMirrorRig: assign both cameras and both mirror surfaces.", this);
            enabled = false;
        }
    }

    private bool Initialize(Mirror mirror)
    {
        if (mirror == null || mirror.camera == null || mirror.surface == null)
            return false;

        mirror.block = new MaterialPropertyBlock();
        mirror.texture = new RenderTexture(
            mirror.textureWidth, mirror.textureHeight, 16, RenderTextureFormat.ARGB32)
        {
            name = "TOE3_" + mirror.label.Replace(" ", "_") + "_RT",
            useMipMap = false,
            autoGenerateMips = false
        };
        mirror.texture.Create();

        mirror.camera.targetTexture = mirror.texture;
        mirror.camera.enabled = true;
        mirror.camera.fieldOfView = mirror.fieldOfView;
        mirror.camera.nearClipPlane = mirror.nearClip;
        mirror.camera.farClipPlane = mirror.farClip;
        mirror.camera.allowHDR = false;
        mirror.camera.allowMSAA = false;
        mirror.camera.depthTextureMode = DepthTextureMode.None;

        mirror.surface.GetPropertyBlock(mirror.block);
        mirror.block.SetTexture(MainTex, mirror.texture);
        mirror.block.SetTexture(BaseMap, mirror.texture);
        mirror.surface.SetPropertyBlock(mirror.block);
        return true;
    }

    private void LateUpdate()
    {
        UpdatePose(frontDown);
        UpdatePose(rightDown);
    }

    private void UpdatePose(Mirror mirror)
    {
        if (mirror == null || mirror.camera == null) return;
        mirror.camera.transform.SetPositionAndRotation(
            transform.TransformPoint(mirror.localPosition),
            transform.rotation * Quaternion.Euler(mirror.localEuler));
    }

    private void OnDestroy()
    {
        Release(frontDown);
        Release(rightDown);
    }

    private void Release(Mirror mirror)
    {
        if (mirror == null) return;
        if (mirror.camera != null && mirror.camera.targetTexture == mirror.texture)
            mirror.camera.targetTexture = null;
        if (mirror.texture == null) return;
        mirror.texture.Release();
        Destroy(mirror.texture);
        mirror.texture = null;
    }
}
