using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Windows.Forms;

namespace AppAbsensiCard
{
	/// <summary>
	/// Summary description for CardPegawai.
	/// </summary>
	public class CardPegawai : System.Windows.Forms.UserControl
	{
		// --- PASTE DEKLARASI VARIABEL INI DI ATAS #region Windows Form Designer generated code ---
		private System.Windows.Forms.Label lblNama;
		private System.Windows.Forms.Label lblDivisiPosisi;
		private System.Windows.Forms.Label lblAbsen;
		private System.Windows.Forms.Label lblLate;
		// ----------------------------------------------------------------------------------------

		/// <summary> 
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.Container components = null;

		public CardPegawai()
		{
			// This call is required by the Windows.Forms Form Designer.
			InitializeComponent();

			// TODO: Add any initialization after the InitializeComponent call

		}

		/// <summary> 
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if(components != null)
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		#region Component Designer generated code
		/// <summary> 
		/// Required method for Designer support - do not modify 
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.lblNama = new System.Windows.Forms.Label();
			this.lblDivisiPosisi = new System.Windows.Forms.Label();
			this.lblAbsen = new System.Windows.Forms.Label();
			this.lblLate = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lblNama
			// 
			this.lblNama.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((System.Byte)(0)));
			this.lblNama.ForeColor = System.Drawing.Color.MidnightBlue;
			this.lblNama.Location = new System.Drawing.Point(10, 10);
			this.lblNama.Name = "lblNama";
			this.lblNama.Size = new System.Drawing.Size(360, 20);
			this.lblNama.TabIndex = 0;
			this.lblNama.Text = "NAMA PEGAWAI";
			// 
			// lblDivisiPosisi
			// 
			this.lblDivisiPosisi.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((System.Byte)(0)));
			this.lblDivisiPosisi.ForeColor = System.Drawing.Color.DimGray;
			this.lblDivisiPosisi.Location = new System.Drawing.Point(10, 35);
			this.lblDivisiPosisi.Name = "lblDivisiPosisi";
			this.lblDivisiPosisi.Size = new System.Drawing.Size(360, 20);
			this.lblDivisiPosisi.TabIndex = 1;
			this.lblDivisiPosisi.Text = "DIVISI . POSISI";
			// 
			// lblAbsen
			// 
			this.lblAbsen.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((System.Byte)(0)));
			this.lblAbsen.Location = new System.Drawing.Point(10, 65);
			this.lblAbsen.Name = "lblAbsen";
			this.lblAbsen.Size = new System.Drawing.Size(360, 20);
			this.lblAbsen.TabIndex = 2;
			this.lblAbsen.Text = "S(0/0%) C(0/0%) I(0/0%) A(0/0%) TM: 0/0%";
			// 
			// lblLate
			// 
			this.lblLate.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((System.Byte)(0)));
			this.lblLate.ForeColor = System.Drawing.Color.Red;
			this.lblLate.Location = new System.Drawing.Point(10, 95);
			this.lblLate.Name = "lblLate";
			this.lblLate.Size = new System.Drawing.Size(360, 20);
			this.lblLate.TabIndex = 3;
			this.lblLate.Text = "Late : 0/0%";
			// 
			// CardPegawai
			// 
			this.BackColor = System.Drawing.Color.White;
			this.Controls.Add(this.lblLate);
			this.Controls.Add(this.lblAbsen);
			this.Controls.Add(this.lblDivisiPosisi);
			this.Controls.Add(this.lblNama);
			this.Name = "CardPegawai";
			this.Size = new System.Drawing.Size(380, 130);
			this.Load += new System.EventHandler(this.CardPegawai_Load);
			this.ResumeLayout(false);

		}
		#endregion

		private void CardPegawai_Load(object sender, System.EventArgs e)
		{
		
		}

		protected override void OnPaint(System.Windows.Forms.PaintEventArgs e)
		{
			base.OnPaint(e);
			
			// Membuat pena warna hitam dengan ketebalan 1 pixel
			System.Drawing.Pen pen = new System.Drawing.Pen(System.Drawing.Color.Black, 1);
			
			// Menggambar kotak di sekeliling UserControl
			e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
			
			// Membersihkan memory pena
			pen.Dispose();
		}

		// Sekarang ada 10 parameter (ditambah int rev di paling belakang)
		public void IsiData(string nama, string divisi, string posisi, 
			double sakit, double cuti, double ijin, double alpha, 
			double terlambat, double hariKerja, int rev)
		{
			// 1. Set Nama
			lblNama.Text = nama;

			// 2. Set Divisi & Posisi (Ambil kata setelah '-')
			string divisiBersih = divisi;
			int stripIndex = divisi.IndexOf("-");
			if (stripIndex >= 0 && stripIndex < divisi.Length - 1)
			{
				divisiBersih = divisi.Substring(stripIndex + 1).Trim();
			}
			
			// MENAMPILKAN ANGKA REVISI DI SINI
			lblDivisiPosisi.Text = divisiBersih + " . " + posisi + " (Rev: " + rev.ToString() + ")";

			// 3. Hitung Persentase
			double totalHari = hariKerja + sakit + cuti + ijin + alpha;
			if (totalHari <= 0) totalHari = 1; // Mencegah error dibagi nol

			double pS = (sakit / totalHari) * 100;
			double pC = (cuti / totalHari) * 100;
			double pI = (ijin / totalHari) * 100;
			double pA = (alpha / totalHari) * 100;
    
			double totalTM = sakit + cuti + ijin + alpha;
			double pTM = (totalTM / totalHari) * 100;

			double pLate = (terlambat / totalHari) * 100;

			// 4. Format String Absen
			lblAbsen.Text = string.Format("S({0}/{1}%) C({2}/{3}%) I({4}/{5}%) A({6}/{7}%) TM: {8}/{9}%",
				sakit, Math.Round(pS, 0), 
				cuti, Math.Round(pC, 0), 
				ijin, Math.Round(pI, 0), 
				alpha, Math.Round(pA, 0), 
				totalTM, Math.Round(pTM, 0));

			// 5. Format Terlambat
			lblLate.Text = string.Format("Late : {0}/{1}%", terlambat, Math.Round(pLate, 0));
		}
	}
}
