using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Lab3D.Models
{
    public class Parallelepiped3D : ModelVisual3D
    {
        private static readonly Brush _defaultColor = Brushes.Gray;

        private double _width = 1.0;
        private double _height = 0.6;
        private double _depth = 0.4;
        private Point3D _pos = new Point3D(0, 0, 0);
        private Brush _front = _defaultColor;
        private Brush _back = _defaultColor;
        private Brush _top = _defaultColor;
        private Brush _bottom = _defaultColor;
        private Brush _left = _defaultColor;
        private Brush _right = _defaultColor;

        public Parallelepiped3D()
        {
            Draw();
        }

        public double Width
        {
            get => _width;
            set { _width = value; Draw(); }
        }

        public double Height
        {
            get => _height;
            set { _height = value; Draw(); }
        }

        public double Depth
        {
            get => _depth;
            set { _depth = value; Draw(); }
        }

        public Point3D Position
        {
            get => _pos;
            set { _pos = value; Draw(); }
        }

        public Brush Front
        {
            get => _front;
            set { _front = value; Draw(); }
        }

        public Brush Back
        {
            get => _back;
            set { _back = value; Draw(); }
        }

        public Brush Top
        {
            get => _top;
            set { _top = value; Draw(); }
        }

        public Brush Bottom
        {
            get => _bottom;
            set { _bottom = value; Draw(); }
        }

        public Brush Left
        {
            get => _left;
            set { _left = value; Draw(); }
        }

        public Brush Right
        {
            get => _right;
            set { _right = value; Draw(); }
        }

        private static GeometryModel3D AddFace(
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
            double w = _width / 2;
            double h = _height / 2;
            double d = _depth / 2;
            double x = _pos.X;
            double y = _pos.Y;
            double z = _pos.Z;

            Point3D flb = new(-w + x, -h + y, d + z);
            Point3D frb = new(w + x, -h + y, d + z);
            Point3D frt = new(w + x, h + y, d + z);
            Point3D flt = new(-w + x, h + y, d + z);
            Point3D brt = new(w + x, h + y, -d + z);
            Point3D blt = new(-w + x, h + y, -d + z);
            Point3D blb = new(-w + x, -h + y, -d + z);
            Point3D brb = new(w + x, -h + y, -d + z);

            Model3DGroup group = new();

            group.Children.Add(AddFace(flb, frb, frt, flt, new DiffuseMaterial(_front)));
            group.Children.Add(AddFace(flt, frt, brt, blt, new DiffuseMaterial(_top)));
            group.Children.Add(AddFace(blb, flb, flt, blt, new DiffuseMaterial(_left)));
            group.Children.Add(AddFace(frb, brb, brt, frt, new DiffuseMaterial(_right)));
            group.Children.Add(AddFace(blb, brb, frb, flb, new DiffuseMaterial(_bottom)));
            group.Children.Add(AddFace(brb, blb, blt, brt, new DiffuseMaterial(_back)));

            Content = group;
        }
    }
}