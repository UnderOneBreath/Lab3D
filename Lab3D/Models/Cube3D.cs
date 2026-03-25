using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Lab3D.Models
{
    public class Cube3D : ModelVisual3D
    {
        private static readonly Brush _defaultColor = Brushes.Gray;

        private double _size = 0.5;
        private Point3D _pos = new Point3D(0, 0, 0);
        private Brush _front = _defaultColor;
        private Brush _back = _defaultColor;
        private Brush _top = _defaultColor;
        private Brush _bottom = _defaultColor;
        private Brush _left = _defaultColor;
        private Brush _right = _defaultColor;

        public Cube3D()
        {
            DrawCube();
        }

        public double Size
        {
            get => _size;
            set { _size = value; DrawCube(); }
        }

        public Point3D Position
        {
            get => _pos;
            set { _pos = value; DrawCube(); }
        }

        public Brush Front
        {
            get => _front;
            set { _front = value; DrawCube(); }
        }

        public Brush Back
        {
            get => _back;
            set { _back = value; DrawCube(); }
        }

        public Brush Top
        {
            get => _top;
            set { _top = value; DrawCube(); }
        }

        public Brush Bottom
        {
            get => _bottom;
            set { _bottom = value; DrawCube(); }
        }

        public Brush Left
        {
            get => _left;
            set { _left = value; DrawCube(); }
        }

        public Brush Right
        {
            get => _right;
            set { _right = value; DrawCube(); }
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

        private void DrawCube()
        {
            double h = _size / 2;
            double x = _pos.X;
            double y = _pos.Y;
            double z = _pos.Z;

            Point3D flb = new(-h + x, -h + y, h + z);
            Point3D frb = new(h + x, -h + y, h + z);
            Point3D frt = new(h + x, h + y, h + z);
            Point3D flt = new(-h + x, h + y, h + z);
            Point3D brt = new(h + x, h + y, -h + z);
            Point3D blt = new(-h + x, h + y, -h + z);
            Point3D blb = new(-h + x, -h + y, -h + z);
            Point3D brb = new(h + x, -h + y, -h + z);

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