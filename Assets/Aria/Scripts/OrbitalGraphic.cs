using UnityEngine;
using UnityEngine.UI;

namespace AriaSymphony
{
    // Bounded vector geometry for the orbital backdrop, record grooves and circular artwork.
    public sealed class OrbitalGraphic : MaskableGraphic
    {
        public enum Style { Backdrop, Record, Artwork, Information }
        public Style style;
        public Texture2D artwork;
        public override Texture mainTexture => artwork != null ? artwork : Texture2D.whiteTexture;

        public void SetArtwork(Texture2D value) { artwork=value; SetMaterialDirty(); SetVerticesDirty(); }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect r = rectTransform.rect;
            Vector2 c = r.center;
            float radius = Mathf.Min(r.width,r.height)*.49f;
            if(style==Style.Information)
            {
                Disc(mesh,c,radius,new Color(.035f,.027f,.09f,.92f),false);
                Ring(mesh,c,radius-1,1.5f,new Color(.80f,.74f,.90f));
                return;
            }
            if(style==Style.Artwork) { Disc(mesh,c,radius,Color.white,true,(float)artwork.height/artwork.width); return; }
            if(style==Style.Record)
            {
                Disc(mesh,c,radius,new Color(.015f,.012f,.04f),false);
                for(int i=0;i<14;i++) Ring(mesh,c,radius*(.31f+i*.046f),1,new Color(.22f,.16f,.34f,.72f));
                Ring(mesh,c,radius*.98f,8,new Color(.55f,.06f,.84f,.22f));
                Ring(mesh,c,radius*.96f,2,new Color(.90f,.40f,1));
                Ring(mesh,c,radius*.84f,3,new Color(.39f,.16f,.57f));
                Ring(mesh,c,radius*.63f,2,new Color(.75f,.55f,1));
                Ring(mesh,c,radius*.16f,2,new Color(.9f,.5f,1));
                for(int i=0;i<4;i++) Arc(mesh,c,radius*(i%2==0?1.01f:.90f),4,i*1.57f+.12f,.8f,new Color(.95f,.66f,1));
                return;
            }
            Quad(mesh,new Vector2(r.xMin,r.yMin),new Vector2(r.xMax,r.yMax),new Color(.32f,.19f,.48f),new Color(.025f,.035f,.105f));
            var random=new System.Random(1045);
            for(int i=0;i<240;i++)
            {
                var p=new Vector2(Mathf.Lerp(r.xMin,r.xMax,(float)random.NextDouble()),Mathf.Lerp(r.yMin,r.yMax,(float)random.NextDouble()));
                float s=i%9==0?1.7f:.7f;
                Quad(mesh,p-Vector2.one*s,p+Vector2.one*s,new Color(.68f,.72f,1,.2f+(i%5)*.11f),new Color(.68f,.72f,1,.2f+(i%5)*.11f));
            }
            // Large orbital sweep leaves the title and cards readable.
            Vector2 center = new Vector2(c.x,r.yMax+180);
            for(int j=0;j<24;j++)
            {
                float rad=r.width*(.49f+j*.004f);
                Color tint=new Color(.64f,.58f,1,j%5==0?.20f:.035f);
                for(int i=0;i<180;i++)
                {
                    float a=3.38f+i*.014f,b=a+.014f;
                    Vector2 pa=center+new Vector2(Mathf.Cos(a)*rad,Mathf.Sin(a)*rad*.63f);
                    Vector2 pb=center+new Vector2(Mathf.Cos(b)*rad,Mathf.Sin(b)*rad*.63f);
                    Stroke(mesh,pa,pb,j%5==0?3:1,tint);
                }
            }
        }
        static void Disc(VertexHelper m,Vector2 c,float rad,Color tint,bool uv,float imageAspect=1)
        {
            int first=m.currentVertCount;
            m.AddVert(c,tint,new Vector2(.5f,.5f));
            for(int i=0;i<=96;i++)
            {
                float a=i*Mathf.PI*2/96;
                var d=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                m.AddVert(c+d*rad,tint,uv?Vector2.one*.5f+new Vector2(d.x*Mathf.Min(1,imageAspect),d.y*Mathf.Min(1,1/imageAspect))*.5f:Vector2.zero);
                if(i>0)m.AddTriangle(first,first+i,first+i+1);
            }
        }
        static void Ring(VertexHelper m,Vector2 c,float rad,float width,Color tint) => Arc(m,c,rad,width,0,Mathf.PI*2,tint);
        static void Arc(VertexHelper m,Vector2 c,float rad,float width,float from,float span,Color tint)
        {
            int count=Mathf.Max(8,Mathf.CeilToInt(span*24));
            for(int i=0;i<count;i++)
            {
                float a=from+span*i/count,b=from+span*(i+1)/count;
                Stroke(m,c+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*rad,c+new Vector2(Mathf.Cos(b),Mathf.Sin(b))*rad,width,tint);
            }
        }
        static void Stroke(VertexHelper m,Vector2 a,Vector2 b,float width,Color tint)
        {
            Vector2 d=(b-a).normalized;Vector2 n=new Vector2(-d.y,d.x)*width*.5f;
            int k=m.currentVertCount;
            m.AddVert(a-n,tint,Vector2.zero);m.AddVert(a+n,tint,Vector2.zero);m.AddVert(b+n,tint,Vector2.zero);m.AddVert(b-n,tint,Vector2.zero);
            m.AddTriangle(k,k+1,k+2);m.AddTriangle(k,k+2,k+3);
        }
        static void Quad(VertexHelper m,Vector2 a,Vector2 b,Color lower,Color upper)
        {
            int k=m.currentVertCount;
            m.AddVert(a,lower,Vector2.zero);m.AddVert(new Vector2(a.x,b.y),upper,Vector2.zero);m.AddVert(b,upper,Vector2.zero);m.AddVert(new Vector2(b.x,a.y),lower,Vector2.zero);
            m.AddTriangle(k,k+1,k+2);m.AddTriangle(k,k+2,k+3);
        }
    }
}
