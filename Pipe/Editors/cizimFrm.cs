using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using static SteelsCAM.Pipe.PipeEditorText;
using System.Windows.Forms;
using SteelsCAM.Pipe.Properties;

namespace SteelsCAM.Pipe;

public class cizimFrm : Form
{





	public ArrayList RadialPipeList;

	public ArrayList ExpertPipeList;



	private int secim;

	private PipeDevelopmentPane development;

	private PipePreviewControl model;
	private PipeModelPane modelPane;

	private TextBox[] parameterFields;

	private Label feedback;

	public VesselRadialPipes RadialPipes;

	private IContainer components = null;

	private Panel panel1;

	private TextBox textBox7;

	private Label label7;

	private TextBox textBox6;

	private Label label6;

	private TextBox textBox5;

	private Label label5;

	private TextBox textBox4;

	private Label label4;

	private TextBox textBox3;

	private Label label3;

	private Button button1;

	private TextBox textBox2;

	private TextBox textBox1;

	private Label label2;

	private Label label1;

	private PictureBox pictureBox3;

	private PictureBox pictureBox2;

	private PictureBox pictureBox1;

	private Panel panel2;

	private PictureBox pictureBox4;

	private Panel panel3;

	private Button button2;

	private Button button5;

	private Button button4;

	private Button button3;

	private TextBox textBox8;

	private Label label8;

	private Label label9;

	private Button button7;

	private TextBox textBox9;

	private Label label10;

	private TextBox textBox10;

	private Label label11;

	private Label label12;

	private Label label13;

	private TextBox textBox11;

	private Label label17;

	private Label label16;

	private Label label15;

	private Label label14;

	private TextBox textBox15;

	private TextBox textBox14;

	private TextBox textBox13;

	private TextBox textBox12;

	private TextBox textBox16;

