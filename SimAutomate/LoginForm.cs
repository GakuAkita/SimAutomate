using System;
using System.Windows.Forms;
using SimAutomate.Localization;

namespace SimAutomate
{
    /// <summary>
    /// Asks for the user ID at startup. There is no password: the app only runs locally,
    /// so the ID says who is working but does not protect anything.
    /// <para>
    /// 起動時にユーザー ID を尋ねる。パスワードはない。アプリはローカルでのみ動作するため、
    /// ID は作業者を示すだけで、何かを保護するものではない。
    /// </para>
    /// </summary>
    public partial class LoginForm : Form
    {
        /// <summary>
        /// Builds the dialog in the current language, with the last used ID filled in.
        /// <para>現在の言語でダイアログを作成し、前回使った ID を入力しておく。</para>
        /// </summary>
        public LoginForm()
        {
            InitializeComponent();
            MainForm.SwapFonts(this, MainForm.UiFontFamily());
            Text = L.T("Login_Title");
            lblUserId.Text = L.T("UI_lblUserId");
            btnLogin.Text = L.T("UI_btnLogin");
            btnCancel.Text = L.T("UI_btnCancel");
            txtUserId.Text = Properties.Settings.Default.LastUserId;
            txtUserId.SelectAll();
            UpdateLoginButton();
        }

        /// <summary>
        /// The entered user ID, without surrounding spaces.
        /// <para>入力されたユーザー ID（前後の空白は除く）。</para>
        /// </summary>
        public string UserId { get { return txtUserId.Text.Trim(); } }

        /// <summary>
        /// Allows logging in only when an ID has been entered.
        /// <para>ID が入力されているときだけログインできるようにする。</para>
        /// </summary>
        private void UpdateLoginButton() { btnLogin.Enabled = UserId.Length > 0; }

        /// <summary>
        /// Updates the Log in button while typing.
        /// <para>入力中にログインボタンの状態を更新する。</para>
        /// </summary>
        private void txtUserId_TextChanged(object sender, EventArgs e) { UpdateLoginButton(); }

        /// <summary>
        /// Remembers the ID for the next start and closes the dialog.
        /// <para>次回の起動のために ID を記憶し、ダイアログを閉じる。</para>
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.LastUserId = UserId;
            Properties.Settings.Default.Save();
            DialogResult = DialogResult.OK;
        }
    }
}
