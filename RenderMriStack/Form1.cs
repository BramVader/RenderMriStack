using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using RenderMriStack.Common;
using System.Drawing.Imaging;

namespace RenderMriStack
{
    public partial class Form1 : Form
    {
        private readonly float[] _vertices =
        [
            -0.5f, -0.5f, -0.5f,    // 0               . 3 .
            -0.5f, -0.5f,  0.5f,    // 1           1 '   :   ` 7 
            -0.5f,  0.5f, -0.5f,    // 2           | ` . 5 . ' |
            -0.5f,  0.5f,  0.5f,    // 3           |     |     |
             0.5f, -0.5f, -0.5f,    // 4           0 .   |     6
             0.5f, -0.5f,  0.5f,    // 5               ` 4 . '
             0.5f,  0.5f, -0.5f,    // 6
             0.5f,  0.5f,  0.5f     // 7
        ];

        private readonly uint[] _indices =
        [
            6, 4, 0,
            0, 2, 6,

            1, 5, 7,
            7, 3, 1,

            3, 2, 0,
            0, 1, 3,

            4, 6, 7,
            7, 5, 4,

            0, 4, 5,
            5, 1, 0,

            7, 6, 2,
            2, 3, 7
        ];

        private readonly Vector3 _lightPos = new Vector3(1.2f, 1.0f, 2.0f);
        private Vector3 physicalCubeSize = new Vector3(1f, 1f, 1f);  // in mm

        private int _vertexBufferObject;
        private int _vertexArrayObject;
        private int _elementBufferObject;
        private Shader modelShader;
        private Camera camera;
        private Texture texture;
        private Point lastPos;

        private float angX, angY, mouseDist = 10f;

        private readonly Bitmap bitmap;
        private readonly List<Point[]> contours;
        private readonly int scale = 4;

        public Form1()
        {
            this.bitmap = (Bitmap)Bitmap.FromFile(@"..\..\..\Examples\MR CWK\MR_T2_3D_tra_drive_076.jpg");
            InitializeComponent();
            //this.contours = FindContours();
            pictureBox1.Paint += PictureBoxPaint;
            pictureBox1.Width = this.bitmap.Width * scale;
            pictureBox1.Height = this.bitmap.Height * scale;

            glControl1.Load += GlControl1_Load;
            glControl1.Resize += GlControl1_Resize;
            glControl1.Paint += GlControl1_Paint;
            glControl1.MouseClick += GlControl1_MouseClick;
            glControl1.MouseMove += GlControl1_MouseMove;
            glControl1.MouseWheel += GlControl1_MouseWheel;

            densityCenterTrackbar.Scroll += DensityTrackbar_Scroll;
            densityWidthTrackbar.Scroll += DensityWidthTrackbar_Scroll;
        }

        private void DensityWidthTrackbar_Scroll(object? sender, EventArgs e)
        {
            glControl1.Invalidate();
        }

        private void DensityTrackbar_Scroll(object? sender, EventArgs e)
        {
            glControl1.Invalidate();
        }

        private void GlControl1_Load(object? sender, EventArgs e)
        {
            GL.ClearColor(0.2f, 0.3f, 0.3f, 1.0f);
            GL.Enable(EnableCap.Blend);
            GL.Enable(EnableCap.CullFace);
            GL.Enable(EnableCap.DepthTest);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

            modelShader = new Shader("Shaders/model.vert", "Shaders/model.frag");
            modelShader.Use();

            _vertexArrayObject = GL.GenVertexArray();
            GL.BindVertexArray(_vertexArrayObject);

            _vertexBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObject);
            GL.BufferData(BufferTarget.ArrayBuffer, _vertices.Length * sizeof(float), _vertices, BufferUsageHint.StaticDraw);

            _elementBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, _elementBufferObject);
            GL.BufferData(BufferTarget.ElementArrayBuffer, _indices.Length * sizeof(uint), _indices, BufferUsageHint.StaticDraw);

            var vertexLocation = modelShader.GetAttribLocation("aPos");
            GL.EnableVertexAttribArray(vertexLocation);
            GL.VertexAttribPointer(vertexLocation, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);

            GL.Viewport(0, 0, glControl1.Size.Width, glControl1.Size.Height);
            camera = new Camera
            {
                From = Vector3.UnitY * -mouseDist,
                AspectRatio = glControl1.Size.Width / (float)glControl1.Size.Height,
                Fov = 20
            };

            int[] order = [
                1, 2, 68, 3, 4, 5, 6, 7, 8, 9, 69, 10, 11, 12, 13, 14, 15, 16,
                17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 70, 27, 28, 29, 30,
                31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43, 44,
                45, 46, 47, 48, 49, 50, 51, 52, 53, 54, 55,
                56, 57, 58, 59, 72, 60, 61, 73, 62, 71, 74, 64, 63, 75, 65, 66, 76, 67
            ];

            texture = new Texture();
            texture.LoadFromFile(@"..\..\..\Examples\MR CWK", "MR_T2_3D_tra_drive_*.jpg", order);
            //texture.LoadFromFile(@"C:\Development\Private\RenderMriStack\RenderMriStack\Examples", "sub-48_slice_*.png");

