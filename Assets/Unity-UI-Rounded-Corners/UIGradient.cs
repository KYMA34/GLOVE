using UnityEngine;
using UnityEngine.UI;

[AddComponentMenu("UI/Effects/Gradient")]
public class UIGradient : BaseMeshEffect
{
    public Color topColor = Color.cyan;
    public Color bottomColor = Color.blue;

    public override void ModifyMesh(VertexHelper helper)
    {
        if (!IsActive() || helper.currentVertCount == 0) return;

        var vertices = new System.Collections.Generic.List<UIVertex>();
        helper.GetUIVertexStream(vertices);

        float bottomY = vertices[0].position.y;
        float topY = vertices[0].position.y;

        for (int i = 1; i < vertices.Count; i++)
        {
            float y = vertices[i].position.y;
            if (y > topY) topY = y;
            else if (y < bottomY) bottomY = y;
        }

        float uiHeight = topY - bottomY;

        for (int i = 0; i < vertices.Count; i++)
        {
            UIVertex v = vertices[i];
            v.color = Color.Lerp(bottomColor, topColor, (v.position.y - bottomY) / uiHeight);
            vertices[i] = v;
        }

        helper.Clear();
        helper.AddUIVertexTriangleStream(vertices);
    }
}