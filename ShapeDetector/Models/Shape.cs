using OpenCvSharp;

namespace ShapeDetector.Models
{
    public class Shape
    {
        public string Type { get; set; }
        public List<PointDto> Points { get; set; }  // for polygons
    }

    public class PointDto
    {
        public int X { get; set; }
        public int Y { get; set; }
    }

}
