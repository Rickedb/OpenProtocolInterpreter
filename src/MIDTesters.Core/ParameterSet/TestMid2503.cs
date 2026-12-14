using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenProtocolInterpreter;
using OpenProtocolInterpreter.ParameterSet;

namespace MIDTesters.ParameterSet
{
    [TestClass]
    [TestCategory("ParameterSet")]
    public class TestMid2503 : DefaultMidTests<Mid2503>
    {
        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("ASCII")]
        public void Mid2503Revision1()
        {
            // Package built from the spec layout (MID 2503: password text from byte 21 to the end), not captured from a real controller.
            string package = "00282503001         secret-1";
            var mid = _midInterpreter.Parse<Mid2503>(package);

            Assert.AreEqual(Mid2503.MID, mid.Header.Mid);
            Assert.AreEqual(1, mid.Header.Revision);
            Assert.AreEqual("secret-1", mid.Password);
            AssertEqualPackages(package, mid);
        }

        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("ByteArray")]
        public void Mid2503ByteRevision1()
        {
            string package = "00282503001         secret-1";
            byte[] bytes = GetAsciiBytes(package);
            var mid = _midInterpreter.Parse<Mid2503>(bytes);

            Assert.AreEqual(Mid2503.MID, mid.Header.Mid);
            Assert.AreEqual(1, mid.Header.Revision);
            Assert.AreEqual("secret-1", mid.Password);
            AssertEqualPackages(bytes, mid);
        }

        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("ASCII")]
        public void Mid2503PackParseRoundTrip()
        {
            string package = "00282503001         secret-1";
            string packed = new Mid2503 { Password = "secret-1" }.Pack();
            var parsed = (Mid2503)new Mid2503().Parse(packed);

            Assert.AreEqual(package, packed);
            Assert.AreEqual("secret-1", parsed.Password);
        }

        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("ASCII")]
        public void Mid2503EmptyPasswordRevision1()
        {
            // Header only (length 20): no password defined.
            string package = "00202503001         ";
            var mid = _midInterpreter.Parse<Mid2503>(package);

            Assert.AreEqual(Mid2503.MID, mid.Header.Mid);
            Assert.AreEqual(1, mid.Header.Revision);
            Assert.IsTrue(string.IsNullOrEmpty(mid.Password));
            AssertEqualPackages(package, mid);
        }

        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("ByteArray")]
        public void Mid2503EmptyPasswordByteRevision1()
        {
            string package = "00202503001         ";
            byte[] bytes = GetAsciiBytes(package);
            var mid = _midInterpreter.Parse<Mid2503>(bytes);

            Assert.AreEqual(Mid2503.MID, mid.Header.Mid);
            Assert.AreEqual(1, mid.Header.Revision);
            Assert.IsTrue(string.IsNullOrEmpty(mid.Password));
            AssertEqualPackages(bytes, mid);
        }

        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("ASCII")]
        public void Mid2503EmptyPasswordPackParseRoundTrip()
        {
            string package = "00202503001         ";
            foreach (string password in new[] { string.Empty, null })
            {
                string packed = new Mid2503 { Password = password }.Pack();
                var parsed = (Mid2503)new Mid2503().Parse(packed);

                Assert.AreEqual(package, packed);
                Assert.IsTrue(string.IsNullOrEmpty(parsed.Password));
            }
        }
    }
}
