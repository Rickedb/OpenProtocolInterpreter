using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenProtocolInterpreter;
using OpenProtocolInterpreter.Tool;

namespace MIDTesters.Tool
{
    [TestClass]
    [TestCategory("Tool")]
    public class TestMid0045 : DefaultMidTests<Mid0045>
    {
        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("ASCII")]
        public void Mid0045Revision1()
        {
            string package = "00310045            01402003000";
            var mid = _midInterpreter.Parse<Mid0045>(package);

            Assert.AreEqual(CalibrationUnit.Kpm, mid.CalibrationValueUnit);
            Assert.AreEqual(30.00m, mid.CalibrationValue);
            AssertEqualPackages(package, mid, true);
        }

        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("ByteArray")]
        public void Mid0045ByteRevision1()
        {
            string package = "00310045            01402003000";
            byte[] bytes = GetAsciiBytes(package);
            var mid = _midInterpreter.Parse<Mid0045>(bytes);

            Assert.AreEqual(CalibrationUnit.Kpm, mid.CalibrationValueUnit);
            Assert.AreEqual(30.00m, mid.CalibrationValue);
            AssertEqualPackages(bytes, mid, true);
        }

        [TestMethod]
        [TestCategory("Revision 2"), TestCategory("ASCII")]
        public void Mid0045Revision2()
        {
            string package = "00350045002         014020030000301";
            var mid = _midInterpreter.Parse<Mid0045>(package);

            Assert.AreEqual(typeof(Mid0045), mid.GetType());
            Assert.AreEqual(CalibrationUnit.Kpm, mid.CalibrationValueUnit);
            Assert.AreEqual(30.00m, mid.CalibrationValue);
            Assert.AreEqual(1, mid.ChannelNumber);
            AssertEqualPackages(package, mid);
        }

        [TestMethod]
        [TestCategory("Revision 2"), TestCategory("ByteArray")]
        public void Mid0045ByteRevision2()
        {
            string package = "00350045002         014020030000302";
            byte[] bytes = GetAsciiBytes(package);
            var mid = _midInterpreter.Parse<Mid0045>(bytes);

            Assert.AreEqual(typeof(Mid0045), mid.GetType());
            Assert.AreEqual(CalibrationUnit.Kpm, mid.CalibrationValueUnit);
            Assert.AreEqual(30.00m, mid.CalibrationValue);
            Assert.AreEqual(2, mid.ChannelNumber);
            AssertEqualPackages(bytes, mid);
        }

        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("Pack")]
        public void Mid0045PackRevision1()
        {
            string package = "00310045            01402003000";

            AssertBuildAndParse(package, new Mid0045(1)
            {
                CalibrationValueUnit = CalibrationUnit.Kpm,
                CalibrationValue = 30
            }, true);
        }

        [TestMethod]
        [TestCategory("Revision 2"), TestCategory("Pack")]
        public void Mid0045PackRevision2()
        {
            string package = "00350045002         014020030000301";

            AssertBuildAndParse(package, new Mid0045(2)
            {
                CalibrationValueUnit = CalibrationUnit.Kpm,
                CalibrationValue = 30,
                ChannelNumber = 1
            });
        }

        // Revision 3 packages below are built from the spec layout (Table 90: value x 10 000, 10 ASCII digits); not captured from a controller.
        [TestMethod]
        [TestCategory("Revision 3"), TestCategory("ASCII")]
        public void Mid0045Revision3()
        {
            string package = "00500045003         01102000150030204000001234505" + "1";
            var mid = _midInterpreter.Parse<Mid0045>(package);

            Assert.AreEqual(CalibrationUnit.Nm, mid.CalibrationValueUnit);
            Assert.AreEqual(1.50m, mid.CalibrationValue);
            Assert.AreEqual(2, mid.ChannelNumber);
            Assert.AreEqual(1.2345m, mid.ExtendedCalibrationValue);
            Assert.AreEqual(1, mid.TransducerNumber);
            AssertEqualPackages(package, mid);
        }

        [TestMethod]
        [TestCategory("Revision 3"), TestCategory("ByteArray")]
        public void Mid0045ByteRevision3()
        {
            string package = "00500045003         01102000150030204000001234505" + "1";
            byte[] bytes = GetAsciiBytes(package);
            var mid = _midInterpreter.Parse<Mid0045>(bytes);

            Assert.AreEqual(CalibrationUnit.Nm, mid.CalibrationValueUnit);
            Assert.AreEqual(1.50m, mid.CalibrationValue);
            Assert.AreEqual(2, mid.ChannelNumber);
            Assert.AreEqual(1.2345m, mid.ExtendedCalibrationValue);
            Assert.AreEqual(1, mid.TransducerNumber);
            AssertEqualPackages(bytes, mid);
        }

        [TestMethod]
        [TestCategory("Revision 3"), TestCategory("ASCII")]
        public void Mid0045Revision3LargeExtendedCalibrationValue()
        {
            // 2147483648 / 10 000 does not fit in Int32; max is 999999.9999
            string package = "00500045003         01102000150030204214748364805" + "1";
            var mid = _midInterpreter.Parse<Mid0045>(package);

            Assert.AreEqual(214748.3648m, mid.ExtendedCalibrationValue);
            AssertEqualPackages(package, mid);

            string maxPackage = "00500045003         01102000150030204999999999905" + "1";
            var max = _midInterpreter.Parse<Mid0045>(maxPackage);
            Assert.AreEqual(999999.9999m, max.ExtendedCalibrationValue);
            AssertEqualPackages(maxPackage, max);
        }

        [TestMethod]
        [TestCategory("Revision 3"), TestCategory("Pack")]
        public void Mid0045PackRevision3()
        {
            string package = "00500045003         01102000150030204000001234505" + "1";

            AssertBuildAndParse(package, new Mid0045(3)
            {
                CalibrationValueUnit = CalibrationUnit.Nm,
                CalibrationValue = 1.5m,
                ChannelNumber = 2,
                ExtendedCalibrationValue = 1.2345m,
                TransducerNumber = 1
            });
        }
    }
}
