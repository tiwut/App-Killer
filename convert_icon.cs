using System;
using System.Drawing;
using System.IO;

class Program
{
    static void Main()
    {
        string inputFile = "logo.png";
        string outputFile = "AppKiller\\logo.ico";

        if (!File.Exists(inputFile))
        {
            Console.WriteLine("File not found: " + inputFile);
            return;
        }

        using (Bitmap bmp = new Bitmap(inputFile))
        {
            using (Bitmap resized = new Bitmap(bmp, new Size(256, 256)))
            {
                using (FileStream fs = new FileStream(outputFile, FileMode.Create))
                {

                    fs.WriteByte(0); fs.WriteByte(0);
                    fs.WriteByte(1); fs.WriteByte(0);
                    fs.WriteByte(1); fs.WriteByte(0);


                    fs.WriteByte(0); 
                    fs.WriteByte(0); 
                    fs.WriteByte(0); 
                    fs.WriteByte(0); 
                    fs.WriteByte(1); fs.WriteByte(0); 
                    fs.WriteByte(32); fs.WriteByte(0);

                    using (MemoryStream ms = new MemoryStream())
                    {
                        resized.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                        byte[] pngBytes = ms.ToArray();
                        
                        byte[] size = BitConverter.GetBytes((int)pngBytes.Length);
                        fs.Write(size, 0, 4);
                        
                        byte[] offset = BitConverter.GetBytes((int)22);
                        fs.Write(offset, 0, 4);
                        
                        fs.Write(pngBytes, 0, pngBytes.Length);
                    }
                }
            }
        }
        Console.WriteLine("Successfully created logo.ico");
    }
}
