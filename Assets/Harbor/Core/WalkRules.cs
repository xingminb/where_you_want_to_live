using System;
namespace Harbor
{
    // A caller supplies intent and elapsed time, never a client-selected destination.
    public static class WalkRules
    {
        public const float WalkSpeed=2.1f, RunSpeed=4.8f;
        public static void Destination(float x, float z, float dx, float dz, float speed, float seconds,
            out float tx, out float tz)
        {
            double length=Math.Sqrt((double)dx*dx+(double)dz*dz);
            if (double.IsNaN(length) || double.IsInfinity(length) || float.IsNaN(speed) || float.IsNaN(seconds))
                throw new ArgumentException("Invalid movement");
            float distance=Math.Min(.1f,Math.Max(0,seconds))*Math.Min(RunSpeed,Math.Max(0,speed));
            float ratio=(float)(distance/Math.Max(1,length));
            tx=Math.Max(-18.9f,Math.Min(18.9f,x+dx*ratio));
            tz=Math.Max(-9.9f,Math.Min(8.9f,z+dz*ratio));
        }
    }
}
