using System;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Lab3D.Models
{
    public class Dodecahedron3D : ModelVisual3D
    {
        private static readonly Brush _defaultColor = Brushes.Gray;

        private double _size = 1.0;
        private Point3D _pos = new Point3D(0, 0, 0);
        private Brush _colorA = _defaultColor;
        private Brush _colorB = _defaultColor;

        public Dodecahedron3D()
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

        public Brush ColorA
        {
            get => _colorA;
            set { _colorA = value; Draw(); }
        }

        public Brush ColorB
        {
            get => _colorB;
            set { _colorB = value; Draw(); }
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

        private static void AddPentagon(
            Model3DGroup group,
            Point3D p0, Point3D p1, Point3D p2, Point3D p3, Point3D p4,
            Material material)
        {
            group.Children.Add(AddTriangle(p0, p1, p2, material));
            group.Children.Add(AddTriangle(p0, p2, p3, material));
            group.Children.Add(AddTriangle(p0, p3, p4, material));
        }

        private void Draw()
        {
            double s = _size / 2;
            double x = _pos.X;
            double y = _pos.Y;
            double z = _pos.Z;

            double phi = (1.0 + Math.Sqrt(5.0)) / 2.0;
            double invPhi = 1.0 / phi;

            double norm = Math.Sqrt(3.0);

            double a = s * 1.0 / norm;
            double b = s * phi / norm;
            double c = s * invPhi / norm;
            Point3D[] v = new Point3D[]
            {
                new( a + x,  a + y,  a + z),
                new( a + x,  a + y, -a + z),
                new( a + x, -a + y,  a + z),
                new( a + x, -a + y, -a + z),
                new(-a + x,  a + y,  a + z),
                new(-a + x,  a + y, -a + z),
                new(-a + x, -a + y,  a + z),
                new(-a + x, -a + y, -a + z),

                new( b + x,  c + y,  0 + z),
                new( b + x, -c + y,  0 + z),
                new(-b + x,  c + y,  0 + z),
                new(-b + x, -c + y,  0 + z),

                new(0 + x,  b + y,  c + z),
                new(0 + x,  b + y, -c + z),
                new(0 + x, -b + y,  c + z),
                new(0 + x, -b + y, -c + z),

                new( c + x,  0 + y,  b + z),
                new( c + x,  0 + y, -b + z),
                new(-c + x,  0 + y,  b + z),
                new(-c + x,  0 + y, -b + z),
            };

            int[][] faces = new int[][]
            {
                new[]{ 0,  8,  9,  2, 16},
                new[]{ 0, 16, 18,  4, 12},
                new[]{ 0, 12, 13,  1,  8},
                new[]{ 1, 13,  5, 19, 17},
                new[]{ 1, 17,  3,  9,  8},
                new[]{ 2,  9,  3, 15, 14},
                new[]{ 2, 14,  6, 18, 16},
                new[]{ 3, 17, 19,  7, 15},
                new[]{ 4, 18,  6, 11, 10},
                new[]{ 4, 10,  5, 13, 12},
                new[]{ 5, 10, 11,  7, 19},
                new[]{ 6, 14, 15,  7, 11},
            };

            Model3DGroup group = new();

            for (int i = 0; i < faces.Length; i++)
            {
                Brush color = (i % 2 == 0) ? _colorA : _colorB;
                DiffuseMaterial mat = new(color);

                AddPentagon(group,
                    v[faces[i][0]],
                    v[faces[i][1]],
                    v[faces[i][2]],
                    v[faces[i][3]],
                    v[faces[i][4]],
                    mat);
            }

            Content = group;
        }
    }
}