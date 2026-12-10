using System;
using System.IO;
using System.Linq;
using System.Text;

namespace SimAutomate.Model
{
    /// <summary>
    /// The flows that belong to one user ID: a folder per user, by default under
    /// %AppData%\SimAutomate\Users\[user ID]\Flows. Each ID on this PC sees only its own flows;
    /// flows are shared between users by exporting a file and importing it.
    /// <para>
    /// 1 つのユーザー ID に属するフロー。ユーザーごとのフォルダーで、既定では
    /// %AppData%\SimAutomate\Users\[ユーザー ID]\Flows に置く。この PC の各 ID は自分のフローだけを見る。
    /// ユーザー間でフローを共有するには、ファイルにエクスポートしてインポートする。
    /// </para>
    /// </summary>
    public class UserLibrary
    {
        private const string LastFlowFile = "last-flow.txt";

        private static readonly string[] DeviceNames =
            { "CON", "PRN", "AUX", "NUL",
              "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
              "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9" };

        /// <summary>
        /// Uses root\Users\[user ID] as the user's folder. root is normally the app's AppData folder.
        /// <para>root\Users\[ユーザー ID] をユーザーのフォルダーとして使う。root は通常アプリの AppData フォルダー。</para>
        /// </summary>
        public UserLibrary(string root, string userId)
        {
            if (string.IsNullOrWhiteSpace(userId)) throw new ArgumentException("A user ID is required.", "userId");
            UserId = userId;
            UserDirectory = Path.Combine(root, "Users", FolderName(userId));
            FlowsDirectory = Path.Combine(UserDirectory, "Flows");
        }

        /// <summary>
        /// The library of a user in %AppData%\SimAutomate.
        /// <para>%AppData%\SimAutomate にあるユーザーのライブラリ。</para>
        /// </summary>
        public static UserLibrary ForUser(string userId)
        {
            string root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SimAutomate");
            return new UserLibrary(root, userId);
        }

        public string UserId { get; private set; }

        /// <summary>
        /// The user's own folder; holds the Flows folder and the user's state.
        /// <para>ユーザー自身のフォルダー。Flows フォルダーとユーザーの状態を保持する。</para>
        /// </summary>
        public string UserDirectory { get; private set; }

        /// <summary>
        /// Where the user's flows are saved. Created by EnsureCreated.
        /// <para>ユーザーのフローの保存先。EnsureCreated で作成される。</para>
        /// </summary>
        public string FlowsDirectory { get; private set; }

        /// <summary>
        /// Creates the user's folders if they do not exist yet.
        /// <para>ユーザーのフォルダーがまだなければ作成する。</para>
        /// </summary>
        public void EnsureCreated()
        {
            Directory.CreateDirectory(FlowsDirectory);
        }

        /// <summary>
        /// The flow file the user had open last, or null if none was recorded or the file is gone.
        /// Setting null forgets it.
        /// <para>
        /// ユーザーが最後に開いていたフローファイル。記録がないか、ファイルがなくなっていれば null。
        /// null を設定すると記録を消す。
        /// </para>
        /// </summary>
        public string LastFlow
        {
            get
            {
                string file = Path.Combine(UserDirectory, LastFlowFile);
                if (!File.Exists(file)) return null;
                string path = File.ReadAllText(file, Encoding.UTF8).Trim();
                return path.Length > 0 && File.Exists(path) ? path : null;
            }
            set
            {
                Directory.CreateDirectory(UserDirectory);
                string file = Path.Combine(UserDirectory, LastFlowFile);
                if (value == null) File.Delete(file);
                else File.WriteAllText(file, value, Encoding.UTF8);
            }
        }

        /// <summary>
        /// Copies a flow file (for example one exported by another user) into this user's library and returns the copy's path.
        /// The file is read first, so a file that is not a flow is rejected and nothing is copied.
        /// If the name is taken, " (2)", " (3)" ... is added.
        /// <para>
        /// フローファイル（例えば他のユーザーがエクスポートしたもの）をこのユーザーのライブラリにコピーし、コピー先のパスを返す。
        /// 先にファイルを読み込むので、フローでないファイルは拒否され、何もコピーされない。
        /// 名前が使われていれば " (2)"、" (3)" ... を付ける。
        /// </para>
        /// </summary>
        public string Import(string sourcePath)
        {
            var doc = FlowDocument.Load(sourcePath);
            EnsureCreated();
            string target = UniquePath(Path.GetFileNameWithoutExtension(sourcePath));
            doc.Save(target);
            return target;
        }

        /// <summary>
        /// A path in the Flows folder for the name that no file uses yet.
        /// <para>Flows フォルダー内の、その名前に対応する、まだどのファイルも使っていないパス。</para>
        /// </summary>
        private string UniquePath(string name)
        {
            string path = Path.Combine(FlowsDirectory, name + ".xml");
            for (int n = 2; File.Exists(path); n++)
                path = Path.Combine(FlowsDirectory, name + " (" + n + ").xml");
            return path;
        }

        /// <summary>
        /// Turns a user ID into a folder name that Windows accepts and that no other ID maps to:
        /// characters not allowed in file names, '%', a trailing dot or space, and the first letter
        /// of device names such as CON are written as %XXXX (the character code in hex).
        /// IDs that differ only in upper/lower case share a folder, as Windows file names ignore case.
        /// <para>
        /// ユーザー ID を、Windows が受け付け、他のどの ID とも重ならないフォルダー名に変換する:
        /// ファイル名に使えない文字、'%'、末尾のドットや空白、CON などのデバイス名の先頭の文字は
        /// %XXXX（文字コードの 16 進数）と書く。
        /// 大文字と小文字だけが異なる ID は、Windows のファイル名が大文字小文字を区別しないため同じフォルダーを共有する。
        /// </para>
        /// </summary>
        public static string FolderName(string userId)
        {
            var invalid = Path.GetInvalidFileNameChars();
            var sb = new StringBuilder();
            for (int i = 0; i < userId.Length; i++)
            {
                char c = userId[i];
                bool last = i == userId.Length - 1;
                bool escape = c == '%' || invalid.Contains(c) || (last && (c == '.' || c == ' '));
                if (i == 0 && IsDeviceName(userId)) escape = true;
                if (escape) sb.Append('%').Append(((int)c).ToString("X4"));
                else sb.Append(c);
            }
            return sb.ToString();
        }

        /// <summary>
        /// True for names Windows reserves for devices, like CON or COM1.txt.
        /// <para>CON や COM1.txt など、Windows がデバイス用に予約している名前なら true。</para>
        /// </summary>
        private static bool IsDeviceName(string name)
        {
            string stem = name.Split('.')[0].TrimEnd(' ');
            return DeviceNames.Contains(stem, StringComparer.OrdinalIgnoreCase);
        }
    }
}
