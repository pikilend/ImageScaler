using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;

class Program
{
    public static void Main(string[] args)
    {
        Console.Write("Enter folder path: ");
        string folderFilePath = Console.ReadLine();
        if (folderFilePath == null) folderFilePath = "";

        List<string> images = new List<string>();
        try
        {
            string[] files = Directory.GetFiles(folderFilePath);
            int foundImages = 0;

            foreach (string file in files)
            {
                string filetype = file.Substring(file.LastIndexOf('.') + 1);
                if (filetype == "png" || filetype == "jpg" || filetype == "jpeg") { images.Add(file); foundImages++; }
            }

            Console.WriteLine($"Directory sucessfully opened. Found {foundImages} images.");
        }
        catch (DirectoryNotFoundException)
        {
            Console.WriteLine($"Error: Directory at \"{folderFilePath}\" could not be found");
            Environment.Exit(0);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
            Environment.Exit(0);
        }

        Console.Write("Enter output scaling factor: ");
        double scaleFactor;
        if (!double.TryParse(Console.ReadLine(), out scaleFactor)) 
        {
            Console.Write("The scaling factor must be a number.");
            Environment.Exit(0);
        }

        Directory.CreateDirectory($"{folderFilePath}\\output");

        foreach (string image in images) 
        {
            Bitmap input = (Bitmap)Image.FromFile(image);
            Bitmap output = ScaleImage(input, scaleFactor, InterpolationMode.NearestNeighbor);

            string imageFilename = image.Substring(image.LastIndexOf("\\") + 1);
            string newFilepath = $"{folderFilePath}\\output\\{imageFilename}";

            output.Save(newFilepath);
        }
    }

    public static Bitmap ScaleImage(Bitmap image, double scale,InterpolationMode interpolationMode)
    {
        Bitmap output = new Bitmap((int)Math.Round(image.Width * scale), (int)Math.Round(image.Height * scale));

        Graphics g = Graphics.FromImage(output);
        g.InterpolationMode = interpolationMode;

        g.DrawImage(image, 0, 0, output.Width, output.Height);
        return output;
    }
}