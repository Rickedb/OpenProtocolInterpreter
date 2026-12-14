using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenProtocolInterpreter.PLCUserData;

namespace MIDTesters.PLCUserData
{
    [TestClass]
    [TestCategory("PLCUserData")]
    public class TestMid0242 : DefaultMidTests<Mid0242>
    {
        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("ASCII")]
        public void Mid0242Revision1()
        {
            string package = "00430242   1        My identifier less than";
            var mid = _midInterpreter.Parse<Mid0242>(package);

            Assert.IsTrue(mid.Header.NoAckFlag);
            Assert.AreEqual("My identifier less than", mid.UserData);
            AssertEqualPackages(package, mid, true);
        }

        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("ByteArray")]
        public void Mid0242ByteRevision1()
        {
            string package = "00430242   1        My identifier less than";
            byte[] bytes = GetAsciiBytes(package);
            var mid = _midInterpreter.Parse<Mid0242>(bytes);

            Assert.IsTrue(mid.Header.NoAckFlag);
            Assert.AreEqual("My identifier less than", mid.UserData);
            AssertEqualPackages(bytes, mid, true);
        }

        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("Pack")]
        public void Mid0242PackRevision1()
        {
            string package = "00430242   1        My identifier less than";

            AssertBuildAndParse(package, new Mid0242()
            {
                Header = { NoAckFlag = true },
                UserData = "My identifier less than"
            }, true);
        }

        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("Pack")]
        public void Mid0242PackNullUserData()
        {
            string package = "00200242001         ";

            var mid = new Mid0242() {  UserData = null };
            Assert.AreEqual(package, mid.Pack());
            Assert.AreEqual(package.Length, mid.Header.Length);
        }

        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("Pack")]
        public void Mid0242PackBytesNullUserData()
        {
            string package = "00200242001         ";

            var mid = new Mid0242() {  UserData = null };
            CollectionAssert.AreEqual(GetAsciiBytes(package), mid.PackBytes());
        }
    }
}
