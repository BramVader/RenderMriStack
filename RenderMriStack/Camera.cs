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
        private float near = 0.01f;
        private float far = 100f;
        private Matrix4 viewMatrix;
        private Matrix4 projectionMatrix;
        private Matrix4 invViewMatrix;
        private Matrix4 invProjectionMatrix;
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

        public float Near
        {
            get => near;
            set
            {
                near = value;
                recalc = true;
            }
        }

        public float Far
        {
            get => far;
            set
            {
                far = value;
                recalc = true;
            }
        }

        public Vector3 Unproject(Vector2 position, float depth)
        {
            var mouse_pos_near_clip = new Vector4(position.X, position.Y, depth, 1);
            var M_cv = invProjectionMatrix;
            var M_vw = invViewMatrix;

            var mouse_pos_near_view = M_cv * mouse_pos_near_clip;

            mouse_pos_near_view = mouse_pos_near_view / mouse_pos_near_view.W;

            return (M_vw * mouse_pos_near_view).Xyz;
        }

        public Vector3 GetDirectionVector(Vector2 position)
        {
            var ray_clip = new Vector4(position.X, position.Y, -1f, 1.0f);
            var ray_eye = projectionMatrix.Inverted() * ray_clip;
            ray_eye.Z = -1.0f;
            ray_eye.W = 0.0f;
            var ray_world = (viewMatrix.Inverted() * ray_eye).Xyz;
            return ray_world.Normalized();
        }

        public Vector3 GetDirectionVector2(Vector2 position)
        {
            Vector3 look = (at - from).Normalized();
            var hor = Vector3.Cross(look, Vector3.UnitZ);
            var ver = Vector3.Cross(hor, look);
            hor *= (float)Math.Tan(fov / 2f) * aspectRatio;
            ver *= (float)Math.Tan(fov / 2f);
            return (look + hor * position.X + ver * position.Y).Normalized();
        }

        private void UpdateVectors()
        {
            viewMatrix = Matrix4.LookAt(from, at, Vector3.UnitZ);
            projectionMatrix = Matrix4.CreatePerspectiveFieldOfView(fov, aspectRatio, near, far);
            invViewMatrix = viewMatrix.Inverted();
            invProjectionMatrix = projectionMatrix.Inverted();
            recalc = false;
        }
    }
}