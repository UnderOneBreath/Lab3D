using System;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Lab3D.Models
{
    public class Sphere3D : ModelVisual3D
    {
        private static readonly Brush _defaultColor = Brushes.Gray;

        private double _radius = 0.5;
        private int _stacks = 18;
        private int _sectors = 36;
        private Point3D _pos = new Point3D(0, 0, 0);
        private Brush _brushA = _defaultColor;
        private Brush _brushB = _defaultColor;

        public Sphere3D()
        {
            Draw();
        }

        public double Radius
        {
            get => _radius;
            set { _radius = value; Draw(); }
        }

        public int Stacks
        {
            get => _stacks;
            set { _stacks = value; Draw(); }
        }

        public int Sectors
        {
            get => _sectors;
            set { _sectors = value; Draw(); }
        }

        public Point3D Position
        {
            get => _pos;
            set { _pos = value; Draw(); }
        }

        public Brush BrushA
        {
            get => _brushA;
            set { _brushA = value; Draw(); }
        }

        public Brush BrushB
        {
            get => _brushB;
            set { _brushB = value; Draw(); }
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

        private Point3D SpherePoint(int stack, int sector)
        {
            double phi = Math.PI * stack / _stacks;
            double theta = 2 * Math.PI * sector / _sectors;

            return new Point3D(
                _radius * Math.Sin(phi) * Math.Cos(theta) + _pos.X,
                _radius * Math.Cos(phi) + _pos.Y,
                _radius * Math.Sin(phi) * Math.Sin(theta) + _pos.Z);
        }

        private void Draw()
        {
            Model3DGroup group = new();
            DiffuseMaterial matA = new(_brushA);
            DiffuseMaterial matB = new(_brushB);

            for (int i = 0; i < _stacks; i++)
            {
                for (int j = 0; j < _sectors; j++)
                {
                    Material mat = ((i + j) % 2 == 0) ? matA : matB;
                    int nextJ = (j + 1) % _sectors;

                    if (i == 0)
                    {
                        group.Children.Add(AddTriangle(
                            SpherePoint(i, j),
                            SpherePoint(i + 1, j),
                            SpherePoint(i + 1, nextJ),
                            mat));
                    }
                    else if (i == _stacks - 1)
                    {
                        group.Children.Add(AddTriangle(
                            SpherePoint(i, j),
                            SpherePoint(i + 1, j),
                            SpherePoint(i, nextJ),
                            mat));
                    }
                    else
                    {
                        group.Children.Add(AddQuad(
                            SpherePoint(i, j),
                            SpherePoint(i + 1, j),
                            SpherePoint(i + 1, nextJ),
                            SpherePoint(i, nextJ),
                            mat));
                    }
                }
            }

            Content = group;
        }
    }
}