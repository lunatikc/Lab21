namespace Lab21
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }
        

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DocumentForm doc = new DocumentForm();

            doc.MdiParent = this;
            doc.Text = "New Document";

            doc.Show();
        }
        private DocumentForm GetActiveDoc()
        {
            return this.ActiveMdiChild as DocumentForm;
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "RTF files (*.rtf)|*.rtf";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                DocumentForm doc = new DocumentForm();
                doc.MdiParent = this;
                doc.Show();

                doc.Editor.LoadFile(ofd.FileName);
            }
        }

        private void saveToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var doc = GetActiveDoc();
            if (doc == null) return;

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "RTF files (*.rtf)|*.rtf";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                doc.Editor.SaveFile(sfd.FileName);
            }
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var doc = GetActiveDoc();
            if (doc == null) return;

            FontDialog fd = new FontDialog();

            if (fd.ShowDialog() == DialogResult.OK)
            {
                doc.Editor.SelectionFont = fd.Font;
            }
        }

        private void aligmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var doc = GetActiveDoc();
            if (doc == null) return;

            doc.Editor.SelectionAlignment = HorizontalAlignment.Left;
        }

        private void ceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var doc = GetActiveDoc();
            if (doc == null) return;

            doc.Editor.SelectionAlignment = HorizontalAlignment.Center;
        }

        private void rightToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var doc = GetActiveDoc();
            if (doc == null) return;

            doc.Editor.SelectionAlignment = HorizontalAlignment.Right;
        }

        private void lEftToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var doc = GetActiveDoc();
            if (doc == null) return;

            doc.Editor.SelectionAlignment = HorizontalAlignment.Left;
        }

        private void languageToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void SetLanguage(string lang)
        {
            if (lang == "EN")
            {
                newToolStripMenuItem.Text = "File";
                openToolStripMenuItem.Text = "New";
                openfileToolStripMenuItem.Text = "Open";
                saveToolStripMenuItem1.Text = "Save";
                exitToolStripMenuItem.Text = "Exit";

                formatToolStripMenuItem.Text = "Format";
                fontToolStripMenuItem.Text = "Font";
                aligmentToolStripMenuItem.Text = "Alignment";
                leftToolStripMenuItem.Text = "Left";
                centreToolStripMenuItem.Text = "Center";
                rightToolStripMenuItem.Text = "Right";

                languageToolStripMenuItem.Text = "Language";
                englishToolStripMenuItem.Text = "English";
                ukrainianToolStripMenuItem.Text = "Ukrainian";
            }
            else if (lang == "UA")
            {
                newToolStripMenuItem.Text = "Файл";
                openToolStripMenuItem.Text = "Створити";
                openfileToolStripMenuItem.Text = "Відкрити";
                saveToolStripMenuItem1.Text = "Зберегти";
                exitToolStripMenuItem.Text = "Вихід";

                formatToolStripMenuItem.Text = "Формат";
                fontToolStripMenuItem.Text = "Шрифт";
                aligmentToolStripMenuItem.Text = "Вирівнювання";
                leftToolStripMenuItem.Text = "Ліворуч";
                centreToolStripMenuItem.Text = "По центру";
                rightToolStripMenuItem.Text = "Праворуч";

                languageToolStripMenuItem.Text = "Мова";
                englishToolStripMenuItem.Text = "Англійська";
                ukrainianToolStripMenuItem.Text = "Українська";
            }
        }

        private void englishToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetLanguage("EN");
        }

        private void ukrainianToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetLanguage("UA");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SetLanguage("EN");
        }
    }
}
