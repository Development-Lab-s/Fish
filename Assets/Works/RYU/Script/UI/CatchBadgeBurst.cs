using UnityEngine;
using UnityEngine.UI;

namespace Works.RYU.Script.UI
{
    public sealed class CatchBadgeBurst : Image
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect rect = GetPixelAdjustedRect();
            float radius = Mathf.Min(rect.width, rect.height) * .5f;
            const int vertices = 32;
            mesh.AddVert(rect.center, color, Vector2.zero);

            for (int i = 0; i < vertices; i++)
            {
                float angle = Mathf.PI * 2f * i / vertices;
                float pointRadius = i % 2 == 0 ? radius : radius * .79f;
                Vector2 offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * pointRadius;
                mesh.AddVert(rect.center + offset, color, Vector2.zero);
                mesh.AddTriangle(0, (i + 1) % vertices + 1, i + 1);
            }
        }
    }
}
