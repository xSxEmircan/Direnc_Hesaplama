using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace direnc
{
    public partial class Form1 : Form
    {
        double renk3, renk4,tolerans,sayi,carpan,sonuc,c,a;
        string renk1, renk2;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1 || comboBox2.SelectedIndex == -1 || comboBox3.SelectedIndex == -1 || comboBox4.SelectedIndex == -1) 
            {
                MessageBox.Show("Lütefen Seçimleri Yapınız","Bilgilendirme");
            }
            else
            {
                renk1 =Convert.ToString(comboBox1.SelectedIndex);
                renk2 = Convert.ToString(comboBox2.SelectedIndex);
                renk3 = comboBox3.SelectedIndex;
                renk4 = comboBox4.SelectedIndex;
                sayi = Convert.ToInt32(renk1 + renk2);
                carpan = Math.Pow(10, renk3);
                sonuc = sayi * carpan;
                
                if (comboBox4.SelectedIndex==0)
                {
                    tolerans = 1;
                    if (renk3 >= 3 && renk3 < 6)
                    {
                        c = Math.Pow(10, -3);
                        a = sonuc * c;
                        MessageBox.Show("Direnç =" + a + " Kiloohm"+" Tolerans =%"+tolerans);
                    }
                    else if (renk3 >= 6 && renk3 < 9)
                    {
                        c = Math.Pow(10, -6);
                        a = sonuc * c;
                        MessageBox.Show("Direnç =" + a + " Megaohm" + " Tolerans =%" + tolerans);
                    }
                    else if (renk3 >= 9)
                    {
                        c = Math.Pow(10, -9);
                        a = sonuc * c;
                        MessageBox.Show("Direnç =" + a + " Gigaohm" + " Tolerans =%" + tolerans);
                    }
                    else
                    {
                        MessageBox.Show("Direnç =" + sonuc + " Ohm" + " Tolerans =%" + tolerans);
                    }
                }
                else if (comboBox4.SelectedIndex==1)
                {
                    tolerans = 2;
                    if (renk3 >= 3 && renk3 < 6)
                    {
                        c = Math.Pow(10, -3);
                        a = sonuc * c;
                        MessageBox.Show("Direnç =" + a + " Kiloohm" + " Tolerans =%" + tolerans);
                    }
                    else if (renk3 >= 6 && renk3 < 9)
                    {
                        c = Math.Pow(10, -6);
                        a = sonuc * c;
                        MessageBox.Show("Direnç =" + a + " Megaohm" + " Tolerans =%" + tolerans);
                    }
                    else if (renk3 >= 9)
                    {
                        c = Math.Pow(10, -9);
                        a = sonuc * c;
                        MessageBox.Show("Direnç =" + a + " Gigaohm" + " Tolerans =%" + tolerans);
                    }
                    else
                    {
                        MessageBox.Show("Direnç =" + sonuc + " Ohm" + " Tolerans =%" + tolerans);
                    }
                }
                else if (comboBox4.SelectedIndex == 2)
                {
                    tolerans = 0.5;
                    if (renk3 >= 3 && renk3 < 6)
                    {
                        c = Math.Pow(10, -3);
                        a = sonuc * c;
                        MessageBox.Show("Direnç =" + a + " Kiloohm" + " Tolerans =%" + tolerans);
                    }
                    else if (renk3 >= 6 && renk3 < 9)
                    {
                        c = Math.Pow(10, -6);
                        a = sonuc * c;
                        MessageBox.Show("Direnç =" + a + " Megaohm" + " Tolerans =%" + tolerans);
                    }
                    else if (renk3 >= 9)
                    {
                        c = Math.Pow(10, -9);
                        a = sonuc * c;
                        MessageBox.Show("Direnç =" + a + " Gigaohm" + " Tolerans =%" + tolerans);
                    }
                    else
                    {
                        MessageBox.Show("Direnç =" + sonuc + " Ohm" + " Tolerans =%" + tolerans);
                    }
                }
                else if (comboBox4.SelectedIndex == 3)
                {
                    tolerans = 0.25;
                    if (renk3 >= 3 && renk3 < 6)
                    {
                        c = Math.Pow(10, -3);
                        a = sonuc * c;
                        MessageBox.Show("Direnç =" + a + " Kiloohm" + " Tolerans =%" + tolerans);
                    }
                    else if (renk3 >= 6 && renk3 < 9)
                    {
                        c = Math.Pow(10, -6);
                        a = sonuc * c;
                        MessageBox.Show("Direnç =" + a + " Megaohm" + " Tolerans =%" + tolerans);
                    }
                    else if (renk3 >= 9)
                    {
                        c = Math.Pow(10, -9);
                        a = sonuc * c;
                        MessageBox.Show("Direnç =" + a + " Gigaohm" + " Tolerans =%" + tolerans);
                    }
                    else
                    {
                        MessageBox.Show("Direnç =" + sonuc + " Ohm" + " Tolerans =%" + tolerans);
                    }
                }
                else if (comboBox4.SelectedIndex == 4)
                {
                    tolerans = 0.1;
                    if (renk3 >= 3 && renk3 < 6)
                    {
                        c = Math.Pow(10, -3);
                        a = sonuc * c;
                        MessageBox.Show("Direnç =" + a + " Kiloohm" + " Tolerans =%" + tolerans);
                    }
                    else if (renk3 >= 6 && renk3 < 9)
                    {
                        c = Math.Pow(10, -6);
                        a = sonuc * c;
                        MessageBox.Show("Direnç =" + a + " Megaohm" + " Tolerans =%" + tolerans);
                    }
                    else if (renk3 >= 9)
                    {
                        c = Math.Pow(10, -9);
                        a = sonuc * c;
                        MessageBox.Show("Direnç =" + a + " Gigaohm" + " Tolerans =%" + tolerans);
                    }
                    else
                    {
                        MessageBox.Show("Direnç =" + sonuc + " Ohm" + " Tolerans =%" + tolerans);
                    }
                }
                else if (comboBox4.SelectedIndex == 5)
                {
                    tolerans = 5;
                    if (renk3 >= 3 && renk3 < 6)
                    {
                        c = Math.Pow(10, -3);
                        a = sonuc * c;
                        MessageBox.Show("Direnç =" + a + " Kiloohm" + " Tolerans =%" + tolerans);
                    }
                    else if (renk3 >= 6 && renk3 < 9)
                    {
                        c = Math.Pow(10, -6);
                        a = sonuc * c;
                        MessageBox.Show("Direnç =" + a + " Megaohm" + " Tolerans =%" + tolerans);
                    }
                    else if (renk3 >= 9)
                    {
                        c = Math.Pow(10, -9);
                        a = sonuc * c;
                        MessageBox.Show("Direnç =" + a + " Gigaohm" + " Tolerans =%" + tolerans);
                    }
                    else
                    {
                        MessageBox.Show("Direnç =" + sonuc + " Ohm" + " Tolerans =%" + tolerans);
                    }
                }
                else
                {
                    tolerans = 10;
                    if (renk3 >= 3 && renk3 < 6)
                    {
                        c = Math.Pow(10, -3);
                        a = sonuc * c;
                        MessageBox.Show("Direnç =" + a + " Kiloohm" + " Tolerans =%" + tolerans);
                    }
                    else if (renk3 >= 6 && renk3 < 9)
                    {
                        c = Math.Pow(10, -6);
                        a = sonuc * c;
                        MessageBox.Show("Direnç =" + a + " Megaohm" + " Tolerans =%" + tolerans);
                    }
                    else if (renk3 >= 9)
                    {
                        c = Math.Pow(10, -9);
                        a = sonuc * c;
                        MessageBox.Show("Direnç =" + a + " Gigaohm" + " Tolerans =%" + tolerans);
                    }
                    else
                    {
                        MessageBox.Show("Direnç =" + sonuc + " Ohm" + " Tolerans =%" + tolerans);
                    }
                }
                
            }
        }
    }
}