	public void setSecim(int sec)
	{
		secim = sec;
		if (secim == 1)
		{
			label1.Visible = true;
			textBox1.Visible = true;
			label1.Text = "A";
			this.label2.Visible = true;
			this.textBox2.Visible = true;
			this.label2.Text = "W1";
			this.label3.Visible = true;
			this.textBox3.Visible = true;
			this.label3.Text = "L1";
			this.label4.Visible = true;
			this.textBox4.Visible = true;
			this.label4.Text = "L2";


			textBox1.Focus();
			textBox1.TabIndex = 0;
			this.textBox2.TabIndex = 1;
			this.textBox3.TabIndex = 2;
			Label label = label1;
			Label label2 = this.label2;
			Label label3 = this.label3;
			int num = (this.label4.Left = 20);
			num = (label3.Left = num);
			num = (label2.Left = num);
			label.Left = num;
			TextBox textBox = textBox1;
			TextBox textBox2 = this.textBox2;
			TextBox textBox3 = this.textBox3;
			num = (this.textBox4.Left = 70);
			num = (textBox3.Left = num);
			num = (textBox2.Left = num);
			textBox.Left = num;
			pictureBox1.Width = 400;
			pictureBox1.Height = 200;
			pictureBox1.BackColor = Color.Black;
			pictureBox1.Image = Resources._0dikdirsek3;
			pictureBox2.Visible = false;
			pictureBox3.Visible = false;
		}
		if (secim == 2)
		{
			this.textBox2.Visible = true;
			this.label2.Visible = true;
			this.label2.Text = "H";
			textBox1.Focus();
			textBox1.TabIndex = 0;
			this.textBox2.TabIndex = 1;
			button1.TabIndex = 2;
			Label label4 = label1;
			int num = (this.label2.Left = 20);
			label4.Left = num;
			TextBox textBox4 = textBox1;
			num = (this.textBox2.Left = 70);
			textBox4.Left = num;
			pictureBox2.Visible = false;
			pictureBox3.Visible = false;
			pictureBox1.BackColor = Color.Black;
			pictureBox1.Image = Resources.pipesurface1;
			pictureBox1.Width = 400;
			pictureBox1.Height = 200;


		}
		if (secim == 3)
		{
			this.label3.Visible = true;
			this.textBox3.Visible = true;
			this.label4.Visible = true;
			this.textBox4.Visible = true;
			this.label5.Visible = true;
			this.textBox5.Visible = true;
			this.label6.Visible = true;
			this.textBox6.Visible = true;
			this.label6.Text = "R";
			label1.Text = "A";
			this.label2.Text = "W";
			this.label3.Text = "C";
			this.label4.Text = "L1";
			this.label5.Text = "L2";
			this.label6.Text = "R";
			Label label5 = label1;
			Label label6 = this.label2;
			Label label7 = this.label3;
			Label label8 = this.label4;
			Label label9 = this.label5;
			int num = (this.label6.Left = 20);
			num = (label9.Left = num);
			num = (label8.Left = num);
			num = (label7.Left = num);
			num = (label6.Left = num);
			label5.Left = num;
			TextBox textBox5 = textBox1;
			TextBox textBox6 = this.textBox2;
			TextBox textBox7 = this.textBox3;
			TextBox textBox8 = this.textBox4;
			TextBox textBox9 = this.textBox5;
			num = (this.textBox6.Left = 70);
			num = (textBox9.Left = num);
			num = (textBox8.Left = num);
			num = (textBox7.Left = num);
			num = (textBox6.Left = num);
			textBox5.Left = num;
			textBox1.Focus();
			textBox1.TabIndex = 0;
			this.textBox2.TabIndex = 1;
			this.textBox3.TabIndex = 2;
			this.textBox4.TabIndex = 3;
			this.textBox5.TabIndex = 4;
			this.textBox6.TabIndex = 5;
			pictureBox1.Image = Resources._0acilidirsek1;
			pictureBox2.Visible = false;
			pictureBox3.Visible = false;
			pictureBox1.Width = 400;
			pictureBox1.Height = 200;
		}
		if (secim == 4)
		{
			label1.Visible = true;
			textBox1.Visible = true;
			this.label2.Visible = true;
			this.textBox2.Visible = true;
			this.label3.Visible = true;
			this.textBox3.Visible = true;
			this.label4.Visible = true;
			this.textBox4.Visible = true;
			this.label5.Visible = true;
			this.textBox5.Visible = true;
			this.label6.Visible = true;
			this.textBox6.Visible = true;
			this.label2.Text = "L1";
			this.label3.Text = "L2";
			this.label4.Text = "L3";
			this.label5.Text = "W1";
			this.label6.Text = "W2";
			Label label10 = label1;
			Label label11 = this.label2;
			Label label12 = this.label3;
			Label label13 = this.label4;
			Label label14 = this.label5;
			int num = (this.label6.Left = 20);
			num = (label14.Left = num);
			num = (label13.Left = num);
			num = (label12.Left = num);
			num = (label11.Left = num);
			label10.Left = num;
			TextBox textBox10 = textBox1;
			TextBox textBox11 = this.textBox2;
			TextBox textBox12 = this.textBox3;
			TextBox textBox13 = this.textBox4;
			TextBox textBox14 = this.textBox5;
			num = (this.textBox6.Left = 70);
			num = (textBox14.Left = num);
			num = (textBox13.Left = num);
			num = (textBox12.Left = num);
			num = (textBox11.Left = num);
			textBox10.Left = num;
			textBox1.Focus();
			textBox1.TabIndex = 0;
			this.textBox2.TabIndex = 1;
			this.textBox3.TabIndex = 2;
			this.textBox4.TabIndex = 3;
			this.textBox5.TabIndex = 4;
			this.textBox6.TabIndex = 5;
			pictureBox2.Visible = false;
			pictureBox3.Visible = false;
			pictureBox1.Image = Resources._0threepipeintersect3;
			pictureBox1.Width = 400;
			pictureBox1.Height = 200;
			pictureBox1.BackColor = Color.Black;
		}
		if (secim == 5)
		{
			this.label3.Visible = true;
			this.textBox3.Visible = true;
			this.label4.Visible = true;
			this.textBox4.Visible = true;
			this.label5.Visible = true;
			this.textBox5.Visible = true;
			this.label5.Text = "K2";
			this.label3.Text = "L";
			this.label4.Text = "K1";
			this.label6.Visible = true;
			this.textBox6.Visible = true;
			this.label6.Text = "W1";
			this.label7.Visible = true;
			this.textBox7.Visible = true;
			this.label7.Text = PipeText("Offset");
			this.label7.Left = 205;
			textBox1.Focus();
			textBox1.TabIndex = 0;
			this.textBox2.TabIndex = 1;
			this.textBox3.TabIndex = 2;
			this.textBox4.TabIndex = 3;
			this.textBox5.TabIndex = 4;
			this.textBox6.TabIndex = 5;
			this.textBox7.TabIndex = 6;
			pictureBox1.Image = Resources._0twopipeintersect1;
			pictureBox3.Image = Resources._0twopipeintersect3;
			pictureBox2.Visible = false;
			pictureBox1.Width = 400;
			pictureBox1.Height = 200;
			pictureBox3.Width = 200;
			pictureBox3.Height = 200;
		}
		if (secim == 6)
		{
			textBox1.Focus();
			textBox1.TabIndex = 0;
			this.textBox2.TabIndex = 1;
			this.textBox3.TabIndex = 2;
			this.label3.Visible = true;
			this.textBox3.Visible = true;
			this.label4.Visible = true;
			this.textBox4.Visible = true;
			this.label5.Visible = true;
			this.textBox5.Visible = true;
			this.label3.Text = "L1";
			this.label4.Text = "K1";
			this.label5.Text = "K2";
			Label label15 = label1;
			Label label16 = this.label2;
			Label label17 = this.label3;
			Label label18 = this.label4;
			int num = (this.label5.Left = 20);
			num = (label18.Left = num);
			num = (label17.Left = num);
			num = (label16.Left = num);
			label15.Left = num;
			TextBox textBox15 = textBox1;
			TextBox textBox16 = this.textBox2;
			TextBox textBox17 = this.textBox3;
			TextBox textBox18 = this.textBox4;
			num = (this.textBox5.Left = 70);
			num = (textBox18.Left = num);
			num = (textBox17.Left = num);
			num = (textBox16.Left = num);
			textBox15.Left = num;
			pictureBox1.Image = Resources._0pipeonpipeaxis;
			pictureBox1.BackColor = Color.Black;
			pictureBox2.Visible = false;
			pictureBox3.Visible = false;
			pictureBox1.Width = 400;
			pictureBox1.Height = 200;
		}
		if (secim == 7)
		{
			label1.Visible = true;
			textBox1.Visible = true;
			this.label2.Visible = true;
			this.textBox2.Visible = true;
			this.label3.Visible = true;
			this.textBox3.Visible = true;
			label1.Text = "A";
			this.label2.Text = "H";
			this.label3.Text = "W1";


			Label label19 = label1;
			Label label20 = this.label2;
			int num = (this.label3.Left = 20);
			num = (label20.Left = num);
			label19.Left = num;
			TextBox textBox19 = textBox1;
			TextBox textBox20 = this.textBox2;
			num = (this.textBox3.Left = 70);
			num = (textBox20.Left = num);
			textBox19.Left = num;
			textBox1.Focus();
			textBox1.TabIndex = 0;
			this.textBox2.TabIndex = 1;
			this.textBox3.TabIndex = 2;
			pictureBox1.Image = Resources.pipesurface3;
			pictureBox1.Width = 400;
			pictureBox1.Height = 200;
			pictureBox1.BackColor = Color.Black;
			pictureBox2.Visible = false;
			pictureBox3.Visible = false;
		}
		if (secim == 8)
		{
			this.label13.Visible = true;
			this.textBox11.Visible = true;
			this.label12.Visible = true;
			this.label9.Visible = true;
			this.label10.Visible = true;
			this.textBox9.Visible = true;
			this.label11.Visible = true;
			this.textBox10.Visible = true;
			textBox1.Text = "60";
			this.textBox10.Text = "50";
			this.textBox11.Text = "3";
			textBox1.Focus();
			textBox1.TabIndex = 1;
			this.textBox10.TabIndex = 2;
			this.textBox11.TabIndex = 3;
			this.textBox2.Text = "30";
			this.textBox3.Text = "90";
			this.textBox4.Text = "30";
			this.textBox5.Text = "200";
			this.textBox6.Text = "200";
			this.textBox7.Text = "200";
			this.textBox8.Text = "300";
			this.textBox9.Text = "300";
			this.label2.Text = "A";
			this.label11.Text = "B";
			this.label2.Text = "W1";
			this.label3.Text = "W2";
			this.label4.Text = "W3";
			this.label5.Text = string.Format(PipeText("LegacyLength"), "L1");
			this.label6.Text = string.Format(PipeText("LegacyLength"), "L2");
			this.label7.Text = string.Format(PipeText("LegacyLength"), "L3");
			this.label8.Text = string.Format(PipeText("LegacyLength"), "K1");
			this.label10.Text = string.Format(PipeText("LegacyLength"), "K2");
			this.label13.Text = PipeText("BranchWallThickness");
			Label label21 = this.label13;
			Label label22 = this.label10;
			Label label23 = label1;
			Label label24 = this.label2;
			Label label25 = this.label5;
			Label label26 = this.label6;
			Label label27 = this.label7;
			Label label28 = this.label8;
			int num = (this.label11.Left = 10);
			num = (label28.Left = num);
			num = (label27.Left = num);
			num = (label26.Left = num);
			num = (label25.Left = num);
			num = (label24.Left = num);
			num = (label23.Left = num);
			num = (label22.Left = num);
			label21.Left = num;
			this.label2.Left = 150;
			this.textBox2.Left = 180;
			Label label29 = label1;
			TextBox textBox21 = textBox1;
			Label label30 = this.label2;
			num = (this.textBox2.Top = 240);
			num = (label30.Top = num);
			num = (textBox21.Top = num);
			label29.Top = num;
			TextBox textBox22 = textBox1;
			TextBox textBox23 = this.textBox3;
			num = (this.textBox4.Left = 50);
			num = (textBox23.Left = num);
			textBox22.Left = num;
			TextBox textBox24 = this.textBox9;
			TextBox textBox25 = this.textBox5;
			TextBox textBox26 = this.textBox6;
			TextBox textBox27 = this.textBox7;
			num = (this.textBox8.Left = 170);
			num = (textBox27.Left = num);
			num = (textBox26.Left = num);
			num = (textBox25.Left = num);
			textBox24.Left = num;
			Label label31 = this.label3;
			num = (this.label4.Left = 150);
			label31.Left = num;
			TextBox textBox28 = this.textBox3;
			num = (this.textBox4.Left = 180);
			textBox28.Left = num;
			this.textBox10.Left = 50;
			this.textBox10.Top = 265;
			this.label11.Top = 265;
			this.textBox11.Left = 90;
			this.textBox11.Width = 50;
			this.textBox11.Top = 290;
			this.label13.Top = 290;
			this.label3.Visible = true;
			this.textBox3.Visible = true;
			this.label4.Visible = true;
			this.textBox4.Visible = true;
			this.label5.Visible = true;
			this.textBox5.Visible = true;
			this.label6.Visible = true;
			this.textBox6.Visible = true;
			this.label7.Visible = true;
			this.textBox7.Visible = true;
			this.label8.Visible = true;
			this.textBox8.Visible = true;
			pictureBox1.Image = Resources.expert5;
			pictureBox2.Image = Resources._0twopipeintersect2;
			pictureBox3.Visible = false;
			pictureBox2.Visible = false;
			pictureBox1.Width = 400;
			pictureBox1.Height = 230;
			pictureBox3.Width = 200;
			pictureBox3.Height = 200;
		}
		if (secim == 11)
		{
			Label label32 = this.label13;
			Label label33 = this.label14;
			Label label34 = this.label15;
			Label label35 = this.label16;
			bool flag = (this.label17.Visible = true);
			flag = (label35.Visible = flag);
			flag = (label34.Visible = flag);
			flag = (label33.Visible = flag);
			label32.Visible = flag;
			TextBox textBox29 = this.textBox11;
			TextBox textBox30 = this.textBox12;
			TextBox textBox31 = this.textBox13;
			TextBox textBox32 = this.textBox14;
			flag = (this.textBox15.Visible = true);
			flag = (textBox32.Visible = flag);
			flag = (textBox31.Visible = flag);
			flag = (textBox30.Visible = flag);
			textBox29.Visible = flag;
			this.label12.Visible = true;
			this.label9.Visible = true;
			this.label10.Visible = true;
			this.textBox9.Visible = true;
			this.label11.Visible = true;
			this.textBox10.Visible = true;
			textBox1.Text = "60";
			this.textBox10.Text = "50";
			this.textBox11.Text = "3";
			textBox1.Focus();
			textBox1.TabIndex = 1;
			this.textBox10.TabIndex = 2;
			this.textBox11.TabIndex = 3;
			this.textBox2.Text = "30";
			this.textBox3.Text = "90";
			this.textBox4.Text = "30";
			this.textBox5.Text = "200";
			this.textBox6.Text = "200";
			this.textBox7.Text = "200";
			this.textBox8.Text = "300";
			this.textBox9.Text = "300";
			this.label2.Text = "A";
			this.label11.Text = "B";
			this.label2.Text = "W1";
			this.label3.Text = "W2";
			this.label4.Text = "W3";
			this.label5.Text = string.Format(PipeText("LegacyLength"), "L1");
			this.label6.Text = string.Format(PipeText("LegacyLength"), "L2");
			this.label7.Text = string.Format(PipeText("LegacyLength"), "L3");
			this.label8.Text = string.Format(PipeText("LegacyLength"), "K1");
			this.label10.Text = string.Format(PipeText("LegacyLength"), "K2");
			this.label13.Text = PipeText("BranchWallThickness");
			Label label36 = this.label13;
			Label label37 = this.label10;
			Label label38 = label1;
			Label label39 = this.label2;
			Label label40 = this.label5;
			Label label41 = this.label6;
			Label label42 = this.label7;
			Label label43 = this.label8;
			int num = (this.label11.Left = 10);
			num = (label43.Left = num);
			num = (label42.Left = num);
			num = (label41.Left = num);
			num = (label40.Left = num);
			num = (label39.Left = num);
			num = (label38.Left = num);
			num = (label37.Left = num);
			label36.Left = num;
			this.label2.Left = 150;
			this.textBox2.Left = 180;
			Label label44 = label1;
			TextBox textBox33 = textBox1;
			Label label45 = this.label2;
			num = (this.textBox2.Top = 240);
			num = (label45.Top = num);
			num = (textBox33.Top = num);
			label44.Top = num;
			TextBox textBox34 = textBox1;
			TextBox textBox35 = this.textBox3;
			num = (this.textBox4.Left = 50);
			num = (textBox35.Left = num);
			textBox34.Left = num;
			TextBox textBox36 = this.textBox9;
			TextBox textBox37 = this.textBox5;
			TextBox textBox38 = this.textBox6;
			TextBox textBox39 = this.textBox7;
			num = (this.textBox8.Left = 100);
			num = (textBox39.Left = num);
			num = (textBox38.Left = num);
			num = (textBox37.Left = num);
			textBox36.Left = num;
			Label label46 = this.label3;
			num = (this.label4.Left = 150);
			label46.Left = num;
			TextBox textBox40 = this.textBox3;
			num = (this.textBox4.Left = 180);
			textBox40.Left = num;
			this.textBox10.Left = 50;
			this.textBox10.Top = 265;
			this.label11.Top = 265;
			this.textBox11.Left = 90;
			this.textBox11.Width = 50;
			this.textBox11.Top = 290;
			this.label13.Top = 290;
			Label label47 = this.label14;
			Label label48 = this.label15;
			Label label49 = this.label16;
			num = (this.label17.Left = 300);
			num = (label49.Left = num);
			num = (label48.Left = num);
			label47.Left = num;
			TextBox textBox41 = this.textBox12;
			TextBox textBox42 = this.textBox13;
			TextBox textBox43 = this.textBox14;
			num = (this.textBox15.Left = 350);
			num = (textBox43.Left = num);
			num = (textBox42.Left = num);
			textBox41.Left = num;
			this.label3.Visible = true;
			this.textBox3.Visible = true;
			this.label4.Visible = true;
			this.textBox4.Visible = true;
			this.label5.Visible = true;
			this.textBox5.Visible = true;
			this.label6.Visible = true;
			this.textBox6.Visible = true;
			this.label7.Visible = true;
			this.textBox7.Visible = true;
			this.label8.Visible = true;
			this.textBox8.Visible = true;
			pictureBox1.Image = Resources.expert5;
			pictureBox2.Image = Resources._0twopipeintersect2;
			pictureBox3.Visible = false;
			pictureBox2.Visible = false;
			pictureBox1.Width = 400;
			pictureBox1.Height = 230;
			pictureBox3.Width = 200;
			pictureBox3.Height = 200;
		}
		if (secim == 10)
		{
			button7.Visible = true;
			ExpertPipeList.Add(new ExpertPipes(1, 500.0, 40.0, 30.0, 0.0, 50.0));
			ExpertPipeList.Add(new ExpertPipes(2, 500.0, 40.0, 90.0, 0.0, 50.0));
			textBox1.Text = "100";
			this.textBox2.Text = "30";
			this.textBox3.Text = "90";
			this.textBox4.Text = "30";
			this.textBox5.Text = "200";
			this.textBox6.Text = "200";
			this.textBox7.Text = "200";
			this.textBox8.Text = "300";
			this.textBox9.Text = "300";
			this.label2.Text = "A";
			this.label2.Text = "W1";
			this.label3.Text = "W2";
			this.label4.Text = "W3";
			this.label5.Text = string.Format(PipeText("LegacyLength"), "L1");
			this.label6.Text = string.Format(PipeText("LegacyLength"), "L2");
			this.label7.Text = string.Format(PipeText("LegacyLength"), "L3");
			this.label8.Text = string.Format(PipeText("LegacyLength"), "K1");
			this.label10.Text = string.Format(PipeText("LegacyLength"), "K2");
			Label label50 = this.label10;
			Label label51 = label1;
			Label label52 = this.label2;
			Label label53 = this.label3;
			Label label54 = this.label4;
			Label label55 = this.label5;
			Label label56 = this.label6;
			Label label57 = this.label7;
			int num = (this.label8.Left = 10);
			num = (label57.Left = num);
			num = (label56.Left = num);
			num = (label55.Left = num);
			num = (label54.Left = num);
			num = (label53.Left = num);
			num = (label52.Left = num);
			num = (label51.Left = num);
			label50.Left = num;
			this.label2.Left = 150;
			this.textBox2.Left = 180;
			Label label58 = label1;
			TextBox textBox44 = textBox1;
			Label label59 = this.label2;
			num = (this.textBox2.Top = 240);
			num = (label59.Top = num);
			num = (textBox44.Top = num);
			label58.Top = num;
			TextBox textBox45 = textBox1;
			TextBox textBox46 = this.textBox3;
			num = (this.textBox4.Left = 50);
			num = (textBox46.Left = num);
			textBox45.Left = num;
			TextBox textBox47 = this.textBox9;
			TextBox textBox48 = this.textBox5;
			TextBox textBox49 = this.textBox6;
			TextBox textBox50 = this.textBox7;
			num = (this.textBox8.Left = 170);
			num = (textBox50.Left = num);
			num = (textBox49.Left = num);
			num = (textBox48.Left = num);
			textBox47.Left = num;
			pictureBox1.Image = Resources.expert5;
			pictureBox2.Image = Resources._0twopipeintersect2;
			pictureBox3.Visible = false;
			pictureBox2.Visible = false;
			pictureBox1.Width = 400;
			pictureBox1.Height = 230;
			pictureBox3.Width = 200;
			pictureBox3.Height = 200;
		}
		if (secim == 9)
		{
			RadialPipeList.AddRange(PipeDrawingDefaults.VesselBranches());
			button7.Visible = true;
			this.label2.Text = "H";
			textBox1.Focus();
			textBox1.TabIndex = 0;
			this.textBox2.TabIndex = 1;
			button7.TabIndex = 2;
			button1.TabIndex = 3;
			pictureBox1.Image = Resources.vessel1;
			pictureBox2.Image = Resources.vessel2;
			pictureBox3.Image = Resources.vesselpipe1;
			pictureBox2.Width = 200;
			pictureBox2.Height = 200;
			pictureBox3.Width = 200;
			pictureBox3.Height = 200;
			pictureBox1.Width = 200;
			pictureBox1.Height = 200;
		}
		if (secim == 12)
		{
			Button button = button3;
			Button button2 = button4;
			bool flag = (button5.Visible = false);
			flag = (button2.Visible = flag);
			button.Visible = flag;
			label1.Visible = true;
			textBox1.Visible = true;
			this.label2.Visible = true;
			this.textBox2.Visible = true;
			this.label3.Visible = true;
			this.textBox3.Visible = true;
			label1.Text = "D1";
			this.label2.Text = "D2";
			this.label3.Text = "H";


			Label label60 = label1;
			Label label61 = this.label2;
			int num = (this.label3.Left = 20);
			num = (label61.Left = num);
			label60.Left = num;
			TextBox textBox51 = textBox1;
			TextBox textBox52 = this.textBox2;
			num = (this.textBox3.Left = 70);
			num = (textBox52.Left = num);
			textBox51.Left = num;
			textBox1.Focus();
			textBox1.TabIndex = 0;
			this.textBox2.TabIndex = 1;
			this.textBox3.TabIndex = 2;
			pictureBox1.Image = Resources.huni2;
			pictureBox1.Width = 400;
			pictureBox1.Height = 200;
			pictureBox1.BackColor = Color.Black;
			pictureBox2.Visible = false;
			pictureBox3.Visible = false;
		}

		BuildEditor();
		button1_Click(this, EventArgs.Empty);
	}

