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

            string[] res = Logic.SortWords(sentence);

            string[] due = { "мурчит", "Милый", "кот" };

            Assert.AreEqual(due, res);
        }

        [Test]
        public void Test2()
        {
            string sentence = "дело поле роща";

            string[] res = Logic.SortWords(sentence);

            string[] due = { "дело", "поле", "роща" };

            Assert.AreEqual(due, res);
        }

        [Test]
        public void Test3()
        {
            string sentence = "Алёна";

            string[] res = Logic.SortWords(sentence);

            string[] due = { "Алёна" };

            Assert.AreEqual(due, res);
        }
    }
}
