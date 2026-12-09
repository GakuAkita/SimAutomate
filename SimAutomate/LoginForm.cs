using System;
using System.Windows.Forms;
using SimAutomate.Localization;

namespace SimAutomate
{
    /// <summary>
    /// Asks for the user ID at startup. There is no password: the app only runs locally,
    /// so the ID says who is working but does not protect anything.
    /// </summary>
    public partial class LoginForm : Form
    {
        /// <summary>Builds the dialog in the current language, with the last used ID filled in.</summary>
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

        /// <summary>The entered user ID, without surrounding spaces.</summary>
        public string UserId { get { return txtUserId.Text.Trim(); } }

        /// <summary>Allows logging in only when an ID has been entered.</summary>
        private void UpdateLoginButton() { btnLogin.Enabled = UserId.Length > 0; }

        /// <summary>Updates the Log in button while typing.</summary>
        private void txtUserId_TextChanged(object sender, EventArgs e) { UpdateLoginButton(); }

        /// <summary>Remembers the ID for the next start and closes the dialog.</summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.LastUserId = UserId;
            Properties.Settings.Default.Save();
            DialogResult = DialogResult.OK;
        }
    }
}