	public cizimFrm()
	{
		InitializeComponent();
		SteelsCAM.Appearance.WinFormsTheme.Track(this);
		RadialPipeList = new ArrayList();
		ExpertPipeList = new ArrayList();
		label12.Visible = (label9.Visible = false);
		button7.Visible = false;
		label10.Visible = false;
		textBox9.Visible = false;
		label11.Visible = false;
		textBox10.Visible = false;
		label13.Visible = (label14.Visible = (label15.Visible = (label16.Visible = (label17.Visible = false))));
		textBox11.Visible = (textBox12.Visible = (textBox13.Visible = (textBox14.Visible = (textBox15.Visible = false))));
	}

	private void button1_Click(object sender, EventArgs e)
	{
		if (development == null)
			return;
		var values = new double[17];
		foreach (var field in parameterFields)
		{
			int index = int.Parse(field.Name.Substring(7));
			if (!TryNumber(field.Text, out values[index]) || Math.Abs(values[index]) > 1_000_000)
			{
				ShowInputError(field, PipeText("EnterAValidNumber"));
				return;
			}
		}
		var result = PipeDrawing.Calculate(secim, values, RadialPipeList, ExpertPipeList);
		if (result.Error != null)
		{
			ShowInputError(parameterFields.FirstOrDefault(field => field.Name == "textBox" + result.ErrorField), result.Error);
			return;
		}
		feedback.Text = string.Empty;
		model.SetModel(result.Model);
		development.SetDrawings(result.Drawings, result.Detail);
		var distinctParts = model.Model.GroupBy(part => part.SelectionKey).Select(group => group.First()).ToArray();
		if (distinctParts.Length <= 5)
			modelPane.SetPartLegend(distinctParts.Select(part => (PipeDrawing.PartName(secim, part.SelectionKey), part.MaterialIndex)));
		else
			modelPane.SetPartLegend(Array.Empty<(string, int)>());
	}

