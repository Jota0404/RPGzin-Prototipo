using UnityEngine;
namespace RPGzin.Online
{
    // Short synthetic cues; playback follows only host-confirmed visible effects.
    public sealed class DungeonAudio : MonoBehaviour
    {
        const string Key="RPGzin.Sound.Enabled";
        AudioSource source;
        AudioClip[] clips;
        public bool Enabled { get; private set; }
        void Awake()
        {
            Enabled=PlayerPrefs.GetInt(Key,1)!=0;
            if(Application.isBatchMode) return;
            source=gameObject.AddComponent<AudioSource>(); source.playOnAwake=false; source.volume=.14f;
            clips=new[]{Make("espada",440,190),Make("flecha",760,-380),Make("escudo",620,-110),Make("magia",280,620)};
        }
        static AudioClip Make(string name,float start,float sweep)
        {
            const int rate=22050, count=2646;
            var samples=new float[count]; float phase=0;
            for(int i=0;i<count;i++)
            {
                float t=i/(float)rate, fraction=i/(float)count;
                phase+=2*Mathf.PI*(start+sweep*fraction)/rate;
                samples[i]=Mathf.Sin(phase)*Mathf.Pow(1-fraction,2)*Mathf.Min(1,t*150);
            }
            var clip=AudioClip.Create("RPGzin "+name,count,1,rate,false); clip.SetData(samples,0); return clip;
        }
        public void SetEnabled(bool value) { if(Enabled==value) return; Enabled=value; PlayerPrefs.SetInt(Key,value?1:0); PlayerPrefs.Save(); }
        public void Play(string effect)
        {
            if(!Enabled || source==null || clips==null) return;
            int index=effect=="espada"?0:effect=="flecha"?1:effect=="escudo"?2:(effect=="magia" || effect=="fogo" || effect=="misseis" || effect=="cura")?3:-1;
            if(index>=0) source.PlayOneShot(clips[index]);
        }
        void OnDestroy() { if(clips!=null) foreach(var clip in clips) if(clip!=null) Destroy(clip); if(source!=null) Destroy(source); }
    }
}
