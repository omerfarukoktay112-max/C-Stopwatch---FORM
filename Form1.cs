using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Stopwatch___FORM
{
    public partial class Form1 : Form
    {
        [DllImport("user32.dll")]
        public extern static void LockWorkStation();
        public Form1()
        {
            InitializeComponent();
        }
        int salise = 0;
        int saniye = 0;
        int dakika = 0;
        int kalandakika = 0;
        int kalansaniye = 0;
        int kalansalise = 0;
        bool islem_ilerisayim = true;



        private void button1_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.MediumTurquoise;
            if (radioButton1.Checked == true)
            {
                dakika = Convert.ToInt32(textBox1.Text);
                saniye = Convert.ToInt32(textBox2.Text);
                salise = Convert.ToInt32(textBox3.Text);
                islem_ilerisayim = false;

                if (salise >= 100)
                {
                    saniye += salise / 100;
                    salise = salise % 100;
                }

                if (saniye >= 60)
                {
                    dakika += saniye / 60;
                    saniye = saniye % 60;
                }

                textBox1.Text = dakika.ToString("00");
                textBox2.Text = saniye.ToString("00");
                textBox3.Text = salise.ToString("00");
            }

            else
            {
                kalandakika = Convert.ToInt32(textBox1.Text);
                kalansaniye = Convert.ToInt32(textBox2.Text);
                kalansalise = Convert.ToInt32(textBox3.Text);

                dakika = 0;
                saniye = 0;
                salise = 0;
                islem_ilerisayim = true;
                if (kalansalise >= 100)
                {
                    kalansaniye += kalansalise / 100;
                    kalansalise = kalansalise % 100;
                }

                if (kalansaniye >= 60)
                {
                    kalandakika += kalansaniye / 60;
                    kalansaniye = kalansaniye % 60;
                }
                textBox1.Text = kalandakika.ToString("00");
                textBox2.Text = kalansaniye.ToString("00");
                textBox3.Text = kalansalise.ToString("00");
            }

            timer1.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            if (islem_ilerisayim == true)
            {
                salise++;
                if (salise > 99)
                {
                    saniye++;
                    salise = 0;
                }
                if (saniye > 59)
                {
                    dakika++;
                    saniye = 0;
                }
                if (dakika == kalandakika && saniye == kalansaniye && salise == kalansalise)
                {
                    timer1.Stop();
                    this.BackColor = Color.OrangeRed;
                    if (checkBox1.Checked == true)
                    {
                        LockWorkStation();
                    }
                }
            }
            else
            {
                salise--;
                if (salise < 0)
                {
                    salise = 99;
                    saniye--;
                }
                if (saniye < 0)
                {
                    saniye = 59;
                    dakika--;
                }
                if (dakika == 0 && saniye == 0 && salise == 0)
                {
                    timer1.Stop();
                    this.BackColor = Color.OrangeRed;
                    if (checkBox1.Checked == true)
                    {
                        LockWorkStation();
                    }
                }
            }

            label1.Text = $"{dakika:00}:{saniye:00}:{salise:00}";
        }


        private void buttonsifirla_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            islem_ilerisayim = false;
            label1.Text = "00:00:00";
            salise = 0;
            saniye = 0;
            dakika = 0;
            kalandakika = 0;
            kalansaniye = 0;
            kalansalise = 0;
            textBox1.Text = "00";
            textBox2.Text = "00";
            textBox3.Text = "00";
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            this.BackColor = Color.MediumTurquoise;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            Application.Exit();
        }


    }
    
}