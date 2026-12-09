using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SimAutomate.Model;

namespace SimAutomate.Tests
{
    [TestClass]
    public class FlowDocumentTests
    {
        [TestMethod]
        public void XmlRoundTrip_KeepsStepsAndNesting()
        {
            var doc = FlowDocument.CreateSample();

            var copy = FlowDocument.FromXml(doc.ToXml());

            Assert.AreEqual(doc.Steps.Count, copy.Steps.Count);
            Assert.AreEqual(doc.ToXml(), copy.ToXml());
            var loop = (ForStep)copy.Steps[2];
            var check = (IfStep)loop.Body[0];
            Assert.AreEqual("i % 2 == 0", check.Condition);
            Assert.IsInstanceOfType(check.Else[0], typeof(ContinueStep));
        }

        [TestMethod]
        public void SaveAndLoad_WritesUtf8FileThatLoadsBack()
        {
            var doc = FlowDocument.CreateSample();
            string path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".xml");
            try
            {
                doc.Save(path);

                StringAssert.Contains(File.ReadAllText(path), "encoding=\"utf-8\"");
                Assert.AreEqual(doc.ToXml(), FlowDocument.Load(path).ToXml());
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void Clone_IsDeepCopy()
        {
            var original = new IfStep { Condition = "x > 1" };
            original.Then.Add(new LogStep { Message = "big" });

            var clone = (IfStep)FlowDocument.Clone(original);
            ((LogStep)clone.Then[0]).Message = "changed";

            Assert.AreNotSame(original, clone);
            Assert.AreEqual("x > 1", clone.Condition);
            Assert.AreEqual("big", ((LogStep)original.Then[0]).Message);
        }

        [TestMethod]
        public void FindOwner_FindsNestedListOrNull()
        {
            var doc = FlowDocument.CreateSample();
            var loop = (ForStep)doc.Steps[2];
            var check = (IfStep)loop.Body[0];
            var inner = check.Then[1];

            Assert.AreSame(doc.Steps, doc.FindOwner(loop));
            Assert.AreSame(check.Then, doc.FindOwner(inner));
            Assert.IsNull(doc.FindOwner(new LogStep()));
        }

        [TestMethod]
        public void ContainsList_ChecksAllDepths()
        {
            var doc = FlowDocument.CreateSample();
            var loop = (ForStep)doc.Steps[2];
            var check = (IfStep)loop.Body[0];

            Assert.IsTrue(FlowDocument.ContainsList(loop, check.Then));
            Assert.IsFalse(FlowDocument.ContainsList(check, loop.Body));
        }
    }
}
