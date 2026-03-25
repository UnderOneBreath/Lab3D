using System;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Lab3D.Models
{
    public class Torus3D : ModelVisual3D
    {
        private static readonly Brush _defaultColor = Brushes.Gray;

        private double _majorRadius = 0.5;
        private double _minorRadius = 0.2;
        private int _ringSegments = 36;
        private int _tubeSegments = 18;
        private Point3D _pos = new Point3D(0, 0, 0);
        private Brush _brushA = _defaultColor;
        private Brush _brushB = _defaultColor;

        public Torus3D()
        {
            Draw();
        }

        public double MajorRadius
        {
            get => _majorRadius;
            set { _majorRadius = value; Draw(); }
        }

        public double MinorRadius
        {
            get => _minorRadius;
            set { _minorRadius = value; Draw(); }
        }

        public int RingSegments
        {
            get => _ringSegments;
            set { _ringSegments = value; Draw(); }
        }

        public int TubeSegments
        {
            get => _tubeSegments;
            set { _tubeSegments = value; Draw(); }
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

        private Point3D TorusPoint(int ring, int tube)
        {
            double theta = 2 * Math.PI * ring / _ringSegments;
            double phi = 2 * Math.PI * tube / _tubeSegments;

            double r = _majorRadius + _minorRadius * Math.Cos(phi);

            return new Point3D(
                r * Math.Cos(theta) + _pos.X,
                _minorRadius * Math.Sin(phi) + _pos.Y,
                r * Math.Sin(theta) + _pos.Z);
        }

        private void Draw()
        {
            Model3DGroup group = new();
            DiffuseMaterial matA = new(_brushA);
            DiffuseMaterial matB = new(_brushB);

            for (int i = 0; i < _ringSegments; i++)
            {
                int nextI = (i + 1) % _ringSegments;

                for (int j = 0; j < _tubeSegments; j++)
                {
                    int nextJ = (j + 1) % _tubeSegments;
                    Material mat = ((i + j) % 2 == 0) ? matA : matB;

                    group.Children.Add(AddQuad(
                        TorusPoint(i, j),
                        TorusPoint(nextI, j),
                        TorusPoint(nextI, nextJ),
                        TorusPoint(i, nextJ),
                        mat));
                }
            }

            Content = group;
        }
    }
}