            texture.Use(TextureUnit.Texture0);

            glControlLoaded = true;
        }

        private void GlControl1_Resize(object? sender, EventArgs e)
        {
            if (!glControlLoaded)
                return;
            GL.Viewport(0, 0, glControl1.Size.Width, glControl1.Size.Height);
            camera.AspectRatio = glControl1.Size.Width / (float)glControl1.Size.Height;
            glControl1.Invalidate();
        }

        private void GlControl1_Paint(object? sender, PaintEventArgs e)
        {
            GL.BindVertexArray(_vertexArrayObject);

            texture.Use(TextureUnit.Texture0);
            modelShader.Use();

            modelShader.SetMatrix4("model", Matrix4.CreateScale(physicalCubeSize));
            modelShader.SetMatrix4("view", camera.ViewMatrix);
            modelShader.SetMatrix4("projection", camera.ProjectionMatrix);
            modelShader.SetVector3("from", camera.From);
            modelShader.SetVector4("size", texture.CubeSize);
            modelShader.SetVector3("physicalSize", physicalCubeSize);
            modelShader.SetVector3("curSlice", new Vector3i(0, 0, 40));
            modelShader.SetFloat("density.center", densityCenterTrackbar.Value / 255f);
            modelShader.SetFloat("density.width", densityWidthTrackbar.Value / 255f);

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            GL.DrawElements(PrimitiveType.Triangles, _indices.Length, DrawElementsType.UnsignedInt, 0);
            glControl1.SwapBuffers();
        }

        // Mouse & Wheel events

        private void GlControl1_MouseWheel(object? sender, MouseEventArgs e)
        {
            camera.Fov -= e.Delta * 0.01f;
            glControl1.Invalidate();
        }

        private void GlControl1_MouseClick(object? sender, MouseEventArgs e)
        {
            glControl1.Invalidate();
        }

        private void GlControl1_MouseMove(object? sender, MouseEventArgs e)
        {
            const float sensitivity = 0.01f;
            if (e.Button.HasFlag(MouseButtons.Left))
            {
                var deltaX = (e.Location.X - lastPos.X) * sensitivity;
                var deltaY = (e.Location.Y - lastPos.Y) * sensitivity;
                lastPos = new Point(e.Location.X, e.Location.Y);

                angX += deltaX;
                angY += deltaY;

                camera.From = mouseDist * new Vector3(
                    (float)(Math.Cos(angX) * Math.Sin(angY)),
                    (float)(Math.Sin(angX) * Math.Sin(angY)),
                    (float)Math.Cos(angY)
                );
                glControl1.Invalidate();
            }
            else
            {
                lastPos = new Point(e.Location.X, e.Location.Y);

                // Read the depth component at the mouse position
                // will return a value between 0 and 1
                float depthComponent = 0f;
                GL.ReadPixels(lastPos.X, glControl1.Size.Height - lastPos.Y - 1, 1, 1, OpenTK.Graphics.OpenGL4.PixelFormat.DepthComponent, PixelType.Float, ref depthComponent);

                // Calculate direction vector
                if (depthComponent < 0.999999f)
                {
                    var depth2 =  (2f * camera.Near * camera.Far) / (camera.Far + camera.Near - (depthComponent * 2f - 1f) * (camera.Far - camera.Near));

                    var rd = camera.GetDirectionVector(new Vector2(
                          lastPos.X * 2f / glControl1.Size.Width - 1f,
                        -(lastPos.Y * 2f / glControl1.Size.Height - 1f)
                    ));
                    var rd2 = camera.GetDirectionVector2(new Vector2(
                          lastPos.X * 2f / glControl1.Size.Width - 1f,
                        -(lastPos.Y * 2f / glControl1.Size.Height - 1f)
                    ));
                    //var pos = camera.From + rd2 * depth2;


                    var pos = camera.Unproject(new Vector2(
                            lastPos.X * 2f / glControl1.Size.Width - 1f,
                            1f - lastPos.Y * 2f / glControl1.Size.Height
                        ),
                        depthComponent
                    );

                    var voxelPos = new Vector3i(
                        (int)((pos.X - physicalCubeSize.X * 0.5f) * texture.CubeSize.X / physicalCubeSize.X),
                        (int)((pos.Y - physicalCubeSize.Y * 0.5f) * texture.CubeSize.Y / physicalCubeSize.Y),
                        (int)((pos.Z - physicalCubeSize.Z * 0.5f) * texture.CubeSize.Z / physicalCubeSize.Z)
                    );
                    //Text = $"rd: {rd.X:0.00000}, {rd.Y:0.00000}, {rd.Z:0.00000}  | rd2: {rd2.X:0.00000}, {rd2.Y:0.00000}, {rd2.Z:0.00000}";
                    Text = $"Depth: {depthComponent:0.0000000000000}, Depth2: {depth2:0.000000}, Pos: {pos.X:0.000000}, {pos.Y:0.000000}, {pos.Z:0.000000} - Voxel: {voxelPos.X}, {voxelPos.Y}, {voxelPos.Z}";
                }
                else
                {
                    Text = "";
                }
            }
        }

        private Color[] colors = [
            Color.FromArgb(255, 0, 0),
            Color.FromArgb(255, 127, 0),
            Color.FromArgb(255, 255, 0),
            Color.FromArgb(127, 255, 0),
            Color.FromArgb(0, 255, 0),
            Color.FromArgb(0, 255, 127),
            Color.FromArgb(0, 255, 255),
            Color.FromArgb(0, 127, 255),
            Color.FromArgb(0, 0, 255),
            Color.FromArgb(127, 0, 255),
            Color.FromArgb(255, 0, 255),
            Color.FromArgb(255, 0, 127)
        ];

        private void PictureBoxPaint(object? sender, PaintEventArgs e)
        {
            e.Graphics.ResetTransform();
            e.Graphics.ScaleTransform(4f, 4f);
            e.Graphics.DrawImage(bitmap, new Point(0, 0));

            using var brush = new SolidBrush(mouseColor);
            e.Graphics.FillRectangle(brush, new Rectangle(4, 4, 3, 3));
            return;

            foreach (var (contour, i) in contours.Select((it, i) => (it, i)))
            {
                using var pen = new Pen(colors[i % colors.Length], 1f / (float)scale);
                if (contour.Length == 0)
                {
                }
                else if (contour.Length == 1)
                {
                    e.Graphics.DrawEllipse(pen, contour[0].X - 2, contour[0].Y - 2, 4, 4);
                }
                else
                {
                    e.Graphics.DrawPolygon(pen, contour);
                }
            }
        }

        private static Point[] dirs =
        [
            new(-1, -1),
            new(0, -1),
            new(1, -1),
            new(1, 0),
            new(1, 1),
            new(0, 1),
            new(-1, 1),
            new(-1, 0),
        ];
        private bool glControlLoaded = false;

        public Color mouseColor;
        private float distAtMouse;

        private List<Point[]> FindContours()
        {
            var data = GetBitmapData(bitmap);
            var contourIds = new int[bitmap.Width, bitmap.Height];
            int limit = 10;


            int clamp(int v, int min, int max) =>
                v < min ? min : v > max ? max : v;

            bool different(int a, int b) => a > b ? (a - b) > limit : (b - a) > limit;

            int value(Point p) =>
                p.X >= 0 && p.X < bitmap.Width && p.Y >= 0 && p.Y < bitmap.Height ?
                data[p.X, p.Y] : 0;

            bool differentPixel(Point a, Point b) => different(value(a), value(b));

            Point[] findContour(int id, Point start)
            {
                int i = value(start);
                int dir = 0; // Start in -1, -1 direction

                int x1 = start.X, y1 = start.Y, x2 = 0, y2 = 0;

                var points = new List<Point>();
                do
                {
                    bool valid1 = false, valid2 = false;
                    // Check 7 directions (the 8th one is where you're coming from)
                    for (int n = 1; n <= 7; n++)
                    {
                        x2 = x1 + dirs[dir].X;
                        y2 = y1 + dirs[dir].Y;
                        valid2 =
                            x2 >= 0 && x2 < bitmap.Width && y2 >= 0 && y2 < bitmap.Height &&
                            !different(i, value(new Point(x2, y2))) &&
                            (contourIds[x2, y2] == 0 || contourIds[x2, y2] == id);
                        if (valid2 != valid1)
                        {
                            break;
                        }
                        valid1 = valid2;
                        dir = (dir + 1) % dirs.Length;
                    }
                    if (!valid2)
                        break;
                    //throw new InvalidOperationException("Ran into a dead end!");
                    x1 = x2; y1 = y2;
                    contourIds[x1, y1] = id;
                    points.Add(new Point(x1, y1));
                    if (x1 == start.X && y1 == start.Y)
                        break;
                    dir = (dir - 3 + dirs.Length) % dirs.Length;
                } while (true);
                return points.ToArray();
            }

            int contourId = 0;
            var contours = new List<Point[]>();
            for (int y = 0; /* y <= 0 */ y < bitmap.Height; y++)
            {
                for (int x = 0; /* x <= 127 */ x < bitmap.Width; x++)
                {
                    Point p = new(x, y);
                    if (contourIds[x, y] == 0 && (differentPixel(p, new Point(x - 1, y)) || differentPixel(p, new Point(x, y - 1))))
                    {
                        contourIds[x, y] = ++contourId;
                        contours.Add(findContour(contourId, p));
                    }
                }
            }
            return contours;
        }

        private static int[,] GetBitmapData(Bitmap bitmap)
        {
            var data = new int[bitmap.Width, bitmap.Height];
            unsafe
            {
                var bData = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
                byte* scan0 = (byte*)bData.Scan0.ToPointer();

                for (int y = 0; y < bData.Height; ++y)
                {
                    for (int x = 0; x < bData.Width; ++x)
                    {
                        byte* adr = scan0 + y * bData.Stride + x * 3;
                        data[x, y] = (adr[0] + adr[1] + adr[2]) / 3;
                    }
                }
                bitmap.UnlockBits(bData);
            }
            return data;
        }
    }
}
