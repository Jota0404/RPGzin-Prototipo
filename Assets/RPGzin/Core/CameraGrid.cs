using System;
namespace RPGzin.Core
{
    // Rotação da projeção, sem alterar posições ou regras do host.
    public static class CameraGrid
    {
        public static void Rotate(float x,float y,float radians,out float vx,out float vy)
        {
            float c=(float)Math.Cos(radians), s=(float)Math.Sin(radians);
            vx=c*x-s*y; vy=s*x+c*y;
        }
        public static void Unrotate(float x,float y,float radians,out float gx,out float gy) => Rotate(x,y,-radians,out gx,out gy);
    }
}
