using UnityEngine;
using UnityEngine.UI;

namespace AriaSymphony
{
    // Edge-only feedback keeps the note corridor and the judgement line unobstructed.
    public sealed class FlightScreenEffects : MaskableGraphic
    {
        float boost;
        float miss;
        float clock;

        public void Render(float delta, bool boosted)
        {
            float previous = boost;
            float previousMiss = miss;
            boost = Mathf.MoveTowards(boost, boosted ? 1 : 0, delta * 2.5f);
            miss = Mathf.Max(0, miss - delta * 2.8f);
            clock += delta;
            if (boost > 0 || previous != boost || previousMiss != miss) SetVerticesDirty();
        }

        public void Miss() { miss = .65f; SetVerticesDirty(); }
        public void ResetEffect() { boost = miss = clock = 0; SetVerticesDirty(); }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect = rectTransform.rect;
            Color edge = Color.Lerp(AriaPalette.Cyan, AriaPalette.Rose, Mathf.Clamp01(miss * 2));
            float alpha = .08f + boost * .10f + miss * .16f;
            float width = rect.width * .10f;
            Quad(mesh, new Vector2(rect.xMin, rect.yMin), new Vector2(rect.xMin + width, rect.yMin),
                new Vector2(rect.xMin + width, rect.yMax), new Vector2(rect.xMin, rect.yMax), edge, alpha, 0, 0, alpha);
            Quad(mesh, new Vector2(rect.xMax - width, rect.yMin), new Vector2(rect.xMax, rect.yMin),
                new Vector2(rect.xMax, rect.yMax), new Vector2(rect.xMax - width, rect.yMax), edge, 0, alpha, alpha, 0);
            if (boost <= 0) return;
            Vector2 center = rect.center + new Vector2(0, -rect.height * .04f);
            for (int i = 0; i < 26; i++)
            {
                float angle = (i * 137.508f) * Mathf.Deg2Rad;
                Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                float phase = Mathf.Repeat(clock * (.45f + i % 4 * .10f) + i * .37f, 1);
                float distance = Mathf.Lerp(.70f, 1.3f, phase);
                Vector2 size = new Vector2(rect.width * .59f, rect.height * .72f);
                Vector2 end = center + Vector2.Scale(direction * distance, size);
                Vector2 start = center + Vector2.Scale(direction * (distance - .11f - i % 3 * .025f), size);
                Vector2 normal = new Vector2(-direction.y, direction.x) * (i % 3 == 0 ? 1.2f : .6f);
                float opacity = Mathf.Sin(phase * Mathf.PI) * boost * .3f;
                Quad(mesh, start - normal, start + normal, end + normal, end - normal,
                    i % 3 == 0 ? AriaPalette.Violet : AriaPalette.Cyan, 0, 0, opacity, opacity);
            }
        }

        static void Quad(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Vector2 d,
            Color color, float aa, float ab, float ac, float ad)
        {
            int first = mesh.currentVertCount;
            mesh.AddVert(a, AriaPalette.Alpha(color, aa), Vector2.zero);
            mesh.AddVert(b, AriaPalette.Alpha(color, ab), Vector2.zero);
            mesh.AddVert(c, AriaPalette.Alpha(color, ac), Vector2.zero);
            mesh.AddVert(d, AriaPalette.Alpha(color, ad), Vector2.zero);
            mesh.AddTriangle(first, first + 1, first + 2);
            mesh.AddTriangle(first, first + 2, first + 3);
        }
    }
}
