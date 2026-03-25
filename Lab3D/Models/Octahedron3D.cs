using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Lab3D.Models
{
    public class Octahedron3D : ModelVisual3D
    {
        private static readonly Brush _defaultColor = Brushes.Gray;

        private double _size = 1.0;
        private Point3D _pos = new Point3D(0, 0, 0);
        private Brush _face1 = _defaultColor;
        private Brush _face2 = _defaultColor;
        private Brush _face3 = _defaultColor;
        private Brush _face4 = _defaultColor;
        private Brush _face5 = _defaultColor;
        private Brush _face6 = _defaultColor;
        private Brush _face7 = _defaultColor;
        private Brush _face8 = _defaultColor;

        public Octahedron3D()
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

        public Brush Face1 { get => _face1; set { _face1 = value; Draw(); } }
        public Brush Face2 { get => _face2; set { _face2 = value; Draw(); } }
        public Brush Face3 { get => _face3; set { _face3 = value; Draw(); } }
        public Brush Face4 { get => _face4; set { _face4 = value; Draw(); } }
        public Brush Face5 { get => _face5; set { _face5 = value; Draw(); } }
        public Brush Face6 { get => _face6; set { _face6 = value; Draw(); } }
        public Brush Face7 { get => _face7; set { _face7 = value; Draw(); } }
        public Brush Face8 { get => _face8; set { _face8 = value; Draw(); } }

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
            double a = _size / 2;
            double x = _pos.X;
            double y = _pos.Y;
            double z = _pos.Z;

            Point3D top = new(x, y + a, z);
            Point3D bottom = new(x, y - a, z);
            Point3D front = new(x, y, z + a);
            Point3D back = new(x, y, z - a);
            Point3D right = new(x + a, y, z);
            Point3D left = new(x - a, y, z);

            Model3DGroup group = new();

            group.Children.Add(AddTriangle(top, front, right, new DiffuseMaterial(_face1)));
            group.Children.Add(AddTriangle(top, right, back, new DiffuseMaterial(_face2)));
            group.Children.Add(AddTriangle(top, back, left, new DiffuseMaterial(_face3)));
            group.Children.Add(AddTriangle(top, left, front, new DiffuseMaterial(_face4)));

            group.Children.Add(AddTriangle(bottom, right, front, new DiffuseMaterial(_face5)));
            group.Children.Add(AddTriangle(bottom, back, right, new DiffuseMaterial(_face6)));
            group.Children.Add(AddTriangle(bottom, left, back, new DiffuseMaterial(_face7)));
            group.Children.Add(AddTriangle(bottom, front, left, new DiffuseMaterial(_face8)));

            Content = group;
        }
    }
}