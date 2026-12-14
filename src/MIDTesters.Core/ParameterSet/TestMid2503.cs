using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenProtocolInterpreter;
using OpenProtocolInterpreter.ParameterSet;

namespace MIDTesters.ParameterSet
{
    [TestClass]
    [TestCategory("ParameterSet")]
    public class TestMid2503 : DefaultMidTests<Mid2503>
    {
        // Package built from the layout in the spec (MID 2503: password text from byte 21 to the end),
        // not captured from a real controller.
        private const string Package = "00282503001         secret-1";

        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("ASCII")]
        public void Mid2503Revision1()
        {
            var mid = _midInterpreter.Parse<Mid2503>(Package);

            Assert.AreEqual(Mid2503.MID, mid.Header.Mid);
            Assert.AreEqual(1, mid.Header.Revision);
            Assert.AreEqual("secret-1", mid.Password);
            AssertEqualPackages(Package, mid);
        }

        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("ByteArray")]
        public void Mid2503ByteRevision1()
        {
            byte[] bytes = GetAsciiBytes(Package);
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
            string packed = new Mid2503 { Password = "secret-1" }.Pack();
            var parsed = (Mid2503)new Mid2503().Parse(packed);

            Assert.AreEqual(Package, packed);
            Assert.AreEqual("secret-1", parsed.Password);
        }
    }
}
