using Microsoft.AspNetCore.Mvc;
using ShapeDetector.Models;
using OpenCvSharp;
using System.Linq;
using System.Drawing;
using System;
using Point = OpenCvSharp.Point;
using Size = OpenCvSharp.Size;

namespace ShapeDetector.Controllers
{
    public class ShapeController : Controller
    {
        private readonly string _uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

        public IActionResult Index() => View();

        [HttpPost]
        public IActionResult UploadImage(IFormFile image)
        {
            if (image == null || image.Length == 0)
                return BadRequest("No image uploaded.");

            if (!Directory.Exists(_uploadPath))
                Directory.CreateDirectory(_uploadPath);

            string filename = Guid.NewGuid() + Path.GetExtension(image.FileName);
            string filePath = Path.Combine(_uploadPath, filename);
            using var stream = new FileStream(filePath, FileMode.Create);
            image.CopyTo(stream);

            var shapes = DetectShapes(filePath);
            ViewBag.ImagePath = "/uploads/" + filename;
            ViewBag.DetectedImagePath = "/uploads/detected_" + filename;
            return View("Result", shapes);

        }

        private List<Shape> DetectShapes(string filePath)
        {
            var shapeList = new List<Shape>();

            // Load original image
            using var src = Cv2.ImRead(filePath, ImreadModes.Color);
            var drawn = src.Clone();

            // Preprocess
            using var gray = new Mat();
            using var blurred = new Mat();
            using var canny = new Mat();

            Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);
            Cv2.GaussianBlur(gray, blurred, new Size(5, 5), 0);
            Cv2.Canny(blurred, canny, 50, 150);

            Cv2.FindContours(canny, out Point[][] contours, out _, RetrievalModes.Tree, ContourApproximationModes.ApproxSimple);

            foreach (var contour in contours)
            {
                var approx = Cv2.ApproxPolyDP(contour, 3, true);
                if (Cv2.ContourArea(approx) < 100) continue;

                // Draw actual shape outline in green
                Cv2.Polylines(drawn, new[] { approx }, true, Scalar.LimeGreen, 2);

                shapeList.Add(new Shape
                {
                    Points = approx.Select(p => new Models.PointDto { X = p.X, Y = p.Y }).ToList()
                });
            }

            // Save the annotated image
            var detectedImagePath = Path.Combine(_uploadPath, "detected_" + Path.GetFileName(filePath));
            Cv2.ImWrite(detectedImagePath, drawn);

            // Save path to ViewBag
            ViewBag.DetectedImagePath = "/uploads/" + Path.GetFileName(detectedImagePath);

            return shapeList;
        }




    }
}
