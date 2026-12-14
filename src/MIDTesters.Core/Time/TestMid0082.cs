using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenProtocolInterpreter;
using OpenProtocolInterpreter.Time;
using System;

namespace MIDTesters.Time
{
    [TestClass]
    [TestCategory("Time")]
    public class TestMid0082 : DefaultMidTests<Mid0082>
    {
        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("ASCII")]
        public void Mid0082Revision1()
        {
            string pack = @"00390082            2017-12-01:20:12:45";
            var mid = _midInterpreter.Parse<Mid0082>(pack);

            Assert.AreEqual(new DateTime(2017, 12, 1, 20, 12, 45), mid.Time);
            AssertEqualPackages(pack, mid, true);
        }

        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("ByteArray")]
        public void Mid0082ByteRevision1()
        {
            string package = @"00390082            2017-12-01:20:12:45";
            byte[] bytes = GetAsciiBytes(package);
            var mid = _midInterpreter.Parse<Mid0082>(bytes);

            Assert.AreEqual(new DateTime(2017, 12, 1, 20, 12, 45), mid.Time);
            AssertEqualPackages(bytes, mid, true);
        }

        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("Pack")]
        public void Mid0082PackRevision1()
        {
            string package = "00390082            2017-12-01:20:12:45";

            AssertBuildAndParse(package, new Mid0082()
            {
                Time = new DateTime(2017, 12, 1, 20, 12, 45)
            }, true);
        }

        [TestMethod]
        public void Mid0082IsAnsweredByMid0005()
        {
            var mid = new Mid0082() { Time = new DateTime(2017, 12, 1, 20, 12, 45) };

            Assert.IsInstanceOfType<IAcceptableCommand>(mid);
            var mid0005 = mid.GetAcceptCommand();
            Assert.AreEqual(Mid0082.MID, mid0005.MidAccepted);
        }
    }
}
