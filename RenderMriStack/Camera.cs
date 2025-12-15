using OpenTK.Mathematics;
using System;

namespace RenderMriStack.Common
{
    public class Camera
    {
        // Camera uses a right-handed system where Z is pointing up,
        // X is pointing East and Y is pointing North

        private bool recalc = true;
        private Vector3 from = -Vector3.UnitY;
        private Vector3 at = Vector3.Zero;
        private Vector3 ver, hor, look;
        private Matrix4 viewMatrix;
        private Matrix4 projectionMatrix;
        private float fov = MathHelper.PiOver2;
        private float aspectRatio = 1f;

        public float AspectRatio { get { return aspectRatio; } set { aspectRatio = value; recalc = true; } }
        public Vector3 At { get { return at; } set { at = value; recalc = true; } }
        public Vector3 From { get { return from; } set { from = value; recalc = true; } }
        public float Fov
        {
            get => MathHelper.RadiansToDegrees(fov);
            set
            {
                var angle = MathHelper.Clamp(value, 1f, 90f);
                fov = MathHelper.DegreesToRadians(angle);
                recalc = true;
            }
        }

        public Matrix4 ViewMatrix
        {
            get
            {
                if (recalc) UpdateVectors();
                return viewMatrix;
            }
        }

        public Matrix4 ProjectionMatrix
        {
            get
            {
                if (recalc) UpdateVectors();
                return projectionMatrix;
            }
        }

        private void UpdateVectors()
        {
            // Calculate both the right and the up vector using cross product.
            // Note that we are calculating the right from the global up; this behaviour might
            // not be what you need for all cameras so keep this in mind if you do not want a FPS camera.
            look = (at - from).Normalized();
            hor = Vector3.Normalize(Vector3.Cross(look, Vector3.UnitZ));
            ver = Vector3.Normalize(Vector3.Cross(hor, look));
            viewMatrix = Matrix4.LookAt(from, at, ver);
            projectionMatrix = Matrix4.CreatePerspectiveFieldOfView(fov, aspectRatio, 0.01f, 100f);
            recalc = false;
        }
    }
}