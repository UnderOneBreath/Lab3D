using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Lab3D.Models
{
    public class Tetrahedron3D : ModelVisual3D
    {
        private static readonly Brush _defaultColor = Brushes.Gray;

        private double _size = 1.0;
        private Point3D _pos = new Point3D(0, 0, 0);
        private Brush _face1 = _defaultColor;
        private Brush _face2 = _defaultColor;
        private Brush _face3 = _defaultColor;
        private Brush _face4 = _defaultColor;

        public Tetrahedron3D()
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

        public Brush Face1
        {
            get => _face1;
            set { _face1 = value; Draw(); }
        }

        public Brush Face2
        {
            get => _face2;
            set { _face2 = value; Draw(); }
        }

        public Brush Face3
        {
            get => _face3;
            set { _face3 = value; Draw(); }
        }

        public Brush Face4
        {
            get => _face4;
            set { _face4 = value; Draw(); }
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
            double s = _size;
            double x = _pos.X;
            double y = _pos.Y;
            double z = _pos.Z;

            double a = s / 2;

            Point3D v0 = new(a + x, a + y, a + z);
            Point3D v1 = new(a + x, -a + y, -a + z);
            Point3D v2 = new(-a + x, a + y, -a + z);
            Point3D v3 = new(-a + x, -a + y, a + z);

            Model3DGroup group = new();

            group.Children.Add(AddTriangle(v0, v1, v2, new DiffuseMaterial(_face1)));
            group.Children.Add(AddTriangle(v0, v2, v3, new DiffuseMaterial(_face2)));
            group.Children.Add(AddTriangle(v0, v3, v1, new DiffuseMaterial(_face3)));
            group.Children.Add(AddTriangle(v1, v3, v2, new DiffuseMaterial(_face4)));

            Content = group;
        }
    }
}