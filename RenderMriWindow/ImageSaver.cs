using System.Drawing.Imaging;

namespace RenderMriWindow
{

    public class ImageSaver
    {
        public void Save(byte[] daeta, int width, int height, int stride)
        {
            var bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
            unsafe
            {
                BitmapData? bData = null;
                try
                {
                    bData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
                    byte* scan0 = (byte*)bData.Scan0.ToPointer();

                    for (int y = 0; y < bData.Height; y++)
                    {
                        for (int x = 0; x < bData.Width; x++)
                        {
                            byte* bgrPointer = scan0 + y * bData.Stride + x * 3;
                            bgrPointer[0] = daeta[x + y * stride];
                            bgrPointer[1] = daeta[x + y * stride];
                            bgrPointer[2] = daeta[x + y * stride];
                        }
                    }
                }
                finally
                {
                    if (bData != null)
                    {
                        bitmap.UnlockBits(bData);
                    }
                }
            }
            bitmap.Save("Result.png", ImageFormat.Png);
        }
    }
}