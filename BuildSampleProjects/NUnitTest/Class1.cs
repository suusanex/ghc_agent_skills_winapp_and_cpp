using NUnit.Framework;
using CSharpApp;
using CppCliLib;

namespace NUnitTest
{
    [TestFixture]
    public class Class1
    {
        // CSharpApp のテスト
        [Test]
        public void TestCSharpMultiply()
        {
            var csApp = new CSharpApp.Class1();
            int result = csApp.Multiply(3, 4);
            Assert.That(result, Is.EqualTo(12));
        }

        [Test]
        public void TestCSharpToUpperCase()
        {
            var csApp = new CSharpApp.Class1();
            string result = csApp.ToUpperCase("hello");
            Assert.That(result, Is.EqualTo("HELLO"));
        }

        [Test]
        public void TestCSharpToUpperCaseWithNull()
        {
            var csApp = new CSharpApp.Class1();
            string result = csApp.ToUpperCase(null);
            Assert.That(result, Is.EqualTo(string.Empty));
        }

        // CppCliLib のテスト
        [Test]
        public void TestCppCliAdd()
        {
            var cppObj = new CppCliLib.Class1();
            int result = cppObj.Add(5, 7);
            Assert.That(result, Is.EqualTo(12));
        }

        [Test]
        public void TestCppCliConcatenate()
        {
            var cppObj = new CppCliLib.Class1();
            string result = cppObj.Concatenate("Hello", "World");
            Assert.That(result, Is.EqualTo("HelloWorld"));
        }

        [Test]
        public void TestCppCliAddNegativeNumbers()
        {
            var cppObj = new CppCliLib.Class1();
            int result = cppObj.Add(-5, 3);
            Assert.That(result, Is.EqualTo(-2));
        }
    }
}
