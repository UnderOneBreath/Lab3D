using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Lab3D.Models
{
    public class TruncatedPyramid3D : ModelVisual3D
    {
        private static readonly Brush _defaultColor = Brushes.Gray;

        private double _bottomSize = 1.0;
        private double _topSize = 0.4;
        private double _height = 1.0;
        private Point3D _pos = new Point3D(0, 0, 0);
        private Brush _front = _defaultColor;
        private Brush _back = _defaultColor;
        private Brush _top = _defaultColor;
        private Brush _bottom = _defaultColor;
        private Brush _left = _defaultColor;
        private Brush _right = _defaultColor;

        public TruncatedPyramid3D()
        {
            Draw();
        }

        public double BottomSize
        {
            get => _bottomSize;
            set { _bottomSize = value; Draw(); }
        }

        public double TopSize
        {
            get => _topSize;
            set { _topSize = value; Draw(); }
        }

        public double Height
        {
            get => _height;
            set { _height = value; Draw(); }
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
            double bh = _bottomSize / 2;
            double th = _topSize / 2;
            double hh = _height / 2;
            double x = _pos.X;
            double y = _pos.Y;
            double z = _pos.Z;

            Point3D blf = new(-bh + x, -hh + y, bh + z);
            Point3D brf = new(bh + x, -hh + y, bh + z);
            Point3D brb = new(bh + x, -hh + y, -bh + z);
            Point3D blb = new(-bh + x, -hh + y, -bh + z);

            Point3D tlf = new(-th + x, hh + y, th + z);
            Point3D trf = new(th + x, hh + y, th + z);
            Point3D trb = new(th + x, hh + y, -th + z);
            Point3D tlb = new(-th + x, hh + y, -th + z);

            Model3DGroup group = new();

            group.Children.Add(AddFace(blb, brb, brf, blf,
                new DiffuseMaterial(_bottom)));

            group.Children.Add(AddFace(tlf, trf, trb, tlb,
                new DiffuseMaterial(_top)));

            group.Children.Add(AddFace(blf, brf, trf, tlf,
                new DiffuseMaterial(_front)));

            group.Children.Add(AddFace(brb, blb, tlb, trb,
                new DiffuseMaterial(_back)));

            group.Children.Add(AddFace(blb, blf, tlf, tlb,
                new DiffuseMaterial(_left)));

            group.Children.Add(AddFace(brf, brb, trb, trf,
                new DiffuseMaterial(_right)));

            Content = group;
        }
    }
}