	private void ShowInputError(TextBox field, string message)
	{
		development.SetOutdated(true);
		feedback.Text = message.Trim();
		field?.Focus();
		field?.SelectAll();
	}

	private void BuildEditor()
	{
		var parameters = new TableLayoutPanel { ColumnCount = 1, RowCount = 4, Padding = new Padding(12), AutoSize = true };
		for (int row = 0; row < 4; row++)
			parameters.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		parameters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
		var diagrams = new[] { pictureBox1, pictureBox2, pictureBox3 }.Where(picture => picture.Visible && picture.Image != null)
			.Select(picture => picture.Image).ToArray();
		parameters.Controls.Add(PipeEditorLayout.SectionHeader(PipeText("PartDimensions"),
			diagrams.Length > 0 ? () => PipeEditorLayout.ShowDiagram(this, diagrams) : null), 0, 0);

		var fields = new TableLayoutPanel { ColumnCount = 2, Dock = DockStyle.Top, AutoSize = true, Margin = new Padding(0) };
		fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
		fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
		parameters.Controls.Add(fields, 0, 1);
		parameterFields = panel1.Controls.OfType<TextBox>().Where(field => field.Visible)
			.OrderBy(field => int.Parse(field.Name.Substring(7))).ToArray();
		if (secim is 5 or 6 or 9)
			parameterFields = parameterFields.Concat(new[] { textBox16 }).ToArray();
		var defaults = PipeDrawingDefaults.Dimensions(secim);
		for (int i = 0; i < parameterFields.Length; i++)
		{
			var field = parameterFields[i];
			string id = field.Name.Substring(7);
			int parameter = int.Parse(id);
			if (parameter < defaults.Length)
				field.Text = Format(defaults[parameter]);
			var originalLabel = panel1.Controls.Find("label" + id, false).FirstOrDefault();
			var (label, key) = PipeDrawing.FieldCaption(secim, parameter, originalLabel?.Text ?? string.Empty);
			field.AccessibleName = label;
			field.Dock = DockStyle.Fill;
			field.TextAlign = HorizontalAlignment.Right;
			field.TabIndex = i;
			var caption = key < 0 ? PipeEditorLayout.Note(label, muted: true) :
				new PipePartLabel(label, key) { Dock = DockStyle.Fill, WrapText = true };
			caption.Margin = new Padding(3, 8, 3, 1);
			fields.Controls.Add(caption, i % 2, i / 2 * 2);
			fields.Controls.Add(PipeEditorLayout.InputFrame(field), i % 2, i / 2 * 2 + 1);
			if (key >= 0)
				field.Enter += (_, _) => { development.SelectPart(key); model.Highlight(key); };
			field.TextChanged += (_, _) => { feedback.Text = string.Empty; development.SetOutdated(true); };
		}
		fields.ClientSizeChanged += (_, _) =>
		{
			int columnWidth = fields.ClientSize.Width / 2;
			foreach (var caption in fields.Controls.OfType<Label>())
			{
				// Constrain the label's preferred width so the table grows vertically
				// when translated captions need a second line.
				var maximum = new Size(Math.Max(1, columnWidth - caption.Margin.Horizontal), 0);
				if (caption.MaximumSize != maximum)
					caption.MaximumSize = maximum;
			}
		};

		var toolbar = PipeEditorLayout.Toolbar();
		var calculate = PipeEditorLayout.Button(PipeText("Calculate"), button1_Click, primary: true);
		calculate.Name = "CalculateDevelopment";
		toolbar.Controls.Add(calculate);
		AcceptButton = calculate;
		if (secim is 9 or 10)
			toolbar.Controls.Add(PipeEditorLayout.Button(PipeText("EditBranches"), button7_Click));
		parameters.Controls.Add(toolbar, 0, 2);
		feedback = PipeEditorLayout.Note(string.Empty, error: true);
		parameters.Controls.Add(feedback, 0, 3);
		model = new PipePreviewControl();
		modelPane = new PipeModelPane(model);
		development = new PipeDevelopmentPane(drawing => PipeDevelopmentExport.Save(drawing, this));
		development.SelectedPartChanged += model.Highlight;

		Controls.Remove(panel1);
		Controls.Remove(panel2);
		panel1.Dispose();
		panel2.Dispose();
		PipeEditorLayout.Mount(this, parameters, modelPane, development);
		SteelsCAM.Appearance.WinFormsTheme.Apply(this, PipeAppearance.IsDark);
	}

