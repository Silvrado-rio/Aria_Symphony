using UnityEngine;
using UnityEngine.UI;

namespace AriaSymphony
{
    public sealed class NoteControlIcon : MaskableGraphic
    {
        public int Kind { get; private set; }
        float flash;

        public void Configure(int type) { Kind = type; raycastTarget = false; SetVerticesDirty(); }
        public void Pulse() { flash = 1; SetVerticesDirty(); }
        public void Tick(float delta)
        {
            if (flash <= 0) return;
            flash = Mathf.Max(0, flash - delta * 5);
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect = rectTransform.rect;
            Vector2 center = rect.center;
            float size = Mathf.Min(rect.width, rect.height) * .47f;
            Color tint = Color.Lerp(NoteGlyph.Tint(Kind), AriaPalette.Ink, flash * .6f);
            if (Kind != 4)
            {
                int face = mesh.currentVertCount;
                var shade = new Color(.025f,.035f,.09f,.92f);
                mesh.AddVert(center,shade,Vector2.zero);
                for(int i=0;i<=48;i++)
                {
                    mesh.AddVert(center+(Vector2)NoteGlyph.OutlinePoint(Kind,i)*size*.92f,shade,Vector2.zero);
                    if(i>0)mesh.AddTriangle(face,face+i,face+i+1);
                }
                for (int i = 0; i < 48; i++)
                {
                    int first = mesh.currentVertCount;
                    Vector2 pa = (Vector2)NoteGlyph.OutlinePoint(Kind, i) * size * .92f;
                    Vector2 pb = (Vector2)NoteGlyph.OutlinePoint(Kind, i + 1) * size * .92f;
                    mesh.AddVert(center + pa, tint, Vector2.zero);
                    mesh.AddVert(center + pb, tint, Vector2.zero);
                    mesh.AddVert(center + pb * .88f, tint, Vector2.zero);
                    mesh.AddVert(center + pa * .88f, tint, Vector2.zero);
                    mesh.AddTriangle(first, first + 1, first + 2);
                    mesh.AddTriangle(first, first + 2, first + 3);
                }
            }
            var shape = NoteGlyph.Shapes[Kind];
            int offset = mesh.currentVertCount;
            float glyphSize = size * (Kind == 4 ? 1.42f : 1.18f);
            foreach (var vertex in shape.Vertices) mesh.AddVert(center + (Vector2)vertex * glyphSize, tint, Vector2.zero);
            for (int i = 0; i < shape.Triangles.Length; i += 3)
                mesh.AddTriangle(offset + shape.Triangles[i], offset + shape.Triangles[i + 1], offset + shape.Triangles[i + 2]);
        }
    }
}
