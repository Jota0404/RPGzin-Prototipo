using UnityEngine;
namespace RPGzin.Online
{
    // Only renders positions and effects confirmed by the host.
    public static class DungeonEffects
    {
        static void Line(Vector2 from,Vector2 to,float width,Color color)
        {
            Matrix4x4 previous=GUI.matrix; Color old=GUI.color;
            Vector2 delta=to-from;
            GUI.matrix=previous*Matrix4x4.TRS(new Vector3(from.x,from.y,0),Quaternion.Euler(0,0,Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg),Vector3.one);
            GUI.color=color; GUI.DrawTexture(new Rect(0,-width/2,delta.magnitude,width),Texture2D.whiteTexture);
            GUI.color=old; GUI.matrix=previous;
        }
        public static void Draw(string effect,Vector2 from,Vector2 to,float progress)
        {
            progress=Mathf.Clamp01(progress); Vector2 direction=(to-from).normalized;
            if(direction.sqrMagnitude<.01f) direction=Vector2.right;
            Vector2 side=new Vector2(-direction.y,direction.x); Vector2 p=Vector2.Lerp(from,to,progress);
            Color white=new Color(.95f,.95f,.85f), gold=new Color(1,.78f,.25f), blue=new Color(.25f,.8f,1), fire=new Color(1,.35f,.08f);
            if(effect=="espada")
            {
                Vector2 center=Vector2.Lerp(from,to,.65f)+side*Mathf.Sin(progress*Mathf.PI)*12;
                Line(center-direction*17,center+direction*17,5,white); Line(center-direction*13-side*9,center-direction*13+side*9,4,gold);
                Line(center-direction*22,center-direction*13,4,new Color(.45f,.25f,.12f));
            }
            else if(effect=="flecha")
            {
                Line(p-direction*17,p+direction*14,3,gold); Line(p+direction*14,p+direction*6+side*6,3,white); Line(p+direction*14,p+direction*6-side*6,3,white);
                Line(p-direction*17,p-direction*10+side*6,2,white); Line(p-direction*17,p-direction*10-side*6,2,white);
            }
            else if(effect=="escudo")
            {
                Vector2 top=to+new Vector2(0,-20),left=to+new Vector2(-17,-13),right=to+new Vector2(17,-13),bottom=to+new Vector2(0,20);
                Line(top,left,4,blue); Line(top,right,4,blue); Line(left,bottom,4,blue); Line(right,bottom,4,blue);
                Line(to+new Vector2(-8,0),to+new Vector2(8,0),3,white); Line(to+new Vector2(0,-8),to+new Vector2(0,8),3,white);
            }
            else if(effect=="misseis")
            {
                for(int i=-1;i<=1;i++) { var q=p+side*i*8; Line(q-direction*12,q+direction*8,4,blue); Line(q-direction*7,q+direction*4,2,white); }
            }
            else if(effect=="cura")
            {
                Color green=new Color(.3f,1,.45f); float size=10+progress*12;
                Line(to-new Vector2(size,0),to+new Vector2(size,0),4,green); Line(to-new Vector2(0,size),to+new Vector2(0,size),4,green);
            }
            else if(effect=="magia" || effect=="fogo")
            {
                float size=progress>.7f?18+15*(progress-.7f)/.3f:10;
                Line(p-new Vector2(size,0),p+new Vector2(size,0),5,fire); Line(p-new Vector2(0,size),p+new Vector2(0,size),5,gold);
                Line(p-new Vector2(size*.7f,size*.7f),p+new Vector2(size*.7f,size*.7f),3,fire); Line(p+new Vector2(-size*.7f,size*.7f),p+new Vector2(size*.7f,-size*.7f),3,gold);
            }
        }
    }
}
