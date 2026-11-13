using System;
using UnityEngine;
namespace RPGzin.Online
{
    public sealed class EffectProbe : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { if(Array.IndexOf(Environment.GetCommandLineArgs(),"-rpgEffectProbe")>=0) new GameObject("RPGzin · efeitos de teste").AddComponent<EffectProbe>(); }
        void OnGUI()
        {
            GUI.depth=-100; var old=GUI.color; GUI.color=new Color(.06f,.07f,.09f); GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture); GUI.color=old;
            string[] names={"espada","flecha","escudo","magia"}; float scale=Mathf.Min(Screen.width/1000f,Screen.height/500f);
            var matrix=GUI.matrix; GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            var style=new GUIStyle(GUI.skin.label){fontSize=24,alignment=TextAnchor.MiddleCenter};
            for(int i=0;i<names.Length;i++) { float x=130+i*240; GUI.Label(new Rect(x-85,150,170,40),names[i],style); DungeonEffects.Draw(names[i],new Vector2(x-45,260),new Vector2(x+45,260),.65f); }
            GUI.matrix=matrix;
        }
    }
}
