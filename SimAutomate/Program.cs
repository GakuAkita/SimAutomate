using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using SimAutomate.Localization;

namespace SimAutomate
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point: sets the language, asks for the user ID, then opens the main window.
        /// Logging out of the main window shows the login again; cancelling the login exits the app.
        /// <para>
        /// メインのエントリポイント: 言語を設定し、ユーザー ID を尋ねてから、メインウィンドウを開く。
        /// メインウィンドウからログアウトすると再びログインを表示する。ログインをキャンセルするとアプリを終了する。
        /// </para>
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string lang = Properties.Settings.Default.Language;
            L.SetLanguage(string.IsNullOrEmpty(lang) ? L.DefaultCode() : lang);

            while (true)
            {
                string userId;
                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) return;
                    userId = login.UserId;
                }
                using (var main = new MainForm(userId))
                {
                    Application.Run(main);
                    if (!main.LoggedOut) return;
                }
            }
        }
    }
}
