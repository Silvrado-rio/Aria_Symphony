using System.Collections.Generic;
using UnityEngine;

namespace AriaSymphony
{
    // The same filled vector silhouettes appear on incoming notes and control cards.
    public static class NoteGlyph
    {
        public sealed class Shape
        {
            public readonly Vector3[] Vertices;
            public readonly int[] Triangles;
            public Shape(Vector3[] vertices, int[] triangles) { Vertices = vertices; Triangles = triangles; }
        }

        public static readonly Shape[] Shapes = { Build(0), Build(1), Build(2), Build(3), Build(4) };
        public static Color Tint(int type) => type == 0 ? AriaPalette.NoteGreen : type == 1 ? AriaPalette.NoteBlue : AriaPalette.NoteYellow;

        public static Vector3 OutlinePoint(int type, int point, int count = 48)
        {
            if (type < 2)
            {
                float phase = (point % count) * 4f / count;
                int segment = (int)phase; float t = phase - segment, u = 1 - t;
                Vector2 a, b, c, d;
                if(segment==0){a=new Vector2(0,.78f);b=new Vector2(-.4f,.78f);c=new Vector2(-.88f,.62f);d=new Vector2(-.86f,.18f);}
                else if(segment==1){a=new Vector2(-.86f,.18f);b=new Vector2(-.83f,-.18f);c=new Vector2(-.4f,-.95f);d=new Vector2(0,-1.04f);}
                else if(segment==2){a=new Vector2(0,-1.04f);b=new Vector2(.4f,-.95f);c=new Vector2(.83f,-.18f);d=new Vector2(.86f,.18f);}
                else{a=new Vector2(.86f,.18f);b=new Vector2(.88f,.62f);c=new Vector2(.4f,.78f);d=new Vector2(0,.78f);}
                var p = u*u*u*a + 3*u*u*t*b + 3*u*t*t*c + t*t*t*d;
                if(type==1)p.y=-p.y;
                return p;
            }
            float angle = point * Mathf.PI * 2 / count;
            return new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0);
        }

        static Shape Build(int type)
        {
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            if (type == 0)
            {
                Head(vertices, triangles, new Vector2(-.14f, -.25f));
                Stroke(vertices, triangles, new Vector2(.02f, -.25f), new Vector2(.02f, .43f), .10f);
                Stroke(vertices, triangles, new Vector2(.02f, .43f), new Vector2(.34f, .23f), .12f);
                Stroke(vertices, triangles, new Vector2(.34f, .23f), new Vector2(.28f, .06f), .10f);
            }
            else if (type == 1)
            {
                Head(vertices, triangles, new Vector2(-.30f, -.29f));
                Head(vertices, triangles, new Vector2(.24f, -.12f));
                Stroke(vertices, triangles, new Vector2(-.14f, -.29f), new Vector2(-.14f, .30f), .10f);
                Stroke(vertices, triangles, new Vector2(.40f, -.12f), new Vector2(.40f, .47f), .10f);
                Stroke(vertices, triangles, new Vector2(-.14f, .30f), new Vector2(.40f, .47f), .14f);
            }
            else if (type == 2 || type == 3)
            {
                float direction = type == 2 ? -1 : 1;
                var tip = new Vector2(direction * .40f, 0);
                Stroke(vertices, triangles, new Vector2(-direction * .36f, 0), tip, .13f);
                Stroke(vertices, triangles, new Vector2(direction * .08f, .30f), tip, .13f);
                Stroke(vertices, triangles, new Vector2(direction * .08f, -.30f), tip, .13f);
            }
            else
            {
                for(int i=0;i<2;i++)
                {
                    float y=.05f+i*.30f;
                    Stroke(vertices,triangles,new Vector2(-.26f,y-.12f),new Vector2(0,y+.12f),.10f);
                    Stroke(vertices,triangles,new Vector2(0,y+.12f),new Vector2(.26f,y-.12f),.10f);
                }
                Stroke(vertices, triangles, new Vector2(-.44f,-.38f), new Vector2(.44f,-.38f), .08f);
                Stroke(vertices, triangles, new Vector2(-.44f,-.46f), new Vector2(-.44f,-.30f), .07f);
                Stroke(vertices, triangles, new Vector2(.44f,-.46f), new Vector2(.44f,-.30f), .07f);
            }
            return new Shape(vertices.ToArray(), triangles.ToArray());
        }

        static void Stroke(List<Vector3> vertices, List<int> triangles, Vector2 from, Vector2 to, float width)
        {
            Vector2 direction = (to - from).normalized;
            Vector2 normal = new Vector2(-direction.y, direction.x) * width * .5f;
            int first = vertices.Count;
            vertices.Add(from - normal); vertices.Add(from + normal);
            vertices.Add(to + normal); vertices.Add(to - normal);
            triangles.Add(first); triangles.Add(first + 1); triangles.Add(first + 2);
            triangles.Add(first); triangles.Add(first + 2); triangles.Add(first + 3);
        }

        static void Head(List<Vector3> vertices, List<int> triangles, Vector2 center)
        {
            int first = vertices.Count;
            vertices.Add(center);
            for (int i = 0; i < 16; i++)
            {
                float angle = i * Mathf.PI * 2 / 16;
                float x = Mathf.Cos(angle) * .19f, y = Mathf.Sin(angle) * .12f;
                vertices.Add(center + new Vector2(x, y + x * .28f));
            }
            for (int i = 0; i < 16; i++)
            {
                triangles.Add(first); triangles.Add(first + 1 + i); triangles.Add(first + 1 + (i + 1) % 16);
            }
        }
    }
}
