using UnityEngine;

namespace Shaders
{
    [ExecuteAlways] // Run in editor too
    [RequireComponent(typeof(MeshFilter), typeof(Renderer))]
    public class SetShaderValues : MonoBehaviour
    {
        private Renderer rend;
        private MaterialPropertyBlock mpb;

        private void Awake()
        {
            rend = GetComponent<Renderer>();
            mpb = new MaterialPropertyBlock();
        }

        private void Start()
        {
            UpdateShaderValues();
        }

#if UNITY_EDITOR
        // Called when script is loaded or a value is changed in the inspector
        private void OnValidate()
        {
            if (!Application.isPlaying) // only update in editor mode
            {
                rend = GetComponent<Renderer>();
                if (rend != null)
                {
                    if (mpb == null) mpb = new MaterialPropertyBlock();
                    UpdateShaderValues();
                }
            }
        }
#endif

        private void UpdateShaderValues()
        {
            Mesh mesh = GetComponent<MeshFilter>()?.sharedMesh;
            if (mesh == null || rend == null) return;

            var vertices = mesh.vertices;

            float topY = float.MinValue;
            float bottomY = float.MaxValue;
            float radius = 0f;

            foreach (var v in vertices)
            {
                // Local Y min/max
                if (v.y > topY) topY = v.y;
                if (v.y < bottomY) bottomY = v.y;

                // Horizontal radius (in local XZ plane)
                float dist = new Vector2(v.x, v.z).magnitude;
                if (dist > radius) radius = dist;
            }

            // Push values to shader via property block
            rend.GetPropertyBlock(mpb);
            mpb.SetFloat("_MaxY", topY);
            mpb.SetFloat("_MinY", bottomY);
            mpb.SetFloat("_EdgeRadius", radius);
            rend.SetPropertyBlock(mpb);
        }
    }
}