	private void button6_Click(object sender, EventArgs e)
	{
	}

	private void textBox1_Enter(object sender, EventArgs e)
	{
		if (secim == 8)
		{
			label9.ForeColor = Color.Red;
		}
	}

	private void textBox1_Leave(object sender, EventArgs e)
	{
		if (secim == 8)
		{
			label9.ForeColor = Color.White;
		}
	}

	private void button7_Click(object sender, EventArgs e)
	{
		if (secim == 9)
		{
			using var pipesFrm = new PipesFrm();
			DataTable dataTable = new DataTable();
			DataColumn dataColumn = new DataColumn("B");
			dataColumn.DataType = Type.GetType("System.Double");
			dataTable.Columns.Add(dataColumn);
			dataColumn = new DataColumn("L1");
			dataColumn.DataType = Type.GetType("System.Double");
			dataTable.Columns.Add(dataColumn);
			dataColumn = new DataColumn("L2");
			dataColumn.DataType = Type.GetType("System.Double");
			dataTable.Columns.Add(dataColumn);
			dataColumn = new DataColumn("Vz");
			dataColumn.DataType = Type.GetType("System.Double");
			dataTable.Columns.Add(dataColumn);
			dataColumn = new DataColumn("Ang");
			dataColumn.DataType = Type.GetType("System.Double");
			dataTable.Columns.Add(dataColumn);
			pipesFrm.dataGridView1.DataSource = dataTable;
			for (int i = 0; i <= RadialPipeList.Count - 1; i++)
			{
				VesselRadialPipes vesselRadialPipes = (VesselRadialPipes)RadialPipeList[i];
				DataRow dataRow = dataTable.NewRow();
				dataRow["B"] = vesselRadialPipes.B;
				dataRow["L1"] = vesselRadialPipes.C;
				dataRow["L2"] = vesselRadialPipes.D;
				dataRow["Vz"] = vesselRadialPipes.Vz;
				dataRow["Ang"] = vesselRadialPipes.Ang;
				dataTable.Rows.Add(dataRow);
			}
			pipesFrm.ExplainRadialDimensions();
			pipesFrm.ShowDialog(this);
			if (pipesFrm.OK == 1)
			{
				RadialPipeList = new ArrayList(dataTable.Rows.Cast<DataRow>().Select(row => new VesselRadialPipes(
					(double)row[0], (double)row[1], (double)row[2], (double)row[3], (double)row[4])).ToArray());
				development.SetOutdated(true);
				button1_Click(sender, e);
			}
		}
		else
		{
			if (secim != 10)
			{
				return;
			}
			using var pipesFrm = new PipesFrm();
			DataTable dataTable = new DataTable();
			DataColumn dataColumn = new DataColumn("Pipe No");
			dataColumn.DataType = Type.GetType("System.Int32");
			dataTable.Columns.Add(dataColumn);
			dataColumn = new DataColumn("Pipe Length (L)");
			dataColumn.DataType = Type.GetType("System.Double");
			dataTable.Columns.Add(dataColumn);
			dataColumn = new DataColumn("Pipe Diameter (B)");
			dataColumn.DataType = Type.GetType("System.Double");
			dataTable.Columns.Add(dataColumn);
			dataColumn = new DataColumn("Pipe Axial Angle (W)");
			dataColumn.DataType = Type.GetType("System.Double");
			dataTable.Columns.Add(dataColumn);
			dataColumn = new DataColumn("Pipe Radial Angle (Vz)");
			dataColumn.DataType = Type.GetType("System.Double");
			dataTable.Columns.Add(dataColumn);
			dataColumn = new DataColumn("Pipe Offset Length (K)");
			dataColumn.DataType = Type.GetType("System.Double");
			dataTable.Columns.Add(dataColumn);
			pipesFrm.dataGridView1.DataSource = dataTable;
			for (int i = 0; i <= ExpertPipeList.Count - 1; i++)
			{
				ExpertPipes expertPipes = (ExpertPipes)ExpertPipeList[i];
				DataRow dataRow = dataTable.NewRow();
				dataRow["Pipe No"] = expertPipes.pipeno;
				dataRow["Pipe Length (L)"] = expertPipes.pipelength;
				dataRow["Pipe Diameter (B)"] = expertPipes.pipediameter;
				dataRow["Pipe Axial Angle (W)"] = expertPipes.zaxisangleW;
				dataRow["Pipe Radial Angle (Vz)"] = expertPipes.radialangleVz;
				dataRow["Pipe Offset Length (K)"] = expertPipes.offsetlengthK;
				dataTable.Rows.Add(dataRow);
			}
			pipesFrm.ShowDialog(this);
			if (pipesFrm.OK == 1)
			{
				development.SetOutdated(true);
				ExpertPipeList.Clear();
				for (int i = 0; i < pipesFrm.dataGridView1.RowCount - 1; i++)
				{
					ExpertPipeList.Add(new ExpertPipes(i + 1, Convert.ToDouble(pipesFrm.dataGridView1.Rows[i].Cells[1].Value), Convert.ToDouble(pipesFrm.dataGridView1.Rows[i].Cells[2].Value), Convert.ToDouble(pipesFrm.dataGridView1.Rows[i].Cells[3].Value), Convert.ToDouble(pipesFrm.dataGridView1.Rows[i].Cells[4].Value), Convert.ToDouble(pipesFrm.dataGridView1.Rows[i].Cells[5].Value)));
				}
				button1_Click(sender, e);
			}
		}
	}

