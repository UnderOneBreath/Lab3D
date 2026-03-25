using System;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Lab3D.Models
{
    public class Icosahedron3D : ModelVisual3D
    {
        private static readonly Brush _defaultColor = Brushes.Gray;

        private double _size = 1.0;
        private Point3D _pos = new Point3D(0, 0, 0);
        private Brush _colorA = _defaultColor;
        private Brush _colorB = _defaultColor;

        public Icosahedron3D()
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

        private void Draw()
        {
            double s = _size / 2;
            double x = _pos.X;
            double y = _pos.Y;
            double z = _pos.Z;

            double phi = (1.0 + Math.Sqrt(5.0)) / 2.0;

            double norm = Math.Sqrt(1 + phi * phi);
            double a = s * 1.0 / norm;
            double b = s * phi / norm;

            Point3D[] v = new Point3D[]
            {
                new(-a + x,  b + y,  0 + z),
                new( a + x,  b + y,  0 + z),
                new(-a + x, -b + y,  0 + z),
                new( a + x, -b + y,  0 + z),

                new(0 + x, -a + y,  b + z),
                new(0 + x,  a + y,  b + z),
                new(0 + x, -a + y, -b + z),
                new(0 + x,  a + y, -b + z),

                new( b + x,  0 + y, -a + z),
                new( b + x,  0 + y,  a + z),
                new(-b + x,  0 + y, -a + z),
                new(-b + x,  0 + y,  a + z),
            };

            int[][] faces = new int[][]
            {
                new[]{0, 11, 5},
                new[]{0, 5, 1},
                new[]{0, 1, 7},
                new[]{0, 7, 10},
                new[]{0, 10, 11},

                new[]{1, 5, 9},
                new[]{5, 11, 4},
                new[]{11, 10, 2},
                new[]{10, 7, 6},
                new[]{7, 1, 8},

                new[]{3, 9, 4},
                new[]{3, 4, 2},
                new[]{3, 2, 6},
                new[]{3, 6, 8},
                new[]{3, 8, 9},

                new[]{4, 9, 5},
                new[]{2, 4, 11},
                new[]{6, 2, 10},
                new[]{8, 6, 7},
                new[]{9, 8, 1},
            };

            Model3DGroup group = new();

            for (int i = 0; i < faces.Length; i++)
            {
                Brush color = (i % 2 == 0) ? _colorA : _colorB;
                group.Children.Add(AddTriangle(
                    v[faces[i][0]],
                    v[faces[i][1]],
                    v[faces[i][2]],
                    new DiffuseMaterial(color)));
            }

            Content = group;
        }
    }
}