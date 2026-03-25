using System;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Lab3D.Models
{
    public class House3D : ModelVisual3D
    {
        private static readonly Brush _defaultWall = Brushes.BurlyWood;
        private static readonly Brush _defaultRoof = Brushes.Brown;
        private static readonly Brush _defaultDoor = Brushes.SaddleBrown;

        private double _width = 1.2;
        private double _height = 0.8;
        private double _depth = 1.0;
        private double _roofHeight = 0.5;
        private Point3D _pos = new Point3D(0, 0, 0);
        private Brush _wallBrush = _defaultWall;
        private Brush _roofBrush = _defaultRoof;
        private Brush _doorBrush = _defaultDoor;

        public House3D()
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

        public double RoofHeight
        {
            get => _roofHeight;
            set { _roofHeight = value; Draw(); }
        }

        public Point3D Position
        {
            get => _pos;
            set { _pos = value; Draw(); }
        }

        public Brush WallBrush
        {
            get => _wallBrush;
            set { _wallBrush = value; Draw(); }
        }

        public Brush RoofBrush
        {
            get => _roofBrush;
            set { _roofBrush = value; Draw(); }
        }

        public Brush DoorBrush
        {
            get => _doorBrush;
            set { _doorBrush = value; Draw(); }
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
            double w = _width / 2;
            double h = _height;
            double d = _depth / 2;
            double rh = _roofHeight;
            double x = _pos.X;
            double y = _pos.Y;
            double z = _pos.Z;

            Point3D blf = new(-w + x, y, d + z);
            Point3D brf = new(w + x, y, d + z);
            Point3D brb = new(w + x, y, -d + z);
            Point3D blb = new(-w + x, y, -d + z);

            Point3D tlf = new(-w + x, h + y, d + z);
            Point3D trf = new(w + x, h + y, d + z);
            Point3D trb = new(w + x, h + y, -d + z);
            Point3D tlb = new(-w + x, h + y, -d + z);

            Point3D roofFront = new(0 + x, h + rh + y, d + z);
            Point3D roofBack = new(0 + x, h + rh + y, -d + z);

            double doorW = _width * 0.15;
            double doorH = _height * 0.5;
            Point3D dl = new(-doorW + x, y, d + z + 0.001);
            Point3D dr = new(doorW + x, y, d + z + 0.001);
            Point3D drt = new(doorW + x, doorH + y, d + z + 0.001);
            Point3D dlt = new(-doorW + x, doorH + y, d + z + 0.001);

            Model3DGroup group = new();
            DiffuseMaterial wallMat = new(_wallBrush);
            DiffuseMaterial roofMat = new(_roofBrush);
            DiffuseMaterial doorMat = new(_doorBrush);

            group.Children.Add(AddQuad(blf, brf, trf, tlf, wallMat));
            group.Children.Add(AddQuad(brb, blb, tlb, trb, wallMat));
            group.Children.Add(AddQuad(blb, blf, tlf, tlb, wallMat));
            group.Children.Add(AddQuad(brf, brb, trb, trf, wallMat));
            group.Children.Add(AddQuad(blb, brb, brf, blf, wallMat));

            group.Children.Add(AddQuad(tlf, roofFront, roofBack, tlb, roofMat));
            group.Children.Add(AddQuad(roofFront, trf, trb, roofBack, roofMat));

            group.Children.Add(AddTriangle(tlf, trf, roofFront, roofMat));
            group.Children.Add(AddTriangle(trb, tlb, roofBack, roofMat));

            group.Children.Add(AddQuad(dl, dr, drt, dlt, doorMat));

            Content = group;
        }
    }
}