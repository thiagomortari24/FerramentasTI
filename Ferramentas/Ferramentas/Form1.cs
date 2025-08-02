using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ferramentas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void informaçõesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string info = $"Sistema Operacional :{Environment.OSVersion}\n" +
                          $"Arquitetura : {(Environment.Is64BitOperatingSystem ? "64 bits" : "32")}" +
                          $"Processador : {System.Environment.GetEnvironmentVariable("PROCESSADOR_IDENTIFIER")}";

            MessageBox.Show(info);
        }

        private void apagarArquivosTemporariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Exibe uma mensagem de confirmacao
            var result = MessageBox.Show("Certeza que deseja apagar esse arquivo???",
                "confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                //captura o caminhio da pasta temporario do  windows
                string tempPatch = Path.GetTempPath();

                //Rodae metodo para apagar os arquvos que vamos criar
                DeletarArquivosTemporarios(tempPatch);
            }

        }

        private void DeletarArquivosTemporarios(string tempPatch)
        {
            // tente deletar
            try
            {
                // se a pasta existir

                if (Directory.Exists(tempPatch))
                {
                    DirectoryInfo di = new DirectoryInfo(tempPatch);

                    //delta todos os arquivos 
                    foreach (FileInfo file in di.GetFiles())
                    {

                        file.Delete();

                    }

                    // deleta todas as pastas 

                    foreach (DirectoryInfo dir in di.GetDirectories())
                    {
                        dir.Delete();
                    }
                }
                else
                {
                    MessageBox.Show("a pasta não existe !",
                        "aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


                 
            }
    }
      }
