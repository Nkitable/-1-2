using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lab1_Var2;

namespace Lab1_variant2
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestFullMinutes_550_Returns9()
        {
            int n = 550;
            int expected = 9;

            int actual = Program.GetFullMinutes(n);

            Assert.AreEqual(expected, actual);
        }
    }
}