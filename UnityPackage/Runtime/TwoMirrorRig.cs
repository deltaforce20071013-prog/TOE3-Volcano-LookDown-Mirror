using UnityEngine;

namespace Toe3.VolcanoMirrors
{
    /// <summary>
    /// Unity package component for two independent downward-facing mirror cameras.
    /// Requires an authorized game integration route and the actual Volcano prefab.
    /// This component alone is NOT a loadable TOE3 mod.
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

        [Header("Mobile performance")]
        [Tooltip("Render mirror cameras once every N frames. 1 = every frame, 2 = half rate, 3 = one in three frames.")]
        [Range(1, 3)] public int renderEveryNFrames = 2;
        [Tooltip("Layers containing mirror display surfaces. Excluded from both mirror cameras to prevent recursive rendering.")]
        public LayerMask mirrorSurfaceLayers;

        [Header("Front-facing downward mirror")]
        public Mirror frontDown = new Mirror
        {
            label = "Front Down",
            localPosition = new Vector3(0f, 2.95f, -1.9f),
            localEuler = new Vector3(62f, 0f, 0f),
            fieldOfView = 68f
        };

        [Header("Right-side downward mirror")]
        public Mirror rightDown = new Mirror
        {
            label = "Right Down",
            localPosition = new Vector3(1.22f, 2.92f, -1.25f),
            localEuler = new Vector3(58f, 18f, 0f),
            fieldOfView = 62f
        };

        private static readonly int MainTex = Shader.PropertyToID("_MainTex");
        private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
        private bool initialized;

        private void Awake()
        {
            bool frontOk = Initialize(frontDown);
            bool rightOk = Initialize(rightDown);
            initialized = frontOk || rightOk;

            if (!frontOk)
                Debug.LogWarning(
                    "TwoMirrorRig: Front Down is unavailable. Right Down can still run.",
                    this);

            if (!rightOk)
                Debug.LogWarning(
                    "TwoMirrorRig: Right Down is unavailable. Front Down can still run.",
                    this);

            if (!initialized)
            {
                Debug.LogError(
                    "TwoMirrorRig: no mirror is configured. Assign at least one Camera and Renderer.",
                    this);
                enabled = false;
            }
        }

        private bool Initialize(Mirror mirror)
        {
            if (mirror == null || mirror.camera == null || mirror.surface == null)
                return false;

            mirror.textureWidth = Mathf.Max(128, mirror.textureWidth);
            mirror.textureHeight = Mathf.Max(128, mirror.textureHeight);
            mirror.nearClip = Mathf.Max(0.01f, mirror.nearClip);
            mirror.farClip = Mathf.Max(mirror.nearClip + 0.1f, mirror.farClip);

            mirror.block = new MaterialPropertyBlock();
            mirror.texture = new RenderTexture(
                mirror.textureWidth, mirror.textureHeight, 16,
                RenderTextureFormat.ARGB32)
            {
                name = "TOE3_" + mirror.label.Replace(" ", "_") + "_RT",
                useMipMap = false,
                autoGenerateMips = false
            };

            if (!mirror.texture.Create())
            {
                Release(mirror);
                return false;
            }

            mirror.camera.targetTexture = mirror.texture;
            // Cameras are enabled selectively in LateUpdate to reduce mobile GPU load.
            mirror.camera.enabled = false;
            mirror.camera.fieldOfView = mirror.fieldOfView;
            mirror.camera.nearClipPlane = mirror.nearClip;
            mirror.camera.farClipPlane = mirror.farClip;
            mirror.camera.allowHDR = false;
            mirror.camera.allowMSAA = false;
            mirror.camera.depthTextureMode = DepthTextureMode.None;
            mirror.camera.cullingMask &= ~mirrorSurfaceLayers.value;

            mirror.surface.GetPropertyBlock(mirror.block);
            mirror.block.SetTexture(MainTex, mirror.texture);
            mirror.block.SetTexture(BaseMap, mirror.texture);
            mirror.surface.SetPropertyBlock(mirror.block);
            return true;
        }

        private void LateUpdate()
        {
            if (!initialized) return;
            UpdatePose(frontDown);
            UpdatePose(rightDown);
            bool renderThisFrame = Time.frameCount % Mathf.Clamp(renderEveryNFrames, 1, 3) == 0;
            SetCameraRenderState(frontDown, renderThisFrame);
            SetCameraRenderState(rightDown, renderThisFrame);
        }

        private void SetCameraRenderState(Mirror mirror, bool shouldRender)
        {
            if (mirror != null && mirror.camera != null)
                mirror.camera.enabled = shouldRender;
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
            if (mirror.camera != null)
            {
                mirror.camera.enabled = false;
                if (mirror.camera.targetTexture == mirror.texture)
                    mirror.camera.targetTexture = null;
            }

            if (mirror.surface != null && mirror.block != null)
            {
                mirror.surface.GetPropertyBlock(mirror.block);
                mirror.block.SetTexture(MainTex, null);
                mirror.block.SetTexture(BaseMap, null);
                mirror.surface.SetPropertyBlock(mirror.block);
            }

            if (mirror.texture != null)
            {
                mirror.texture.Release();
                Destroy(mirror.texture);
                mirror.texture = null;
            }
        }
    }
}
