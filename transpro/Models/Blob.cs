using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Transpro.Models
{

    public class Blob
    {
        private byte[] image;		// blobs image
        private Point location;	// blobs location
        private readonly byte[] owner;		// image containing the blob
        public bool[,] BlobArray;
        public int width;
        public int height;
        public double Elongation;
        public double Density;
        public int Right;
        public int Bottom;
        public int X;
        public int Y;
        public int ID = 0;
        public Blob Previous;
        //public List<SURFFeature> SURFFeatures;
        //public List<ImageFeature<float>> Features;
        public float[] Descriptor;



        // Image property
        public byte[] Image
        {
            get { return image; }
            set { image = value; }
        }
        // Location property
        public Point Location
        {
            get { return location; }
            set { location = value; }
        }
        // Owner property
        public byte[] Owner
        {
            get { return owner; }
        }

        // Constructor

        public Blob(byte[] image, Point location, int height, int width)
        {
            this.image = image;
            this.location = location;
            this.height = height;
            this.width = width;
            this.ID++;
            this.Right = (int)this.location.X + this.width - 1;
            this.Bottom = (int)this.location.Y + this.height - 1;
            this.X = (int)this.location.X;
            this.Y = (int)this.location.Y;
        }
        public Blob(byte[] image, Point location, byte[] owner, int height, int width)
        {
            this.image = image;
            this.location = location;
            this.owner = owner;
            this.height = height;
            this.width = width;
            this.ID++;
            this.Right = (int)this.location.X + this.width - 1;
            this.Bottom = (int)this.location.Y + this.height - 1;
            this.X = (int)this.location.X;
            this.Y = (int)this.location.Y;
        }

        public Blob(bool[,] BlobArray, Point location, int height, int width)
        {
            this.BlobArray = BlobArray;
            this.location = location;
            this.height = height;
            this.width = width;
            this.ID++;
            this.Right = (int)this.location.X + this.width - 1;
            this.Bottom = (int)this.location.Y + this.height - 1;
            this.X = (int)this.location.X;
            this.Y = (int)this.location.Y;
        }

        public Blob(Point location, int height, int width)
        {
            this.location = location;
            this.height = height;
            this.width = width;
            this.Right = (int)this.location.X + this.width - 1;
            this.Bottom = (int)this.location.Y + this.height - 1;
            this.X = (int)this.location.X;
            this.Y = (int)this.location.Y;
            this.ID++;
        }

        public Blob(Point location, int height, int width, Blob PreviousBlob)
        {
            this.location = location;
            this.height = height;
            this.width = width;
            this.Right = (int)this.location.X + this.width - 1;
            this.Bottom = (int)this.location.Y + this.height - 1;
            this.X = (int)this.location.X;
            this.Y = (int)this.location.Y;
            this.ID++;
            this.Previous = PreviousBlob;
        }

        public Blob(int X, int Y, int Right, int Bottom)
        {
            this.location = new Point(X, Y);
            this.width = Right - X + 1;
            this.height = Bottom - Y + 1;
            this.Right = Right;
            this.Bottom = Bottom;
            this.X = X;
            this.Y = Y;
            this.ID++;
        }

        public Blob()
        {
            this.ID++;
        }

    }

}
