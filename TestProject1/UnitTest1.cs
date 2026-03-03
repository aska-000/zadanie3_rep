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
            string sentence = "Милый кот мурчит";

            string[] words = sentence.Split(' ');
            string[] res = Logic.SortWords(words);

            string[] exp = { "мурчит", "Милый", "кот" };

            Assert.AreEqual(exp, res);
        }

        [Test]
        public void Test2()
        {
            string sentence = "дело поле роща";

            string[] words = sentence.Split(' ');
            string[] res = Logic.SortWords(words);

            string[] exp = { "дело", "поле", "роща" };

            Assert.AreEqual(exp, res);
        }

        [Test]
        public void Test3()
        {
            string sentence = "Алёна";

            string[] words = sentence.Split(' ');
            string[] res = Logic.SortWords(words);

            string[] exp = { "Алёна" };

            Assert.AreEqual(exp, res);
        }
    }
}
