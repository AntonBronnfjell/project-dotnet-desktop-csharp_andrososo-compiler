using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Compiler
{
    public partial class Compiler : Form
    {
        public Compiler()
        {
            InitializeComponent();
        }

        #region Form Events

        private void Compiler_Load(object sender, EventArgs e)
        {
            splitContainerMain.Panel2Collapsed = splitContainerCompiler.Panel2Collapsed = true;
        }

        #endregion

        #region Rich Text Events


        private void richTextCode_SelectionChanged(object sender, EventArgs e)
        {
            Point pt = richTextCode.GetPositionFromCharIndex(richTextCode.SelectionStart);
            if (pt.X == 1)
            {
            }
        }

        private void richTextCode_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyData == Keys.Tab)
            {
                int selection = richTextCode.SelectionStart;
                if (String.IsNullOrEmpty(richTextCode.Text))
                {
                    richTextCode.Text = "\t";
                }
                else
                {
                    richTextCode.Text += "\t";
                }
                richTextCode.SelectionStart = selection;
                e.IsInputKey = true;
            }
        }

        #endregion

        #region Menu IO Events

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                string filePath = String.Empty;
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.InitialDirectory = "c:\\";
                    openFileDialog.Filter = "archivos txt (*.txt)|*.txt|archivos cs (*.cs)|*.cs|todos los archivos (*.*)|*.*";
                    openFileDialog.FilterIndex = 1;
                    openFileDialog.RestoreDirectory = true;

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        //Get the path of specified file
                        filePath = openFileDialog.FileName;

                        //Read the contents of the file into a stream
                        var fileStream = openFileDialog.OpenFile();

                        using (StreamReader reader = new StreamReader(fileStream))
                        {
                            richTextCode.Text = reader.ReadToEnd();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occured: " + ex.Message);
            }

        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();

            saveFileDialog.Filter = "archivos txt (*.txt)|*.txt|archivos cs (*.cs)|*.cs|todos los archivos (*.*)|*.*";
            saveFileDialog.FilterIndex = 1;
            saveFileDialog.RestoreDirectory = true;

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                switch (saveFileDialog.FilterIndex)
                {
                    case 1:
                        File.WriteAllText(saveFileDialog.FileName, richTextCode.Text);
                        break;

                    case 2:
                        File.WriteAllText(saveFileDialog.FileName, richTextCode.Text);
                        break;

                    case 3:
                        File.WriteAllText(saveFileDialog.FileName, richTextCode.Text);
                        break;
                }

            }
        }

        #endregion

        #region Button Actions

        private void buttonLexAnalyzer_Click(object sender, EventArgs e)
        {
            try
            {
                if (!String.IsNullOrEmpty(richTextCode.Text))
                {

                    LexAnalyzer lexAnalyzer = new LexAnalyzer(richTextCode.Text);
                    dataGridError.DataSource = lexAnalyzer.ErrorList;
                    dataGridToken.DataSource = lexAnalyzer.TokenList;
                    dataGridSymbol.DataSource = lexAnalyzer.WordList;

                }
                else
                {
                    dataGridError.Columns.Clear();
                    dataGridSymbol.Columns.Clear();
                    dataGridToken.Columns.Clear();
                }
            }
            catch { }
        }

        private void buttonParser_Click(object sender, EventArgs e)
        {
            
            try
            {
                if (!String.IsNullOrEmpty(richTextCode.Text))
                {
                    LexAnalyzer lexAnalyzer = new LexAnalyzer(richTextCode.Text);
                    if (!lexAnalyzer.HasError)
                    {
                        Parser parser = new Parser(lexAnalyzer.RetrieveTokenList());
                        dataGridToken.DataSource = lexAnalyzer.TokenList;
                        dataGridSymbol.DataSource = lexAnalyzer.WordList;
                        dataGridError.DataSource = parser.TableError;
                    }
                    else
                    {
                        dataGridError.DataSource = lexAnalyzer.ErrorList;
                    }

                }
                else
                {
                    dataGridError.Columns.Clear();
                    dataGridSymbol.Columns.Clear();
                    dataGridToken.Columns.Clear();
                }
            }
            catch { }
        }
        #endregion
    }
}
