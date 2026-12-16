using UnityEngine;

[RequireComponent(typeof(Camera))]
public class WideStereoRig : MonoBehaviour {
    public enum Proj { Cylindrical, Panini }
    public enum Out { SideBySide, TopBottom, LeftOnly, RightOnly, Anaglyph }

    [Header("Capture cameras")]
    public Camera captureCameraL;
    public Camera captureCameraR;          // if left empty, cloned from captureCameraL at startup

    [Header("Output")]
    public Shader shader;
    public UnityEngine.UI.RawImage display;
    public Proj projection = Proj.Panini;
    public Out output = Out.SideBySide;

    [Header("Projection")]
    [Range(60, 175)] public float horizontalFov = 140f;
    [Range(0, 2)] public float paniniD = 1f;
    public float displayAspect = 3f;

    [Header("Stereo")]
    public float ipd = 0.064f;             // world units (meters)
    public bool swapEyes = false;

    [Header("Quality")]
    public int cubeSize = 2048;

    RenderTexture cubeL, cubeR, outRT;
    Material mat;

    void OnEnable() {
        if (!captureCameraL) {
            Debug.LogError("WideStereoRig: assign captureCameraL.", this);
            enabled = false;
            return;
        }

        if (!captureCameraR) {
            var go = Instantiate(captureCameraL.gameObject, captureCameraL.transform.parent);
            go.name = "CaptureCamera_R";
            captureCameraR = go.GetComponent<Camera>();
        }

        captureCameraL.enabled = false;
        captureCameraR.enabled = false;

        mat = new Material(shader);
        cubeL = MakeCube();
        cubeR = MakeCube();
        EnsureOutput();
        PlaceEyeCameras();
    }

    void OnDisable() {
        if (cubeL) cubeL.Release();
        if (cubeR) cubeR.Release();
        if (outRT) outRT.Release();
        if (mat) Destroy(mat);
    }

    RenderTexture MakeCube() {
        var rt = new RenderTexture(cubeSize, cubeSize, 24, RenderTextureFormat.ARGB32) {
            dimension = UnityEngine.Rendering.TextureDimension.Cube,
            antiAliasing = 1
        };
        rt.Create();
        return rt;
    }

    void EnsureOutput() {
        if (outRT && outRT.width == Screen.width && outRT.height == Screen.height) return;
        if (outRT) outRT.Release();
        outRT = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32);
        outRT.Create();
        if (display) display.texture = outRT;
    }

    void PlaceEyeCameras() {
        // Both cameras share the rig's yaw; only a lateral offset along the rig's local X axis separates them.
        float half = ipd * 0.5f;
        Vector3 offL = new Vector3(half, 0f, 0f);
        Vector3 offR = new Vector3(-half, 0f, 0f);
        if (swapEyes) { var t = offL; offL = offR; offR = t; }

        // Keep the capture cameras' transforms relative to the rig pivot (this transform).
        SetEye(captureCameraL, offL);
        SetEye(captureCameraR, offR);
    }

    void SetEye(Camera cam, Vector3 localOffsetFromRig) {
        Transform t = cam.transform;
        t.position = transform.TransformPoint(localOffsetFromRig);
        t.rotation = transform.rotation;
    }

    void LateUpdate() {
        EnsureOutput();
        //PlaceEyeCameras();

        const int mask = 51;        //optimization: skip top and bottom
        //const int mask = 63;      //all faces of the cube
        if (output != Out.RightOnly) captureCameraL.RenderToCubemap(cubeL, mask);
        if (output != Out.LeftOnly) captureCameraR.RenderToCubemap(cubeR, mask);

        mat.SetTexture("_CubeL", cubeL);
        mat.SetTexture("_CubeR", cubeR);
        // Cubemap faces are world-aligned, so rotate output rays by the rig's orientation.
        mat.SetMatrix("_CamRot", Matrix4x4.Rotate(transform.rotation));
        mat.SetFloat("_HalfFov", horizontalFov * 0.5f * Mathf.Deg2Rad);
        mat.SetFloat("_Aspect", displayAspect);
        mat.SetFloat("_D", paniniD);
        mat.SetInt("_Proj", (int)projection);
        mat.SetInt("_Out", (int)output);

        Graphics.Blit(null, outRT, mat);
    }

    void OnDrawGizmosSelected() {
        Gizmos.color = Color.cyan;
        float half = ipd * 0.5f;
        Gizmos.DrawWireSphere(transform.TransformPoint(new Vector3(-half, 0, 0)), 0.02f);
        Gizmos.DrawWireSphere(transform.TransformPoint(new Vector3(half, 0, 0)), 0.02f);
    }
}