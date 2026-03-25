using System;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Lab3D.Models
{
    public class TriangularPrism3D : ModelVisual3D
    {
        private static readonly Brush _defaultColor = Brushes.Gray;

        private double _size = 1.0;
        private Point3D _pos = new Point3D(0, 0, 0);
        private Brush _frontFace = _defaultColor;
        private Brush _backFace = _defaultColor;
        private Brush _bottomFace = _defaultColor;
        private Brush _leftFace = _defaultColor;
        private Brush _rightFace = _defaultColor;

        public TriangularPrism3D()
        {
            Draw();
        }

        public double Size
        {
            get => _size;
            set { _size = value; Draw(); }
        }

        public Point3D Position
        {
            get => _pos;
            set { _pos = value; Draw(); }
        }

        public Brush FrontFace
        {
            get => _frontFace;
            set { _frontFace = value; Draw(); }
        }

        public Brush BackFace
        {
            get => _backFace;
            set { _backFace = value; Draw(); }
        }

        public Brush BottomFace
        {
            get => _bottomFace;
            set { _bottomFace = value; Draw(); }
        }

        public Brush LeftFace
        {
            get => _leftFace;
            set { _leftFace = value; Draw(); }
        }

        public Brush RightFace
        {
            get => _rightFace;
            set { _rightFace = value; Draw(); }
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

        private static GeometryModel3D AddQuad(
            Point3D p1, Point3D p2, Point3D p3, Point3D p4,
            Material material)
        {
            return new GeometryModel3D
            {
                Geometry = new MeshGeometry3D
                {
                    Positions = new Point3DCollection
                    {
                        p1, p2, p3,
                        p3, p4, p1
                    }
                },
                Material = material
            };
        }

        private void Draw()
        {
            double h = _size / 2;
            double x = _pos.X;
            double y = _pos.Y;
            double z = _pos.Z;

            double triH = _size * Math.Sqrt(3.0) / 2.0;

            Point3D fl = new(-h + x, -triH / 2 + y, h + z);
            Point3D fr = new(h + x, -triH / 2 + y, h + z);
            Point3D ft = new(0 + x, triH / 2 + y, h + z);

            Point3D bl = new(-h + x, -triH / 2 + y, -h + z);
            Point3D br = new(h + x, -triH / 2 + y, -h + z);
            Point3D bt = new(0 + x, triH / 2 + y, -h + z);

            Model3DGroup group = new();

            group.Children.Add(AddTriangle(fl, fr, ft,
                new DiffuseMaterial(_frontFace)));

            group.Children.Add(AddTriangle(br, bl, bt,
                new DiffuseMaterial(_backFace)));

            group.Children.Add(AddQuad(bl, br, fr, fl,
                new DiffuseMaterial(_bottomFace)));

            group.Children.Add(AddQuad(bl, fl, ft, bt,
                new DiffuseMaterial(_leftFace)));

            group.Children.Add(AddQuad(fr, br, bt, ft,
                new DiffuseMaterial(_rightFace)));

            Content = group;
        }
    }
}