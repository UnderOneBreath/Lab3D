using System;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Lab3D.Models
{
    public class Cone3D : ModelVisual3D
    {
        private static readonly Brush _defaultColor = Brushes.Gray;

        private double _radius = 0.5;
        private double _height = 1.0;
        private int _segments = 36;
        private Point3D _pos = new Point3D(0, 0, 0);
        private Brush _sideBrush = _defaultColor;
        private Brush _bottomBrush = _defaultColor;

        public Cone3D()
        {
            Draw();
        }

        public double Radius
        {
            get => _radius;
            set { _radius = value; Draw(); }
        }

        public double Height
        {
            get => _height;
            set { _height = value; Draw(); }
        }

        public int Segments
        {
            get => _segments;
            set { _segments = value; Draw(); }
        }

        public Point3D Position
        {
            get => _pos;
            set { _pos = value; Draw(); }
        }

        public Brush SideBrush
        {
            get => _sideBrush;
            set { _sideBrush = value; Draw(); }
        }

        public Brush BottomBrush
        {
            get => _bottomBrush;
            set { _bottomBrush = value; Draw(); }
        }

        private static GeometryModel3D AddTriangle(
            Point3D p1, Point3D p2, Point3D p3,
            Material material)
        {
            return new GeometryModel3D
            {
                Geometry = new MeshGeometry3D
                {
                    Positions = new Point3DCollection { p1, p2, p3 }
                },
                Material = material
            };
        }

        private void Draw()
        {
            double r = _radius;
            double h = _height / 2;
            double x = _pos.X;
            double y = _pos.Y;
            double z = _pos.Z;

            Point3D tip = new(x, h + y, z);

            Point3D center = new(x, -h + y, z);

            Model3DGroup group = new();
            DiffuseMaterial sideMat = new(_sideBrush);
            DiffuseMaterial bottomMat = new(_bottomBrush);

            Point3D[] ring = new Point3D[_segments];
            for (int i = 0; i < _segments; i++)
            {
                double angle = 2 * Math.PI * i / _segments;
                ring[i] = new Point3D(
                    r * Math.Cos(angle) + x,
                    -h + y,
                    r * Math.Sin(angle) + z);
            }

            for (int i = 0; i < _segments; i++)
            {
                int next = (i + 1) % _segments;

                group.Children.Add(AddTriangle(
                    ring[i], tip, ring[next], sideMat));

                group.Children.Add(AddTriangle(
                    ring[next], center, ring[i], bottomMat));
            }

            Content = group;
        }
    }
}