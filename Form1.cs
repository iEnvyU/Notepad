using System.Drawing.Text;
using System.IO;
using System.Diagnostics;

namespace Notepad
{
    public partial class Form1 : Form
    {
        private bool isModified = false;
        private string currentFilePath = "";

        private System.Windows.Forms.Timer autoSaveTimer;
        private DateTime lastActivityTime;
        private const int autoSaveMinutes = 5;

        public Form1()
        {
            InitializeComponent();

            lastActivityTime = DateTime.Now;

            autoSaveTimer = new System.Windows.Forms.Timer();
            autoSaveTimer.Interval = 30000; // Check every 30 seconds
            autoSaveTimer.Tick += AutoSaveTimer_Tick;
            autoSaveTimer.Start();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateTitle();
        }

        private void AutoSaveTimer_Tick(object? sender, EventArgs e)
        {
            if (!isModified)
                return;

            if (string.IsNullOrEmpty(currentFilePath))
                return; 

            TimeSpan inactiveTime = DateTime.Now - lastActivityTime;

            if (inactiveTime.TotalMinutes >= autoSaveMinutes)
            {
                try
                {
                    richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.PlainText);
                    isModified = false;
                    UpdateTitle();
                }
                catch
                {
                   
                }
            }
        }

        private void Save()
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveAs();
                return;
            }

            richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.PlainText);
            isModified = false;
            UpdateTitle();
        }

        private void SaveAs()
        {
            using SaveFileDialog saveFileDialog = new SaveFileDialog();

            saveFileDialog.Filter = "Text Files (*.txt)|*.txt";
            saveFileDialog.DefaultExt = "txt";
            saveFileDialog.AddExtension = true;

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = saveFileDialog.FileName;
                richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.PlainText);
                isModified = false;
                UpdateTitle();
            }
        }

        private void UpdateTitle()
        {
            string name = string.IsNullOrEmpty(currentFilePath)
                ? "Untitled"
                : Path.GetFileName(currentFilePath);

            this.Text = isModified
                ? $"{name}* - Notepad"
                : $"{name} - Notepad";
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void SaveFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();

            saveFileDialog.Filter = "Text Files (*.txt)|*.txt";
            saveFileDialog.Title = "Save a Text File";
            saveFileDialog.DefaultExt = "txt";
            saveFileDialog.AddExtension = true;

            Save();
        }

        private void LoadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                openFileDialog.Title = "Open Text File";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = openFileDialog.FileName;

                    richTextBox1.ClearUndo();
                    richTextBox1.Text = File.ReadAllText(currentFilePath);


                    isModified = false;


                    this.Text = Path.GetFileName(currentFilePath) + " - Notepad";
                }
            }
        }

        private void newFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (isModified && richTextBox1.TextLength > 0)
            {
                DialogResult result = MessageBox.Show(
                    "Do you want to save changes?",
                    "New File",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    SaveAs();
                }
                else if (result == DialogResult.Cancel)
                {
                    return;
                }
            }


            richTextBox1.Clear();
            currentFilePath = "";
            isModified = false;
            this.Text = "Untitled - Notepad";
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (isModified)
            {
                DialogResult result = MessageBox.Show(
                    "Do you want to save changes before exiting?",
                    "Exit",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    Save();
                }
                else if (result == DialogResult.Cancel)
                {
                    return;
                }
            }

            Application.Exit();
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Save();
        }

        private void richTextBox1_TextChanged_1(object sender, EventArgs e)
        {
            isModified = true;
            lastActivityTime = DateTime.Now;
            UpdateTitle();
            UpdateUndoRedoButtons();
        }

        private void richTextBox1_SelectionChanged(object sender, EventArgs e)
        {

        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Copy();
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionLength > 0)
            {
                richTextBox1.Cut();
            }
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Clipboard.ContainsText())
            {
                richTextBox1.Paste();
            }
        }

        private void UpdateUndoRedoButtons()
        {
            undoToolStripMenuItem.Enabled = richTextBox1.CanUndo;
            redoToolStripMenuItem.Enabled = richTextBox1.CanRedo;
        }


        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox1.CanUndo)
            {
                richTextBox1.Undo();
                UpdateUndoRedoButtons();
            }
        }

        private void redoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox1.CanRedo)
            {
                richTextBox1.Redo();
                UpdateUndoRedoButtons();
            }
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Open the GitHub page?",
            "About",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Information);

            if (result == DialogResult.Yes)
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://github.com/iEnvyU",
                    UseShellExecute = true
                });
            }
        }
    }
}
