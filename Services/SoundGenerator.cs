using System;
using System.IO;

namespace SurvivalArena.Services
{
    public static class SoundGenerator
    {
        private const int SAMPLE_RATE = 44100;
        private const short BITS_PER_SAMPLE = 16;
        private const short CHANNELS = 1;

        public static void GenerateAllSounds()
        {
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Sounds");
            Directory.CreateDirectory(dir);
            Gen(dir, "shoot.wav", GenShoot);
            Gen(dir, "hit.wav", GenHit);
            Gen(dir, "explosion.wav", GenExplosion);
            Gen(dir, "levelup.wav", GenLevelUp);
            Gen(dir, "click.wav", GenClick);
            Gen(dir, "dash.wav", GenDash);
            Gen(dir, "pickup.wav", GenPickup);
        }

        private static void Gen(string dir, string f, Func<short[]> g)
        {
            string p = Path.Combine(dir, f);
            if (File.Exists(p)) return;
            try { WriteWav(p, g()); } catch { }
        }

        private static short[] GenShoot()
        {
            int len = (int)(SAMPLE_RATE * 0.08); var s = new short[len];
            for (int i = 0; i < len; i++) { double t = (double)i/SAMPLE_RATE; double p = (double)i/len;
                s[i] = (short)(Math.Sin(2*Math.PI*(1200-800*p)*t)*(1-p)*0.6*short.MaxValue); } return s;
        }
        private static short[] GenHit()
        {
            int len = (int)(SAMPLE_RATE * 0.06); var s = new short[len]; var r = new Random(42);
            for (int i = 0; i < len; i++) { double t = (double)i/SAMPLE_RATE; double p = (double)i/len;
                s[i] = (short)(((r.NextDouble()*2-1)*0.3+Math.Sin(2*Math.PI*200*t)*0.4)*(1-p)*short.MaxValue); } return s;
        }
        private static short[] GenExplosion()
        {
            int len = (int)(SAMPLE_RATE * 0.3); var s = new short[len]; var r = new Random(123);
            for (int i = 0; i < len; i++) { double t = (double)i/SAMPLE_RATE; double p = (double)i/len;
                double n = (r.NextDouble()*2-1)*0.5; double b = Math.Sin(2*Math.PI*(60+40*(1-p))*t)*0.5;
                s[i] = (short)((n+b)*Math.Pow(1-p,1.5)*short.MaxValue); } return s;
        }
        private static short[] GenLevelUp()
        {
            int nl = (int)(SAMPLE_RATE * 0.12); double[] fr = {523.25,659.25,783.99,1046.50};
            var s = new short[nl * fr.Length];
            for (int n = 0; n < fr.Length; n++) for (int i = 0; i < nl; i++) {
                double t = (double)i/SAMPLE_RATE; double p = (double)i/nl;
                double e = p < 0.1 ? p*10 : (1-(p-0.1)/0.9);
                s[n*nl+i] = (short)((Math.Sin(2*Math.PI*fr[n]*t)*0.5+Math.Sin(2*Math.PI*fr[n]*2*t)*0.15)*e*short.MaxValue); }
            return s;
        }
        private static short[] GenClick()
        {
            int len = (int)(SAMPLE_RATE * 0.04); var s = new short[len];
            for (int i = 0; i < len; i++) { double t = (double)i/SAMPLE_RATE; double p = (double)i/len;
                s[i] = (short)(Math.Sin(2*Math.PI*800*t)*(1-p)*0.4*short.MaxValue); } return s;
        }
        private static short[] GenDash()
        {
            int len = (int)(SAMPLE_RATE * 0.15); var s = new short[len]; var r = new Random(77);
            for (int i = 0; i < len; i++) { double t = (double)i/SAMPLE_RATE; double p = (double)i/len;
                double e = p < 0.3 ? p/0.3 : (1-p)/0.7;
                s[i] = (short)((Math.Sin(2*Math.PI*(200+600*p)*t)*0.3+(r.NextDouble()*2-1)*0.2*(1-p))*e*short.MaxValue); } return s;
        }
        private static short[] GenPickup()
        {
            int len = (int)(SAMPLE_RATE * 0.08); var s = new short[len];
            for (int i = 0; i < len; i++) { double t = (double)i/SAMPLE_RATE; double p = (double)i/len;
                double f = 880+440*p; double a = (1-p*0.7)*0.4;
                s[i] = (short)((Math.Sin(2*Math.PI*f*t)*a+Math.Sin(2*Math.PI*f*1.5*t)*a*0.3)*short.MaxValue); } return s;
        }

        private static void WriteWav(string path, short[] samples)
        {
            int ds = samples.Length * 2;
            using var fs = new FileStream(path, FileMode.Create);
            using var w = new BinaryWriter(fs);
            w.Write(new char[]{'R','I','F','F'}); w.Write(36+ds); w.Write(new char[]{'W','A','V','E'});
            w.Write(new char[]{'f','m','t',' '}); w.Write(16); w.Write((short)1); w.Write(CHANNELS);
            w.Write(SAMPLE_RATE); w.Write(SAMPLE_RATE*CHANNELS*BITS_PER_SAMPLE/8);
            w.Write((short)(CHANNELS*BITS_PER_SAMPLE/8)); w.Write(BITS_PER_SAMPLE);
            w.Write(new char[]{'d','a','t','a'}); w.Write(ds);
            foreach (var s in samples) w.Write(s);
        }
    }
}
