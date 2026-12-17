using UnityEngine;
namespace Harbor {
    // Original short PCM loops synthesised once at startup. No assets or audio callbacks.
    public sealed class Soundscape {
        readonly AudioSource lake,rain,chime;
        readonly AudioClip breeze,shower,bell;
        public bool muted;
        const int Rate=22050;
        AudioSource Source(GameObject owner,AudioClip clip,bool loop){
            var a=owner.AddComponent<AudioSource>();
            a.clip=clip;a.loop=loop;a.playOnAwake=false;a.spatialBlend=0;
            if(loop){a.volume=0;a.Play();}
            return a;
        }
        AudioClip Make(string label,float[] samples){
            var clip=AudioClip.Create(label,samples.Length,1,Rate,false);
            clip.SetData(samples,0);return clip;
        }
        public Soundscape(GameObject owner){
            var rng=new System.Random(841);
            var air=new float[Rate*8];var drops=new float[Rate*4];var tone=new float[Rate];
            float low=0;
            for(int i=0;i<air.Length;i++){
                float t=i/(float)Rate;
                low=.95f*low+.05f*((float)rng.NextDouble()*2-1);
                air[i]=low*(.9f+.31f*Mathf.Sin(1.57f*t));
                if(i<drops.Length)drops[i]=low*.58f+((float)rng.NextDouble()-.5f)*.15f;
                if(i<tone.Length){
                    float a=Mathf.Max(0,t-.13f);
                    tone[i]=.31f*Mathf.Sin(2*Mathf.PI*523.25f*t)*Mathf.Exp(-6*t)+.21f*Mathf.Sin(2*Mathf.PI*784*a)*Mathf.Exp(-6*a);
                }
            }
            for(int j=0;j<4;j++)for(int i=0;i<Rate/6;i++){
                float t=i/(float)Rate;
                air[Rate+(j/2)*Rate*4+j*(Rate/4)+i]+=.048f*Mathf.Sin(Mathf.PI*6*t)*Mathf.Sin(2*Mathf.PI*t*(1670+j*120+900*t));
            }
            breeze=Make("Water and birds",air);shower=Make("Soft rain",drops);bell=Make("Two notes",tone);
            lake=Source(owner,breeze,true);rain=Source(owner,shower,true);chime=Source(owner,bell,false);
            muted=PlayerPrefs.GetInt("QuietLake",0)!=0;
        }
        public void Toggle(){muted=!muted;PlayerPrefs.SetInt("QuietLake",muted?1:0);if(muted)chime.Stop();}
        public void Ping(){if(!muted)chime.PlayOneShot(bell,.35f);}
        public void Mix(bool wet,bool indoors){
            float v=muted?0:indoors?.035f:.23f;
            lake.volume=Mathf.MoveTowards(lake.volume,wet?v*.25f:v,Time.deltaTime);
            rain.volume=Mathf.MoveTowards(rain.volume,wet?v:0,Time.deltaTime);
        }
        public void Dispose(){Object.Destroy(breeze);Object.Destroy(shower);Object.Destroy(bell);}
    }
}
