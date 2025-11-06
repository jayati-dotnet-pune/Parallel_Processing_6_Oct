//using System;
//using System.IO;
//using System.Drawing;
//using System.Threading.Tasks;

//namespace Parallel_Processing_6_Oct
//{
//    class Program
//    {
//        static void Main(string[] args)
//        {
//            string inputfolder = @"C:\Users\Jayati.Wajire\Desktop\animals";
//            string outputfolder = @"C:\Users\Jayati.Wajire\Desktop\animals_output_thumbnail";

//            Directory.CreateDirectory(outputfolder);

//            string[] files = Directory.GetFiles(inputfolder, "*.jpg");
//            Console.WriteLine($"Found {files.Length} files.");

//            Parallel.ForEach(files, filePath =>
//            {
//                try
//                {
//                    using (var image = Image.FromFile(filePath))
//                    {
//                        int thumbnailWidth = 150;
//                        int thumbnailHeight = (int)((double)image.Height / image.Width * thumbnailWidth);
//                        using (var thumbnail = new Bitmap(image, new Size(thumbnailWidth, thumbnailHeight)))
//                        {
//                            string fileName = Path.GetFileName(filePath);
//                            string outputPath = Path.Combine(outputfolder, fileName);
//                            thumbnail.Save(outputPath);
//                            Console.WriteLine($"Processed {fileName}");
//                        }
//                    }
//                }
//                catch (Exception ex)
//                {
//                    Console.WriteLine($"Error processing file {filePath}: {ex.Message}");
//                }
//            });
//            Console.WriteLine("Processing completed.");
//            Console.ReadLine();
//        }
//    }
//}
using System;
using System.Collections.Generic;
using System.Drawing; // ✅ Correct Image + Bitmap namespace
using System.IO;
using System.Threading.Tasks;

namespace Parallel_Image_Processing
{
    class Program
    {
        static void Main(string[] args)
        {
            // Step 1: Define input and output folders
            string inputFolder = @"C:\Users\Jayati.Wajire\Desktop\animals";   // 🔹 Change this to your input path
            string outputFolder = @"C:\Users\Jayati.Wajire\Desktop\animals_output_thumbnails";

            // Step 2: Create output directory if not exists
            Directory.CreateDirectory(outputFolder);

            // Step 3: Read all image file paths
            string[] imageFiles = Directory.GetFiles(inputFolder, "*.*", SearchOption.TopDirectoryOnly);
            Console.WriteLine($"Found {imageFiles.Length} images.");

            // Step 4: Process images in parallel
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            Parallel.ForEach(imageFiles, imagePath =>
            {
                try
                {
                    // Resize and save thumbnail
                    ResizeAndSaveThumbnail(imagePath, outputFolder, 150, 150);
                    Console.WriteLine($" Processed: {Path.GetFileName(imagePath)}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($" Error processing {imagePath}: {ex.Message}");
                }
            });

            stopwatch.Stop();
            Console.WriteLine($"\nAll images processed in {stopwatch.ElapsedMilliseconds} ms");
        }

        // Step 5: Helper method to resize an image and save it
        static void ResizeAndSaveThumbnail(string inputPath, string outputFolder, int width, int height)
        {
            using (Image original = Image.FromFile(inputPath))
            {
                using (Bitmap thumbnail = new Bitmap(original, new Size(width, height)))
                {
                    string outputPath = Path.Combine(outputFolder, Path.GetFileName(inputPath));
                    thumbnail.Save(outputPath);
                }
            }
        }
    }
}