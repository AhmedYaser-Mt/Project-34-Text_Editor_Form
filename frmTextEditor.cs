using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_34___Text_Editor_Form__
{
    public partial class frmTextEditor : Form
    {
        public frmTextEditor()
        {
            InitializeComponent();
        }

        private bool IsTextboxEmpty()
        {
            return string.IsNullOrWhiteSpace(txtEditor.Text);
        }

        private void OpenFile()
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string Message = "File at Path " + Environment.NewLine;
                Message += openFileDialog1.FileName + Environment.NewLine;
                Message += "is Opened Successfully!";

                MessageBox.Show(Message, "Successful Operation", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void SaveFile()
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string Message = "File is Successfully Saved at Path " + Environment.NewLine;
                Message += saveFileDialog1.FileName + Environment.NewLine;

                MessageBox.Show(Message, "Successful Operation",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void NewFile()
        {
            if (!IsTextboxEmpty())
            {
                DialogResult Result = MessageBox.Show("Do you want to save changes ?",
                    "Text Editor", MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning, MessageBoxDefaultButton.Button3);

                if (Result == DialogResult.Yes)
                {
                    SaveFile();
                    txtEditor.Clear();
                }
                else if (Result == DialogResult.No)
                {
                    txtEditor.Clear();
                }
            }
        }

        private void NewWindow()
        {
            Form frm = new frmTextEditor();
            frm.Show();
        }

        private void CalculateNumberOfWords()
        {
            string[] SplitedString = txtEditor.Text.Split(' ');

            if (string.IsNullOrWhiteSpace(txtEditor.Text))
            {
                lblWords.Text = "0";
            }
            else if (txtEditor.Text[txtEditor.TextLength - 1] == ' ')
            {
                lblWords.Text = (SplitedString.Length - 1).ToString();
            }
            else
            {
                lblWords.Text = SplitedString.Length.ToString();
            }
        }

        private void UpdateStatusBar()
        {
            lblCharacters.Text = txtEditor.TextLength.ToString();

            CalculateNumberOfWords();
        }

        private void ChangeFont()
        {
            fontDialog1.Font = txtEditor.Font;

            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                txtEditor.Font = fontDialog1.Font;
            }
        }

        private void ChangeForeColor()
        {
            colorDialog1.Color = txtEditor.ForeColor;

            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                txtEditor.ForeColor = colorDialog1.Color;
            }
        }

        private void rb_CheckedChanged(object sender, EventArgs e)
        {
            switch (((RadioButton)sender).Tag)
            {
                case "LTR":
                    txtEditor.RightToLeft = RightToLeft.No;
                    break;

                case "RTL":
                    txtEditor.RightToLeft = RightToLeft.Yes;
                    break;

                case "Left":
                    txtEditor.TextAlign = HorizontalAlignment.Left;
                    break;

                case "Center":
                    txtEditor.TextAlign = HorizontalAlignment.Center;
                    break;

                case "Right":
                    txtEditor.TextAlign = HorizontalAlignment.Right;
                    break;
            }
        }

        private void btn_Click(object sender, EventArgs e)
        {
            switch (((Button)sender).Tag)
            {
                case "Change Font":
                    ChangeFont();
                    break;

                case "Change Fore Color":
                    ChangeForeColor();
                    break;
            }
        }

        private void fontDialog1_Apply(object sender, EventArgs e)
        {
            txtEditor.Font = fontDialog1.Font;
        }

        private void chk_CheckedChanged(object sender, EventArgs e)
        {
            switch (((CheckBox)sender).Tag)
            {
                case "Read Only":
                    txtEditor.ReadOnly = chkReadOnly.Checked;
                    break;
            }
        }

        private void txtEditor_TextChanged(object sender, EventArgs e)
        {
            UpdateStatusBar();
        }

        private void ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            switch (((ToolStripMenuItem)sender).Tag)
            {
                case "Status Bar":
                    panel_StatusBar.Visible = statusBarToolStripMenuItem.Checked;
                    break;

                case "Word Wrap":
                    txtEditor.WordWrap = wordWrapToolStripMenuItem.Checked;
                    break;

                case "Font":
                    ChangeFont();
                    break;

                case "Undo":
                    txtEditor.Undo();
                    break;

                case "Select All":
                    txtEditor.SelectAll();
                    break;

                case "Delete":
                    txtEditor.Clear();
                    break;

                case "Paste":
                    txtEditor.Paste();
                    break;

                case "Copy":
                    txtEditor.Copy();
                    break;

                case "Cut":
                    txtEditor.Cut();
                    break;

                case "Date/Time":
                    txtEditor.Text += " " + DateTime.Now.ToString();
                    break;

                case "New Window":
                    NewWindow();
                    break;

                case "Exit":
                    this.Close();
                    break;

                case "Open":
                    OpenFile();
                    break;

                case "Save As":
                    SaveFile();
                    break;

                case "New":
                    NewFile();
                    break;

                case "Fore Color":
                    ChangeForeColor();
                    break;

                case "Left":
                    txtEditor.TextAlign = HorizontalAlignment.Left;
                    break;

                case "Center":
                    txtEditor.TextAlign = HorizontalAlignment.Center;
                    break;

                case "Right":
                    txtEditor.TextAlign = HorizontalAlignment.Right;
                    break;

                case "RTL":
                    txtEditor.RightToLeft = RightToLeft.Yes;
                    break;

                case "LTR":
                    txtEditor.RightToLeft = RightToLeft.No;
                    break;
            }
        }
    }
}