	private void textBox10_Enter(object sender, EventArgs e)
	{
		if (secim == 8)
		{
			label12.ForeColor = Color.Red;
		}
	}

	private void textBox10_Leave(object sender, EventArgs e)
	{
		if (secim == 8)
		{
			label12.ForeColor = Color.White;
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.panel1 = new System.Windows.Forms.Panel();
		this.label17 = new System.Windows.Forms.Label();
		this.label16 = new System.Windows.Forms.Label();
		this.label15 = new System.Windows.Forms.Label();
		this.label14 = new System.Windows.Forms.Label();
		this.textBox15 = new System.Windows.Forms.TextBox();
		this.textBox14 = new System.Windows.Forms.TextBox();
		this.textBox13 = new System.Windows.Forms.TextBox();
		this.textBox12 = new System.Windows.Forms.TextBox();
		this.label13 = new System.Windows.Forms.Label();
		this.textBox11 = new System.Windows.Forms.TextBox();
		this.label12 = new System.Windows.Forms.Label();
		this.textBox10 = new System.Windows.Forms.TextBox();
		this.label11 = new System.Windows.Forms.Label();
		this.textBox9 = new System.Windows.Forms.TextBox();
		this.label10 = new System.Windows.Forms.Label();
		this.button7 = new System.Windows.Forms.Button();
		this.label9 = new System.Windows.Forms.Label();
		this.textBox8 = new System.Windows.Forms.TextBox();
		this.label8 = new System.Windows.Forms.Label();
		this.textBox7 = new System.Windows.Forms.TextBox();
		this.label7 = new System.Windows.Forms.Label();
		this.textBox6 = new System.Windows.Forms.TextBox();
		this.label6 = new System.Windows.Forms.Label();
		this.textBox5 = new System.Windows.Forms.TextBox();
		this.label5 = new System.Windows.Forms.Label();
		this.textBox4 = new System.Windows.Forms.TextBox();
		this.label4 = new System.Windows.Forms.Label();
		this.textBox3 = new System.Windows.Forms.TextBox();
		this.label3 = new System.Windows.Forms.Label();
		this.button1 = new System.Windows.Forms.Button();
		this.textBox2 = new System.Windows.Forms.TextBox();
		this.textBox1 = new System.Windows.Forms.TextBox();
		this.label2 = new System.Windows.Forms.Label();
		this.label1 = new System.Windows.Forms.Label();
		this.pictureBox3 = new System.Windows.Forms.PictureBox();
		this.pictureBox2 = new System.Windows.Forms.PictureBox();
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		this.panel2 = new System.Windows.Forms.Panel();
		this.panel3 = new System.Windows.Forms.Panel();
		this.textBox16 = new System.Windows.Forms.TextBox();
		this.button5 = new System.Windows.Forms.Button();
		this.button4 = new System.Windows.Forms.Button();
		this.button3 = new System.Windows.Forms.Button();
		this.button2 = new System.Windows.Forms.Button();
		this.pictureBox4 = new System.Windows.Forms.PictureBox();
		this.panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		this.panel2.SuspendLayout();
		this.panel3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox4).BeginInit();
		base.SuspendLayout();
		this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.panel1.Controls.Add(this.label17);
		this.panel1.Controls.Add(this.label16);
		this.panel1.Controls.Add(this.label15);
		this.panel1.Controls.Add(this.label14);
		this.panel1.Controls.Add(this.textBox15);
		this.panel1.Controls.Add(this.textBox14);
		this.panel1.Controls.Add(this.textBox13);
		this.panel1.Controls.Add(this.textBox12);
		this.panel1.Controls.Add(this.label13);
		this.panel1.Controls.Add(this.textBox11);
		this.panel1.Controls.Add(this.label12);
		this.panel1.Controls.Add(this.textBox10);
		this.panel1.Controls.Add(this.label11);
		this.panel1.Controls.Add(this.textBox9);
		this.panel1.Controls.Add(this.label10);
		this.panel1.Controls.Add(this.button7);
		this.panel1.Controls.Add(this.label9);
		this.panel1.Controls.Add(this.textBox8);
		this.panel1.Controls.Add(this.label8);
		this.panel1.Controls.Add(this.textBox7);
		this.panel1.Controls.Add(this.label7);
		this.panel1.Controls.Add(this.textBox6);
		this.panel1.Controls.Add(this.label6);
		this.panel1.Controls.Add(this.textBox5);
		this.panel1.Controls.Add(this.label5);
		this.panel1.Controls.Add(this.textBox4);
		this.panel1.Controls.Add(this.label4);
		this.panel1.Controls.Add(this.textBox3);
		this.panel1.Controls.Add(this.label3);
		this.panel1.Controls.Add(this.button1);
		this.panel1.Controls.Add(this.textBox2);
		this.panel1.Controls.Add(this.textBox1);
		this.panel1.Controls.Add(this.label2);
		this.panel1.Controls.Add(this.label1);
		this.panel1.Controls.Add(this.pictureBox3);
		this.panel1.Controls.Add(this.pictureBox2);
		this.panel1.Controls.Add(this.pictureBox1);
		this.panel1.Location = new System.Drawing.Point(12, 12);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(418, 465);
		this.panel1.TabIndex = 18;
		this.label17.AutoSize = true;
		this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
		this.label17.Location = new System.Drawing.Point(163, 316);
		this.label17.Name = "label17";
		this.label17.Size = new System.Drawing.Size(27, 20);
		this.label17.TabIndex = 74;
		this.label17.Text = "T3";
		this.label16.AutoSize = true;
		this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
		this.label16.Location = new System.Drawing.Point(163, 291);
		this.label16.Name = "label16";
		this.label16.Size = new System.Drawing.Size(29, 20);
		this.label16.TabIndex = 73;
		this.label16.Text = "B3";
		this.label15.AutoSize = true;
		this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
		this.label15.Location = new System.Drawing.Point(163, 265);
		this.label15.Name = "label15";
		this.label15.Size = new System.Drawing.Size(27, 20);
		this.label15.TabIndex = 72;
		this.label15.Text = "T2";
		this.label14.AutoSize = true;
		this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
		this.label14.Location = new System.Drawing.Point(165, 237);
		this.label14.Name = "label14";
		this.label14.Size = new System.Drawing.Size(29, 20);
		this.label14.TabIndex = 71;
		this.label14.Text = "B2";
		this.textBox15.Location = new System.Drawing.Point(229, 316);
		this.textBox15.Name = "textBox15";
		this.textBox15.Size = new System.Drawing.Size(60, 20);
		this.textBox15.TabIndex = 70;
		this.textBox14.Location = new System.Drawing.Point(229, 291);
		this.textBox14.Name = "textBox14";
		this.textBox14.Size = new System.Drawing.Size(60, 20);
		this.textBox14.TabIndex = 69;
		this.textBox13.Location = new System.Drawing.Point(229, 265);
		this.textBox13.Name = "textBox13";
		this.textBox13.Size = new System.Drawing.Size(60, 20);
		this.textBox13.TabIndex = 68;
		this.textBox12.Location = new System.Drawing.Point(231, 239);
		this.textBox12.Name = "textBox12";
		this.textBox12.Size = new System.Drawing.Size(60, 20);
		this.textBox12.TabIndex = 67;
		this.label13.AutoSize = true;
		this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
		this.label13.Location = new System.Drawing.Point(368, 296);
		this.label13.Name = "label13";
		this.label13.Size = new System.Drawing.Size(60, 20);
		this.label13.TabIndex = 44;
		this.label13.Text = "label13";
		this.textBox11.Location = new System.Drawing.Point(370, 319);
		this.textBox11.Name = "textBox11";
		this.textBox11.Size = new System.Drawing.Size(100, 20);
		this.textBox11.TabIndex = 66;
		this.label12.AutoSize = true;
		this.label12.BackColor = System.Drawing.Color.Black;
		this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 16f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 162);
		this.label12.ForeColor = System.Drawing.Color.White;
		this.label12.Location = new System.Drawing.Point(190, 11);
		this.label12.Name = "label12";
		this.label12.Size = new System.Drawing.Size(28, 26);
		this.label12.TabIndex = 42;
		this.label12.Text = "B";
		this.textBox10.Location = new System.Drawing.Point(370, 379);
		this.textBox10.Name = "textBox10";
		this.textBox10.Size = new System.Drawing.Size(100, 20);
		this.textBox10.TabIndex = 23;
		this.textBox10.Enter += new System.EventHandler(this.textBox10_Enter);
		this.textBox10.Leave += new System.EventHandler(this.textBox10_Leave);
		this.label11.AutoSize = true;
		this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
		this.label11.Location = new System.Drawing.Point(372, 348);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(60, 20);
		this.label11.TabIndex = 40;
		this.label11.Text = "label11";
		this.textBox9.Location = new System.Drawing.Point(262, 418);
		this.textBox9.Name = "textBox9";
		this.textBox9.Size = new System.Drawing.Size(100, 20);
		this.textBox9.TabIndex = 32;
		this.label10.AutoSize = true;
		this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
		this.label10.Location = new System.Drawing.Point(227, 418);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(19, 20);
		this.label10.TabIndex = 39;
		this.label10.Text = "K";
		this.button7.Location = new System.Drawing.Point(3, 437);
		this.button7.Name = "button7";
		this.button7.Size = new System.Drawing.Size(179, 23);
		this.button7.TabIndex = 33;
		this.button7.Text = PipeText("WindowTitle");
		this.button7.UseVisualStyleBackColor = true;
		this.button7.Click += new System.EventHandler(this.button7_Click);
		this.label9.AutoSize = true;
		this.label9.BackColor = System.Drawing.Color.Black;
		this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 16f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 162);
		this.label9.ForeColor = System.Drawing.Color.White;
		this.label9.Location = new System.Drawing.Point(22, 177);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(28, 26);
		this.label9.TabIndex = 37;
		this.label9.Text = "A";
		this.textBox8.Location = new System.Drawing.Point(262, 395);
		this.textBox8.Name = "textBox8";
		this.textBox8.Size = new System.Drawing.Size(100, 20);
		this.textBox8.TabIndex = 31;
		this.textBox8.Text = "0";
		this.textBox8.Visible = false;
		this.label8.AutoSize = true;
		this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
		this.label8.Location = new System.Drawing.Point(224, 395);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(22, 20);
		this.label8.TabIndex = 36;
		this.label8.Text = "G";
		this.label8.Visible = false;
		this.textBox7.Location = new System.Drawing.Point(262, 369);
		this.textBox7.Name = "textBox7";
		this.textBox7.Size = new System.Drawing.Size(100, 20);
		this.textBox7.TabIndex = 30;
		this.textBox7.Text = "0";
		this.textBox7.Visible = false;
		this.label7.AutoSize = true;
		this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
		this.label7.Location = new System.Drawing.Point(224, 369);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(22, 20);
		this.label7.TabIndex = 34;
		this.label7.Text = "G";
		this.label7.Visible = false;
		this.textBox6.Location = new System.Drawing.Point(262, 343);
		this.textBox6.Name = "textBox6";
		this.textBox6.Size = new System.Drawing.Size(100, 20);
		this.textBox6.TabIndex = 29;
		this.textBox6.Text = "125";
		this.textBox6.Visible = false;
		this.label6.AutoSize = true;
		this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
		this.label6.Location = new System.Drawing.Point(224, 343);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(19, 20);
		this.label6.TabIndex = 32;
		this.label6.Text = "F";
		this.label6.Visible = false;
		this.textBox5.Location = new System.Drawing.Point(262, 317);
		this.textBox5.Name = "textBox5";
		this.textBox5.Size = new System.Drawing.Size(100, 20);
		this.textBox5.TabIndex = 28;
		this.textBox5.Text = "400";
		this.textBox5.Visible = false;
		this.label5.AutoSize = true;
		this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
		this.label5.Location = new System.Drawing.Point(224, 317);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(20, 20);
		this.label5.TabIndex = 30;
		this.label5.Text = "E";
		this.label5.Visible = false;
		this.textBox4.Location = new System.Drawing.Point(262, 291);
		this.textBox4.Name = "textBox4";
		this.textBox4.Size = new System.Drawing.Size(100, 20);
		this.textBox4.TabIndex = 27;
		this.textBox4.Text = "3";
		this.textBox4.Visible = false;
		this.label4.AutoSize = true;
		this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
		this.label4.Location = new System.Drawing.Point(224, 291);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(21, 20);
		this.label4.TabIndex = 28;
		this.label4.Text = "D";
		this.label4.Visible = false;
		this.textBox3.Location = new System.Drawing.Point(262, 265);
		this.textBox3.Name = "textBox3";
		this.textBox3.Size = new System.Drawing.Size(100, 20);
		this.textBox3.TabIndex = 26;
		this.textBox3.Text = "500";
		this.textBox3.Visible = false;
		this.label3.AutoSize = true;
		this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
		this.label3.Location = new System.Drawing.Point(224, 265);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(20, 20);
		this.label3.TabIndex = 26;
		this.label3.Text = "C";
		this.label3.Visible = false;
		this.button1.Location = new System.Drawing.Point(209, 437);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(200, 23);
		this.button1.TabIndex = 32;
		this.button1.Text = PipeText("Calculate");
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Click += new System.EventHandler(this.button1_Click);
		this.textBox2.Location = new System.Drawing.Point(262, 239);
		this.textBox2.Name = "textBox2";
		this.textBox2.Size = new System.Drawing.Size(100, 20);
		this.textBox2.TabIndex = 24;
		this.textBox2.Text = "25";
		this.textBox1.Location = new System.Drawing.Point(262, 213);
		this.textBox1.Name = "textBox1";
		this.textBox1.Size = new System.Drawing.Size(100, 20);
		this.textBox1.TabIndex = 30;
		this.textBox1.Text = "90";
		this.textBox1.Enter += new System.EventHandler(this.textBox1_Enter);
		this.textBox1.Leave += new System.EventHandler(this.textBox1_Leave);
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
		this.label2.Location = new System.Drawing.Point(224, 239);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(20, 20);
		this.label2.TabIndex = 22;
		this.label2.Text = "B";
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
		this.label1.Location = new System.Drawing.Point(224, 211);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(20, 20);
		this.label1.TabIndex = 21;
		this.label1.Text = "A";
		this.pictureBox3.BackColor = System.Drawing.Color.White;
		this.pictureBox3.Image = SteelsCAM.Pipe.Properties.Resources.vesselpipe1;
		this.pictureBox3.Location = new System.Drawing.Point(3, 209);
		this.pictureBox3.Name = "pictureBox3";
		this.pictureBox3.Size = new System.Drawing.Size(200, 200);
		this.pictureBox3.TabIndex = 20;
		this.pictureBox3.TabStop = false;
		this.pictureBox2.BackColor = System.Drawing.Color.White;
		this.pictureBox2.Image = SteelsCAM.Pipe.Properties.Resources._0silindir2;
		this.pictureBox2.Location = new System.Drawing.Point(209, 3);
		this.pictureBox2.Name = "pictureBox2";
		this.pictureBox2.Size = new System.Drawing.Size(200, 200);
		this.pictureBox2.TabIndex = 19;
		this.pictureBox2.TabStop = false;
		this.pictureBox1.BackColor = System.Drawing.Color.White;
		this.pictureBox1.Image = SteelsCAM.Pipe.Properties.Resources._0silindir1;
		this.pictureBox1.Location = new System.Drawing.Point(3, 3);
		this.pictureBox1.Name = "pictureBox1";
		this.pictureBox1.Size = new System.Drawing.Size(200, 200);
		this.pictureBox1.TabIndex = 18;
		this.pictureBox1.TabStop = false;
		this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.panel2.Controls.Add(this.panel3);
		this.panel2.Controls.Add(this.pictureBox4);
		this.panel2.Location = new System.Drawing.Point(432, 12);
		this.panel2.Name = "panel2";
		this.panel2.Size = new System.Drawing.Size(717, 465);
		this.panel2.TabIndex = 19;
		this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.panel3.Controls.Add(this.textBox16);
		this.panel3.Controls.Add(this.button5);
		this.panel3.Controls.Add(this.button4);
		this.panel3.Controls.Add(this.button3);
		this.panel3.Controls.Add(this.button2);
		this.panel3.Location = new System.Drawing.Point(3, 7);
		this.panel3.Name = "panel3";
		this.panel3.Size = new System.Drawing.Size(582, 33);
		this.panel3.TabIndex = 1;
		this.textBox16.Location = new System.Drawing.Point(475, 6);
		this.textBox16.Name = "textBox16";
		this.textBox16.Size = new System.Drawing.Size(100, 20);
		this.textBox16.TabIndex = 4;
		this.textBox16.Text = "360";
		this.button5.Location = new System.Drawing.Point(87, 0);
		this.button5.Name = "button5";
		this.button5.Size = new System.Drawing.Size(127, 30);
		this.button5.TabIndex = 3;
		this.button5.Text = string.Format(PipeText("Number"), 3);
		this.button5.UseVisualStyleBackColor = true;
		this.button4.Location = new System.Drawing.Point(214, 0);
		this.button4.Name = "button4";
		this.button4.Size = new System.Drawing.Size(37, 30);
		this.button4.TabIndex = 2;
		this.button4.Text = ">>";
		this.button4.UseVisualStyleBackColor = true;
		this.button3.Location = new System.Drawing.Point(51, 0);
		this.button3.Name = "button3";
		this.button3.Size = new System.Drawing.Size(37, 30);
		this.button3.TabIndex = 1;
		this.button3.Text = "<<";
		this.button3.UseVisualStyleBackColor = true;
		this.button2.Image = SteelsCAM.Pipe.Properties.Resources.dxf3;
		this.button2.Location = new System.Drawing.Point(1, 0);
		this.button2.Name = "button2";
		this.button2.Size = new System.Drawing.Size(37, 30);
		this.button2.TabIndex = 0;
		this.button2.UseVisualStyleBackColor = true;
		this.pictureBox4.BackColor = PipeAppearance.Canvas;
		this.pictureBox4.Location = new System.Drawing.Point(3, 50);
		this.pictureBox4.Name = "pictureBox4";
		this.pictureBox4.Size = new System.Drawing.Size(582, 394);
		this.pictureBox4.TabIndex = 0;
		this.pictureBox4.TabStop = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(1030, 489);
		base.Controls.Add(this.panel2);
		base.Controls.Add(this.panel1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "cizimFrm";
		this.Text = Application.ProductName + " Pipe";
		this.panel1.ResumeLayout(false);
		this.panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		this.panel2.ResumeLayout(false);
		this.panel3.ResumeLayout(false);
		this.panel3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox4).EndInit();
		base.ResumeLayout(false);
	}
}
