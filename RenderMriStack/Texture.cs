using OpenTK.Graphics.OpenGL4;
using StbImageSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.RegularExpressions;
using PixelFormat = OpenTK.Graphics.OpenGL4.PixelFormat;
using RenderMriWindow;

namespace RenderMriStack.Common
{
    // A helper class, much like Shader, meant to simplify loading textures.
    public class Texture
    {
        public readonly int Handle;

        public static Texture LoadFromFile(string path, string pattern, IEnumerable<int> order = null)
        {
            // OpenGL has it's texture origin in the lower left corner instead of the top left corner,
            // so we tell StbImageSharp to flip the image when loading.
            StbImage.stbi_set_flip_vertically_on_load(1);

            // Here we open a stream to the file and pass it to StbImageSharp to load.
            Regex nrFinder = new Regex(Regex.Escape(pattern).Replace("\\*", "([0-9]+?)"));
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
            if (order == null)
            {
                order = files.Keys.ToList();
            }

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
            int d2 = 1 << 50;
            int nx2 = 1, ny2 = 1;
            int wh = 0;
            for (int nx1 = 1; nx1 < files.Count; nx1++)
            {
                int ny1 = (files.Count + nx1 - 1) / nx1;

                int w = nx1 * width;
                int h = ny1 * height;
                int d1 = Math.Abs(w - h);
                if (d1 < d2)
                {
                    nx2 = nx1;
                    ny2 = ny1;
                    d2 = d1;
                    wh = Math.Max(w, h);
                }
            }

            int totalWh = (int)BitOperations.RoundUpToPowerOf2((uint)wh);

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
                    if (offsX >= width * nx2)
                    {
                        offsX = 0;
                        offsY += height;
                    }
                }
            }

            new ImageSaver().Save(allBitmaps, totalWh, totalWh, totalWh);

            // Generate handle
            int handle = GL.GenTexture();

            // Bind the handle
            GL.ActiveTexture(TextureUnit.Texture0);
            GL.BindTexture(TextureTarget.Texture2D, handle);

            // Now that our pixels are prepared, it's time to generate a texture. We do this with GL.TexImage2D.
            // Arguments:
            //   The type of texture we're generating. There are various different types of textures, but the only one we need right now is Texture2D.
            //   Level of detail. We can use this to start from a smaller mipmap (if we want), but we don't need to do that, so leave it at 0.
            //   Target format of the pixels. This is the format OpenGL will store our image with.
            //   Width of the image
            //   Height of the image.
            //   Border of the image. This must always be 0; it's a legacy parameter that Khronos never got rid of.
            //   The format of the pixels, explained above. Since we loaded the pixels as RGBA earlier, we need to use PixelFormat.Rgba.
            //   Data type of the pixels.
            //   And finally, the actual pixels.
            GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.R8, totalWh, totalWh, 0, PixelFormat.Red, PixelType.UnsignedByte, allBitmaps);

            // Now that our texture is loaded, we can set a few settings to affect how the image appears on rendering.

            // First, we set the min and mag filter. These are used for when the texture is scaled down and up, respectively.
            // Here, we use Linear for both. This means that OpenGL will try to blend pixels, meaning that textures scaled too far will look blurred.
            // You could also use (amongst other options) Nearest, which just grabs the nearest pixel, which makes the texture look pixelated if scaled too far.
            // NOTE: The default settings for both of these are LinearMipmap. If you leave these as default but don't generate mipmaps,
            // your image will fail to render at all (usually resulting in pure black instead).
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Nearest);

            // Now, set the wrapping mode. S is for the X axis, and T is for the Y axis.
            // We set this to Repeat so that textures will repeat when wrapped. Not demonstrated here since the texture coordinates exactly match
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);

            //GL.GenerateMipmap(GenerateMipmapTarget.Texture2D);

            return new Texture(handle);
        }

        public Texture(int glHandle)
        {
            Handle = glHandle;
        }

        // Activate texture
        // Multiple textures can be bound, if your shader needs more than just one.
        // If you want to do that, use GL.ActiveTexture to set which slot GL.BindTexture binds to.
        // The OpenGL standard requires that there be at least 16, but there can be more depending on your graphics card.
        public void Use(TextureUnit unit)
        {
            GL.ActiveTexture(unit);
            GL.BindTexture(TextureTarget.Texture2D, Handle);
        }
    }
}
