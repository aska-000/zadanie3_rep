using Microsoft.VisualStudio.TestPlatform.TestHost;
using NUnit.Framework;
using zadanie3;

namespace TestProject1
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1()
        {
            string[] sentence = { "Привет", "мир", "программирования" };
            string[] exp = { "программирования", "Привет", "мир" };

            string[] res = Logic.SortWords(sentence);
            Assert.AreEqual(exp, res);
        }

        [Test]
        public void Test2()
        {
            string[] sentence = { "кот", "дом", "лес" };
            string[] exp = { "кот", "дом", "лес" };

            string[] res = Logic.SortWords(sentence);
            Assert.AreEqual(exp, res);
        }

        [Test]
        public void Test3()
        {
            string[] sentence = { "привет" };
            string[] exp = { "привет" };

            string[] res = Logic.SortWords(sentence);
            Assert.AreEqual(exp, res); 
        }
    }
}
