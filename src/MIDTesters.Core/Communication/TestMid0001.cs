using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenProtocolInterpreter.Communication;

namespace MIDTesters.Communication
{
    [TestClass]
    [TestCategory("Communication")]
    public class TestMid0001 : DefaultMidTests<Mid0001>
    {
        [TestMethod]
        [TestCategory("ASCII")]
        public void Mid0001AllRevisions()
        {
            var package = "00200001003         ";
            var mid = _midInterpreter.Parse(package);

            Assert.AreEqual(typeof(Mid0001), mid.GetType());
            AssertEqualPackages(package, mid);
        }

        [TestMethod]
        [TestCategory("ByteArray")]
        public void Mid0001AllByteRevisions()
        {
            var package = "00200001003         ";
            byte[] bytes = GetAsciiBytes(package);
            var mid = _midInterpreter.Parse(bytes);

            Assert.AreEqual(typeof(Mid0001), mid.GetType());
            AssertEqualPackages(bytes, mid);
        }

        [TestMethod]
        [TestCategory("Revision 7"), TestCategory("ASCII")]
        public void Mid0001Revision7()
        {
            var package = "00230001007         011";
            var mid = _midInterpreter.Parse<Mid0001>(package);

            Assert.IsTrue(mid.OptionalKeepAlive);
            AssertEqualPackages(package, mid);
        }

        [TestMethod]
        [TestCategory("Revision 7"), TestCategory("ByteArray")]
        public void Mid0001ByteRevision7()
        {
            var package = "00230001007         011";
            byte[] bytes = GetAsciiBytes(package);
            var mid = _midInterpreter.Parse<Mid0001>(bytes);

            Assert.IsTrue(mid.OptionalKeepAlive);
            AssertEqualPackages(bytes, mid);
        }

        [TestMethod]
        [TestCategory("Pack")]
        public void Mid0001PackAllRevisions()
        {
            var package = "00200001003         ";

            AssertBuildAndParse(package, new Mid0001(3));
        }

        [TestMethod]
        [TestCategory("Revision 7"), TestCategory("Pack")]
        public void Mid0001PackRevision7()
        {
            var package = "00230001007         011";

            AssertBuildAndParse(package, new Mid0001(7)
            {
                OptionalKeepAlive = true
            });
        }

        // Packages below are built from the specification (R 2.20.1, table 12), not captured from a controller.
        [TestMethod]
        [TestCategory("Revision 8"), TestCategory("ASCII")]
        public void Mid0001Revision8()
        {
            var package = "00320001008         011021030025";
            var mid = _midInterpreter.Parse<Mid0001>(package);

            Assert.IsTrue(mid.OptionalKeepAlive);
            Assert.IsTrue(mid.OptionalToolLockAtDisconnection);
            Assert.AreEqual(2.5m, mid.OptionalEarlyLock);
            AssertEqualPackages(package, mid);
        }

        [TestMethod]
        [TestCategory("Revision 8"), TestCategory("ByteArray")]
        public void Mid0001ByteRevision8()
        {
            var package = "00320001008         011021030025";
            byte[] bytes = GetAsciiBytes(package);
            var mid = _midInterpreter.Parse<Mid0001>(bytes);

            Assert.IsTrue(mid.OptionalKeepAlive);
            Assert.IsTrue(mid.OptionalToolLockAtDisconnection);
            Assert.AreEqual(2.5m, mid.OptionalEarlyLock);
            AssertEqualPackages(bytes, mid);
        }

        [TestMethod]
        [TestCategory("Revision 8"), TestCategory("ASCII")]
        public void Mid0001Revision8NotUsed()
        {
            var package = "00320001008         010020030000";
            var mid = _midInterpreter.Parse<Mid0001>(package);

            Assert.IsFalse(mid.OptionalKeepAlive);
            Assert.IsFalse(mid.OptionalToolLockAtDisconnection);
            Assert.AreEqual(0m, mid.OptionalEarlyLock);
            AssertEqualPackages(package, mid);
        }

        [TestMethod]
        [TestCategory("Revision 7"), TestCategory("ASCII")]
        public void Mid0001Revision7KeepAliveFalse()
        {
            var package = "00230001007         010";
            var mid = _midInterpreter.Parse<Mid0001>(package);

            Assert.IsFalse(mid.OptionalKeepAlive);
            AssertEqualPackages(package, mid);
        }

        [TestMethod]
        [TestCategory("Revision 8"), TestCategory("Pack")]
        public void Mid0001PackRevision8()
        {
            AssertBuildAndParse("00320001008         011021030025", new Mid0001(8)
            {
                OptionalKeepAlive = true,
                OptionalToolLockAtDisconnection = true,
                OptionalEarlyLock = 2.5m
            });
            AssertBuildAndParse("00320001008         011021030125", new Mid0001(8)
            {
                OptionalKeepAlive = true,
                OptionalToolLockAtDisconnection = true,
                OptionalEarlyLock = 12.5m
            });
        }

        [TestMethod]
        [TestCategory("Revision 8"), TestCategory("ByteArray")]
        public void Mid0001ByteRevision8EarlyLockZeroed()
        {
            var package = "00320001008         010020030000";
            byte[] bytes = GetAsciiBytes(package);
            var mid = _midInterpreter.Parse<Mid0001>(bytes);

            Assert.AreEqual(0m, mid.OptionalEarlyLock);
            AssertEqualPackages(bytes, mid);
        }

        [TestMethod]
        [TestCategory("Revision 8"), TestCategory("ASCII")]
        public void Mid0001Revision8EarlyLockBlank()
        {
            var package = "00320001008         01002003    ";
            var mid = _midInterpreter.Parse<Mid0001>(package);

            Assert.IsFalse(mid.OptionalKeepAlive);
            Assert.IsFalse(mid.OptionalToolLockAtDisconnection);
            Assert.AreEqual(0m, mid.OptionalEarlyLock);
            // A blank field is packed back as zeroes, so the round trip is not byte-identical.
        }

        [TestMethod]
        [TestCategory("Revision 8"), TestCategory("Pack")]
        public void Mid0001PackRevision8EarlyLockZeroed()
        {
            AssertBuildAndParse("00320001008         010020030000", new Mid0001(8)
            {
                OptionalEarlyLock = 0m
            });
        }
    }
}
