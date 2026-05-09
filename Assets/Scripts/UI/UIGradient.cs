using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[AddComponentMenu("UI/Effects/UI Gradient")]
public class UIGradient : BaseMeshEffect
{
    public Color topColor = new Color(0.18f, 0.06f, 0.40f, 1f);
    public Color middleColor = new Color(0.12f, 0.11f, 0.29f, 1f);
    public Color bottomColor = new Color(0.09f, 0.15f, 0.33f, 1f);

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive() || vh.currentVertCount == 0) return;

        List<UIVertex> verts = new List<UIVertex>();
        vh.GetUIVertexStream(verts);

        float minY = float.MaxValue;
        float maxY = float.MinValue;
        for (int i = 0; i < verts.Count; i++)
        {
            float y = verts[i].position.y;
            if (y < minY) minY = y;
            if (y > maxY) maxY = y;
        }

        float height = maxY - minY;
        if (height <= 0) return;

        for (int i = 0; i < verts.Count; i++)
        {
            UIVertex v = verts[i];
            float t = (v.position.y - minY) / height;
            Color c;
            if (t < 0.5f)
                c = Color.Lerp(bottomColor, middleColor, t * 2f);
            else
                c = Color.Lerp(middleColor, topColor, (t - 0.5f) * 2f);
            v.color = c;
            verts[i] = v;
        }

        vh.Clear();
        vh.AddUIVertexTriangleStream(verts);
    }
}