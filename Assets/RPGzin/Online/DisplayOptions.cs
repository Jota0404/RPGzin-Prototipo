using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPGzin.Online
{
    public static class ScreenLayout
    {
        public static float Scale => Mathf.Max(0.1f, Mathf.Min(Screen.width / 1080f, Screen.height / 720f));
        public static float Width => Screen.width / Scale;
        public static float Height => Screen.height / Scale;
    }

    public sealed class DisplayOptions : MonoBehaviour
    {
        const string Key = "RPGzin.Display.";
        readonly List<Vector2Int> sizes = new List<Vector2Int>();
        public string[] Labels { get; private set; }
        public int Selected;
        public bool Fullscreen;
        public bool Pending { get; private set; }
        public int Seconds => Mathf.Max(0, Mathf.CeilToInt(deadline - Time.realtimeSinceStartup));
        int oldWidth, oldHeight;
        FullScreenMode oldMode;
        float deadline;
        void Awake()
        {
            int maxW = Screen.currentResolution.width, maxH = Screen.currentResolution.height;
            void Add(int w,int h) { var size=new Vector2Int(w,h); if(w>=800 && h>=600 && w<=maxW && h<=maxH && !sizes.Contains(size)) sizes.Add(size); }
            Add(1024,768); Add(1280,720); Add(1280,800); Add(1600,900); Add(1920,1080); Add(1920,1200); Add(2560,1440); Add(3840,2160);
            foreach(var resolution in Screen.resolutions) Add(resolution.width,resolution.height);
            Add(maxW,maxH);
            if(sizes.Count==0) sizes.Add(new Vector2Int(Mathf.Max(800,Screen.width),Mathf.Max(600,Screen.height)));
            sizes.Sort((a,b)=>a.x==b.x?a.y.CompareTo(b.y):a.x.CompareTo(b.x));
            Labels=sizes.ConvertAll(s=>$"{s.x} × {s.y}").ToArray();
            int width=PlayerPrefs.GetInt(Key+"Width",maxW), height=PlayerPrefs.GetInt(Key+"Height",maxH);
            Selected=sizes.FindIndex(s=>s.x==width && s.y==height);
            if(Selected<0) Selected=sizes.Count-1;
            Fullscreen=PlayerPrefs.GetInt(Key+"Fullscreen",1)==1;
            if(!Application.isBatchMode && !Application.isEditor) Set(sizes[Selected],Fullscreen?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
        }
        public void Sync()
        {
            if(Pending) return;
            Fullscreen=Screen.fullScreen;
            int actual=sizes.FindIndex(s=>s.x==Screen.width && s.y==Screen.height);
            if(actual>=0) Selected=actual;
        }
        public void Apply()
        {
            if(Pending) return;
            oldWidth=Screen.width; oldHeight=Screen.height; oldMode=Screen.fullScreenMode;
            Pending=true; deadline=Time.realtimeSinceStartup+15;
            Set(sizes[Selected],Fullscreen?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
        }
        public void Confirm()
        {
            if(!Pending) return;
            Pending=false;
            PlayerPrefs.SetInt(Key+"Width",sizes[Selected].x); PlayerPrefs.SetInt(Key+"Height",sizes[Selected].y);
            PlayerPrefs.SetInt(Key+"Fullscreen",Fullscreen?1:0); PlayerPrefs.Save();
        }
        public void Revert()
        {
            if(!Pending) return;
            Pending=false; Set(new Vector2Int(oldWidth,oldHeight),oldMode); Fullscreen=oldMode!=FullScreenMode.Windowed;
            int index=sizes.FindIndex(s=>s.x==oldWidth && s.y==oldHeight); if(index>=0) Selected=index;
        }
        void Update() { if(Pending && Time.realtimeSinceStartup>=deadline) Revert(); }
        static void Set(Vector2Int size,FullScreenMode mode)
        {
            if(!Application.isEditor && !Application.isBatchMode) Screen.SetResolution(size.x,size.y,mode);
        }
    }
}
