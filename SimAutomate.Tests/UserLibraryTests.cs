using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SimAutomate.Model;

namespace SimAutomate.Tests
{
    [TestClass]
    public class UserLibraryTests
    {
        private string _root;

        [TestInitialize]
        public void CreateRoot()
        {
            _root = Path.Combine(Path.GetTempPath(), "SimAutomateTests", Path.GetRandomFileName());
            Directory.CreateDirectory(_root);
        }

        [TestCleanup]
        public void DeleteRoot()
        {
            Directory.Delete(_root, true);
        }

        private string WriteFlow(string dir, string name, string message)
        {
            Directory.CreateDirectory(dir);
            var doc = new FlowDocument();
            doc.Steps.Add(new LogStep { Message = message });
            string path = Path.Combine(dir, name);
            doc.Save(path);
            return path;
        }

        [TestMethod]
        public void DifferentUsers_HaveDifferentFolders()
        {
            var alice = new UserLibrary(_root, "alice");
            var bob = new UserLibrary(_root, "bob");

            Assert.AreNotEqual(alice.FlowsDirectory, bob.FlowsDirectory);
            StringAssert.StartsWith(alice.FlowsDirectory, _root);
        }

        [TestMethod]
        public void LastFlow_IsPerUserAndForgottenWhenFileIsGone()
        {
            var alice = new UserLibrary(_root, "alice");
            var bob = new UserLibrary(_root, "bob");
            alice.EnsureCreated();
            string flow = WriteFlow(alice.FlowsDirectory, "a.xml", "hi");

            Assert.IsNull(alice.LastFlow);
            alice.LastFlow = flow;

            Assert.AreEqual(flow, new UserLibrary(_root, "alice").LastFlow);
            Assert.IsNull(bob.LastFlow);

            File.Delete(flow);
            Assert.IsNull(alice.LastFlow);
        }

        [TestMethod]
        public void ExportThenImport_SharesFlowWithAnotherUser()
        {
            var alice = new UserLibrary(_root, "alice");
            var bob = new UserLibrary(_root, "bob");
            string exported = WriteFlow(Path.Combine(_root, "Shared"), "Report.xml", "from alice");

            string copy = bob.Import(exported);

            Assert.AreEqual(Path.Combine(bob.FlowsDirectory, "Report.xml"), copy);
            Assert.AreEqual("from alice", ((LogStep)FlowDocument.Load(copy).Steps[0]).Message);
            Assert.IsTrue(File.Exists(exported), "the shared file is left as it is");
            Assert.IsFalse(Directory.Exists(alice.FlowsDirectory));
        }

        [TestMethod]
        public void Import_AddsNumberWhenNameIsTaken()
        {
            var bob = new UserLibrary(_root, "bob");
            string shared = WriteFlow(Path.Combine(_root, "Shared"), "Report.xml", "x");

            bob.Import(shared);
            string second = bob.Import(shared);

            Assert.AreEqual("Report (2).xml", Path.GetFileName(second));
        }

        [TestMethod]
        public void Import_RejectsFileThatIsNotAFlow()
        {
            var bob = new UserLibrary(_root, "bob");
            string bad = Path.Combine(_root, "notes.xml");
            File.WriteAllText(bad, "<notes>hello</notes>");

            Assert.ThrowsException<InvalidOperationException>(() => bob.Import(bad));
            Assert.IsFalse(File.Exists(Path.Combine(bob.FlowsDirectory, "notes.xml")));
        }

        [DataTestMethod]
        [DataRow("alice", "alice")]
        [DataRow("山田", "山田")]
        [DataRow("a/b", "a%002Fb")]
        [DataRow("a%002Fb", "a%0025002Fb")]   // '%' itself is escaped, so this cannot clash with "a/b"
        [DataRow("dots.", "dots%002E")]
        [DataRow("CON", "%0043ON")]
        [DataRow("com1.x", "%0063om1.x")]
        public void FolderName_IsSafeAndUnique(string userId, string expected)
        {
            Assert.AreEqual(expected, UserLibrary.FolderName(userId));
        }

        [TestMethod]
        public void FolderName_CanBeCreated()
        {
            foreach (var id in new[] { "a:b*c?", "CON", "trailing ", "x|y<z>" })
            {
                var lib = new UserLibrary(_root, id);
                lib.EnsureCreated();
                Assert.IsTrue(Directory.Exists(lib.FlowsDirectory), id);
            }
        }
    }
}
