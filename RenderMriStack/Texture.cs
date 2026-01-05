using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using StbImageSharp;
using System.Text.RegularExpressions;
using PixelFormat = OpenTK.Graphics.OpenGL4.PixelFormat;

namespace RenderMriStack.Common
{
    public class Texture
    {
        public int Handle { get; private set; }
        public Vector4i CubeSize { get; private set; }              // { width (px), height (px), nr of slices, nr of slices per row }

        public void LoadFromFile(string path, string pattern, IEnumerable<int>? order = null)
        {
            StbImage.stbi_set_flip_vertically_on_load(1);

            var nrFinder = new Regex(Regex.Escape(pattern).Replace("\\*", "([0-9]+?)"));
            var files = new SortedDictionary<int, string>();
            foreach (var file in Directory.EnumerateFiles(path, pattern))
            {
                var fileName = Path.GetFileName(file);
                var match = nrFinder.Match(fileName);
                if (match.Success)
                {
                    files[Convert.ToInt32(match.Groups[1].Value, 10)] = fileName;
                }
            }
            if (files.Count < 1)
                throw new InvalidOperationException("No files found");
            order ??= [.. files.Keys];

            // Read the first file to get the dimensions
            int width, height, size, stride;
            using (Stream stream = File.OpenRead(Path.Combine(path, files.Values.First())))
            {
                ImageResult image = ImageResult.FromStream(stream, ColorComponents.Grey);
                width = image.Width;
                height = image.Height;
                size = image.Data.Length;
                stride = size / height;
            }

            // Find optimal packing in a square texture
            // (not assuming the individual bitmaps are square)
            int totalWh = 256, nx1 = 0, ny1 = 0;
            do
            {
                nx1 = totalWh / width;
                if (nx1 > 0)
                {
                    ny1 = (files.Count + nx1 - 1) / nx1;
                    if (ny1 * height <= nx1 * width)
                        break;
                }
                totalWh *= 2;
            } while (true);

            CubeSize = new Vector4i(width, height, files.Count, nx1);

            byte[] allBitmaps = new byte[totalWh * totalWh];
            int offsX = 0, offsY = 0;
            foreach (var fileId in order)
            {
                string fileName = files[fileId];
                using (Stream stream = File.OpenRead(Path.Combine(path, fileName)))
                {
                    ImageResult image = ImageResult.FromStream(stream, ColorComponents.Grey);
                    if (image.Data.Length != size)
                        throw new InvalidOperationException("Inconsistent image size");
                    
                    // Copy bitmap line-by-line into the destination bitmap
                    for (int y = 0; y < height; y++)
                    {
                        Array.Copy(image.Data, y * stride, allBitmaps, (y + offsY) * totalWh + offsX, stride); 
                    }
                    offsX += width;
                    if (offsX >= width * nx1)
                    {
                        offsX = 0;
                        offsY += height;
                    }
                }
            }

            new ImageSaver().Save(allBitmaps, totalWh, totalWh, totalWh);

            // Generate handle
            this.Handle = GL.GenTexture();

            // Bind the handle
            GL.ActiveTexture(TextureUnit.Texture0);
            GL.BindTexture(TextureTarget.Texture2D, Handle);
            GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.R8, totalWh, totalWh, 0, PixelFormat.Red, PixelType.UnsignedByte, allBitmaps);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Nearest);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);
        }

        public void Use(TextureUnit unit)
        {
            GL.ActiveTexture(unit);
            GL.BindTexture(TextureTarget.Texture2D, Handle);
        }
    }
}
