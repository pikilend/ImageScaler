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

        Console.Write(
            "Enter Interpolation Mode: \n" +
            "Nearest,\n" +
            "Bilinear, \n" +
            "Bicubic \n" +
            "Type in one of the listed options: ");
        string interpolation_mode_selection = Console.ReadLine();
        InterpolationMode interpolation_mode = InterpolationMode.Default;
        switch (interpolation_mode_selection)
        {
            case "Nearest":
                interpolation_mode = InterpolationMode.NearestNeighbor; break;
            case "Bicubic":
                interpolation_mode = InterpolationMode.HighQualityBicubic; break;
            case "Bilinear":
                interpolation_mode = InterpolationMode.HighQualityBilinear; break;
            default:
                Console.Write("The interpolation mode must be one of the listed options.");
                Environment.Exit(0);
                break;
        }

        Directory.CreateDirectory($"{folderFilePath}\\output");

        foreach (string image in images) 
        {
            Bitmap input = (Bitmap)Image.FromFile(image);
            Bitmap output = ScaleImage(input, scaleFactor, interpolation_mode);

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