using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenProtocolInterpreter.PLCUserData;

namespace MIDTesters.PLCUserData
{
    [TestClass]
    [TestCategory("PLCUserData")]
    public class TestMid0240 : DefaultMidTests<Mid0240>
    {
        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("ASCII")]
        public void Mid0240Revision1()
        {
            string package = "00470240            My identifier less than 200";
            var mid = _midInterpreter.Parse<Mid0240>(package);

            Assert.AreEqual("My identifier less than 200", mid.UserData);
            AssertEqualPackages(package, mid, true);
        }

        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("ByteArray")]
        public void Mid0240ByteRevision1()
        {
            string package = "00470240            My identifier less than 200";
            byte[] bytes = GetAsciiBytes(package);
            var mid = _midInterpreter.Parse<Mid0240>(bytes);
            
            Assert.AreEqual("My identifier less than 200", mid.UserData);
            AssertEqualPackages(bytes, mid, true);
        }

        [TestMethod]
        public void Mid0240ShouldTrucanteUserData()
        {
            string userData = "the phrase the quick brown fox jumps over the lazy dog should test all the letter keys in your keyboard ";
            userData += userData; //double it to get 208 characters

            var mid0240 = new Mid0240() { UserData = userData };
            Assert.AreEqual(208, mid0240.UserData.Length);
            Assert.IsTrue(mid0240.Pack().Length == 220);
        }

        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("Pack")]
        public void Mid0240PackRevision1()
        {
            string package = "00470240            My identifier less than 200";

            AssertBuildAndParse(package, new Mid0240()
            {
                UserData = "My identifier less than 200"
            }, true);
        }

        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("Pack")]
        public void Mid0240PackNullUserData()
        {
            string package = "00200240001         ";

            var mid = new Mid0240() {  UserData = null };
            Assert.AreEqual(package, mid.Pack());
            Assert.AreEqual(package.Length, mid.Header.Length);
        }

        [TestMethod]
        [TestCategory("Revision 1"), TestCategory("Pack")]
        public void Mid0240PackBytesNullUserData()
        {
            string package = "00200240001         ";

            var mid = new Mid0240() {  UserData = null };
            CollectionAssert.AreEqual(GetAsciiBytes(package), mid.PackBytes());
        }
    }
}
