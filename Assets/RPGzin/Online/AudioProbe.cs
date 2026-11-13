using System;
using System.Collections;
using System.IO;
using UnityEngine;
namespace RPGzin.Online
{
    // Opt-in check of audio playback state; does not establish that speakers are audible.
    public sealed class AudioProbe : MonoBehaviour
    {
        string output;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            var args=Environment.GetCommandLineArgs(); int i=Array.IndexOf(args,"-rpgAudioProbe");
            if(i<0 || i+1>=args.Length) return;
            var p=new GameObject("RPGzin · teste de áudio").AddComponent<AudioProbe>(); p.output=args[i+1];
        }
        IEnumerator Start()
        {
            var sound=gameObject.AddComponent<DungeonAudio>(); bool old=sound.Enabled; sound.SetEnabled(true);
            bool passed=true; string result="";
            foreach(var effect in new[]{"espada","flecha","escudo","magia"})
            {
                sound.Play(effect); yield return null;
                bool playing=GetComponent<AudioSource>()!=null && GetComponent<AudioSource>().isPlaying;
                result+=effect+": "+(playing?"reprodução iniciada":"falhou")+"\n"; passed &= playing;
                yield return new WaitForSecondsRealtime(.2f);
            }
            sound.SetEnabled(old); File.WriteAllText(output,result); Application.Quit(passed?0:1);
        }
    }
}
