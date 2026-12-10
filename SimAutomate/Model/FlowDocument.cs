using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using SimAutomate.Localization;

namespace SimAutomate.Model
{
    /// <summary>
    /// A whole user-defined sequence. Saved as XML (*.xml).
    /// <para>ユーザーが定義した一連の処理全体。XML（*.xml）として保存する。</para>
    /// </summary>
    [XmlRoot("Flow")]
    public class FlowDocument
    {
        private static readonly XmlSerializer Serializer = new XmlSerializer(typeof(FlowDocument));

        /// <summary>
        /// Creates an empty flow.
        /// <para>空のフローを作成する。</para>
        /// </summary>
        public FlowDocument() { Steps = new List<Step>(); }

        public List<Step> Steps { get; set; }

        /// <summary>
        /// Converts the flow to XML. Also used for undo snapshots and to detect changes.
        /// <para>フローを XML に変換する。元に戻す用のスナップショットや変更の検出にも使う。</para>
        /// </summary>
        public string ToXml()
        {
            var sb = new StringBuilder();
            using (var w = XmlWriter.Create(sb, new XmlWriterSettings { Indent = true }))
                Serializer.Serialize(w, this);
            return sb.ToString();
        }

        /// <summary>
        /// Creates a flow from the XML made by ToXml.
        /// <para>ToXml が作成した XML からフローを作成する。</para>
        /// </summary>
        public static FlowDocument FromXml(string xml)
        {
            using (var r = new StringReader(xml))
                return (FlowDocument)Serializer.Deserialize(r);
        }

        /// <summary>
        /// Writes the flow to a file as UTF-8 XML.
        /// <para>フローを UTF-8 の XML としてファイルに書き込む。</para>
        /// </summary>
        public void Save(string path)
        {
            // Serialized to bytes, not with ToXml: a string would declare utf-16 and other XML tools would reject the file.
            // ToXml ではなくバイト列にシリアル化する。文字列だと utf-16 と宣言され、他の XML ツールがファイルを受け付けなくなる。
            using (var ms = new MemoryStream())
            {
                using (var w = XmlWriter.Create(ms, new XmlWriterSettings { Indent = true, Encoding = Encoding.UTF8 }))
                    Serializer.Serialize(w, this);
                File.WriteAllBytes(path, ms.ToArray());
            }
        }

        /// <summary>
        /// Reads a flow from a file.
        /// <para>ファイルからフローを読み込む。</para>
        /// </summary>
        public static FlowDocument Load(string path)
        {
            return FromXml(File.ReadAllText(path));
        }

        /// <summary>
        /// Deep copy of a step, including its nested steps.
        /// <para>入れ子のステップを含む、ステップのディープコピー。</para>
        /// </summary>
        public static Step Clone(Step step)
        {
            var doc = new FlowDocument();
            doc.Steps.Add(step);
            return FromXml(doc.ToXml()).Steps[0];
        }

        /// <summary>
        /// Finds the list that directly contains the step.
        /// <para>ステップを直接含むリストを探す。</para>
        /// </summary>
        public List<Step> FindOwner(Step step)
        {
            return FindOwner(Steps, step);
        }

        /// <summary>
        /// Searches a list and its nested lists for the one containing the step; null if not found.
        /// <para>リストとその入れ子のリストから、ステップを含むリストを探す。見つからなければ null。</para>
        /// </summary>
        private static List<Step> FindOwner(List<Step> list, Step step)
        {
            if (list.Contains(step)) return list;
            foreach (var s in list)
                foreach (var child in s.ChildLists())
                {
                    var found = FindOwner(child, step);
                    if (found != null) return found;
                }
            return null;
        }

        /// <summary>
        /// True if list is one of the step's nested lists (at any depth).
        /// <para>list がステップの入れ子のリストのいずれか（深さは問わない）なら true。</para>
        /// </summary>
        public static bool ContainsList(Step step, List<Step> list)
        {
            foreach (var child in step.ChildLists())
            {
                if (child == list) return true;
                foreach (var s in child)
                    if (ContainsList(s, list)) return true;
            }
            return false;
        }

        /// <summary>
        /// Creates the example flow shown at startup, with texts in the current language.
        /// <para>起動時に表示するサンプルフローを、現在の言語の文字列で作成する。</para>
        /// </summary>
        public static FlowDocument CreateSample()
        {
            var doc = new FlowDocument();
            doc.Steps.Add(new LogStep { Message = L.T("Sample_Start") });
            doc.Steps.Add(new SetVariableStep { VariableName = "total", Value = "0" });

            var loop = new ForStep { VariableName = "i", From = "1", To = "10", Increment = "1", Comment = L.T("Sample_ForComment") };
            var check = new IfStep { Condition = "i % 2 == 0" };
            check.Then.Add(new SetVariableStep { VariableName = "total", Value = "total + i" });
            check.Then.Add(new LogStep { Message = L.T("Sample_Even") });
            check.Else.Add(new ContinueStep());
            loop.Body.Add(check);
            doc.Steps.Add(loop);

            doc.Steps.Add(new SetVariableStep { VariableName = "n", Value = "1" });
            var w = new WhileStep { Condition = "true", Comment = L.T("Sample_WhileComment") };
            w.Body.Add(new SetVariableStep { VariableName = "n", Value = "n * 2" });
            var stop = new IfStep { Condition = "n > 100" };
            stop.Then.Add(new BreakStep());
            w.Body.Add(stop);
            w.Body.Add(new LogStep { Message = L.T("Sample_N") });
            doc.Steps.Add(w);

            doc.Steps.Add(new MessageStep { Message = L.T("Sample_Done") });
            return doc;
        }
    }
}
