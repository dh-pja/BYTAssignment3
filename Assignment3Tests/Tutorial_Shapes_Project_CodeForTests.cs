using Tut2_s20123;

namespace Assignment3Tests
{
    public class Tests
    {
        private readonly IShape sphere = new Sphere(5);
        private readonly IShape cylinder = new Cylinder(3, 7);
        private readonly IShape rectangle = new Rectangle(4, 8);
        private readonly IShape cube = new Cube(4);
        

        [Test]
        public void TestSphereCalculateArea()
        {
            Assert.That(sphere.CalculateArea(), Is.EqualTo(314.159).Within(0.001));
        }

        [Test]
        public void TestSphereCalculateVolume()
        {
            Assert.That(sphere.CalculateVolume(), Is.EqualTo(523.598).Within(0.001));
        }

        [Test]
        public void TestCylinderCalculateArea()
        {
            Assert.That(cylinder.CalculateArea(), Is.EqualTo(188.496).Within(0.001));
        }
        
        [Test]
        public void TestCylinderCalculateVolume()
        {
            Assert.That(cylinder.CalculateVolume(), Is.EqualTo(197.920).Within(0.001));
        }
        
        [Test]
        public void TestRectangleCalculateArea()
        {
            Assert.That(rectangle.CalculateArea(), Is.EqualTo(32));
        }

        [Test]
        public void TestRectangleCalculateVolume()
        {
            Assert.That(rectangle.CalculateVolume(), Is.EqualTo(0));
        }

        [Test]
        public void TestCubeCalculateArea()
        {
            Assert.That(cube.CalculateArea(), Is.EqualTo(96));
        }

        [Test]
        public void TestCubeCalculateVolume()
        {
            Assert.That(cube.CalculateVolume(), Is.EqualTo(64));
        }

        [Test]
        public void TestSphereNegativeRadius()
        {
            Assert.Throws<ArgumentException>(() => new Sphere(-5));
        }

        [Test]
        public void TestCylinderNegativeDimensions()
        {
            Assert.Throws<ArgumentException>(() => new Cylinder(-3, 7));
            Assert.Throws<ArgumentException>(() => new Cylinder(3, -7));
        }

        [Test]
        public void TestRectangleNegativeDimensions()
        {
            Assert.Throws<ArgumentException>(() => new Rectangle(-4, 8));
            Assert.Throws<ArgumentException>(() => new Rectangle(4, -8));
        }

        [Test]
        public void TestCubeNegativeSide()
        {
            Assert.Throws<ArgumentException>(() => new Cube(-4));
        }

        [Test]
        public void TestSphereZeroRadius()
        {
            IShape zeroSphere = new Sphere(0);
            Assert.That(zeroSphere.CalculateArea(), Is.EqualTo(0));
            Assert.That(zeroSphere.CalculateVolume(), Is.EqualTo(0));
        }

        [Test]
        public void TestCylinderZeroDimensions()
        {
            IShape zeroCylinder = new Cylinder(0, 0);
            Assert.That(zeroCylinder.CalculateArea(), Is.EqualTo(0));
            Assert.That(zeroCylinder.CalculateVolume(), Is.EqualTo(0));
        }

        [Test]
        public void TestRectangleZeroDimensions()
        {
            IShape zeroRectangle = new Rectangle(0, 0);
            Assert.That(zeroRectangle.CalculateArea(), Is.EqualTo(0));
            Assert.That(zeroRectangle.CalculateVolume(), Is.EqualTo(0));
        }

        [Test]
        public void TestCubeZeroSide()
        {
            IShape zeroCube = new Cube(0);
            Assert.That(zeroCube.CalculateArea(), Is.EqualTo(0));
            Assert.That(zeroCube.CalculateVolume(), Is.EqualTo(0));
        }
    }
}