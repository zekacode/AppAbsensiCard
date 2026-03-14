using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AppAbsensiCard
{
	public class CardPegawai : System.Windows.Forms.UserControl
	{
		private System.Windows.Forms.Label lblNama;
		private System.Windows.Forms.Label lblDivisiPosisi;
		private System.Windows.Forms.Label lblAbsen;
		private System.Windows.Forms.Label lblTmBold;
		private System.Windows.Forms.Label lblLate;

		private System.ComponentModel.Container components = null;

		public CardPegawai()
		{
			InitializeComponent();
			AturLayoutCard();
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (components != null)
				{
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		#region Component Designer generated code
		private void InitializeComponent()
		{
			this.lblNama = new System.Windows.Forms.Label();
			this.lblDivisiPosisi = new System.Windows.Forms.Label();
			this.lblAbsen = new System.Windows.Forms.Label();
			this.lblTmBold = new System.Windows.Forms.Label();
			this.lblLate = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lblNama
			// 
			this.lblNama.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((System.Byte)(0)));
			this.lblNama.ForeColor = System.Drawing.Color.MidnightBlue;
			this.lblNama.Location = new System.Drawing.Point(10, 10);
			this.lblNama.Name = "lblNama";
			this.lblNama.Size = new System.Drawing.Size(200, 18);
			this.lblNama.TabIndex = 0;
			this.lblNama.Text = "NAMA PEGAWAI";
			// 
			// lblDivisiPosisi
			// 
			this.lblDivisiPosisi.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((System.Byte)(0)));
			this.lblDivisiPosisi.ForeColor = System.Drawing.Color.DimGray;
			this.lblDivisiPosisi.Location = new System.Drawing.Point(10, 32);
			this.lblDivisiPosisi.Name = "lblDivisiPosisi";
			this.lblDivisiPosisi.Size = new System.Drawing.Size(200, 32);
			this.lblDivisiPosisi.TabIndex = 1;
			this.lblDivisiPosisi.Text = "DIVISI . POSISI";
			this.lblDivisiPosisi.AutoSize = false;
			this.lblDivisiPosisi.TextAlign = System.Drawing.ContentAlignment.TopLeft;
			// 
			// lblAbsen
			// 
			this.lblAbsen.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((System.Byte)(0)));
			this.lblAbsen.Location = new System.Drawing.Point(10, 68);
			this.lblAbsen.Name = "lblAbsen";
			this.lblAbsen.Size = new System.Drawing.Size(200, 20);
			this.lblAbsen.TabIndex = 2;
			this.lblAbsen.Text = "S(0%) C(0%) I(0%) A(0%) TM: 0%";
			// 
			// lblTmBold
			// 
			this.lblTmBold.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((System.Byte)(0)));
			this.lblTmBold.ForeColor = System.Drawing.Color.Black;
			this.lblTmBold.Location = new System.Drawing.Point(10, 93);
			this.lblTmBold.Name = "lblTmBold";
			this.lblTmBold.Size = new System.Drawing.Size(200, 18);
			this.lblTmBold.TabIndex = 3;
			this.lblTmBold.Text = "TM: 0%";
			// 
			// lblLate
			// 
			this.lblLate.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((System.Byte)(0)));
			this.lblLate.ForeColor = System.Drawing.Color.Red;
			this.lblLate.Location = new System.Drawing.Point(10, 113);
			this.lblLate.Name = "lblLate";
			this.lblLate.Size = new System.Drawing.Size(200, 18);
			this.lblLate.TabIndex = 4;
			this.lblLate.Text = "Late : 0/0%";
			// 
			// CardPegawai
			// 
			this.BackColor = System.Drawing.Color.White;
			this.Controls.Add(this.lblLate);
			this.Controls.Add(this.lblTmBold);
			this.Controls.Add(this.lblAbsen);
			this.Controls.Add(this.lblDivisiPosisi);
			this.Controls.Add(this.lblNama);
			this.Name = "CardPegawai";
			this.Size = new System.Drawing.Size(220, 140);
			this.Resize += new System.EventHandler(this.CardPegawai_Resize);
			this.ResumeLayout(false);

		}
		#endregion

		private void CardPegawai_Resize(object sender, System.EventArgs e)
		{
			AturLayoutCard();
		}

		private void AturLayoutCard()
		{
			int marginKiri = 10;
			int marginKanan = 10;
			int lebar = this.Width - marginKiri - marginKanan;

			if (lebar < 50) lebar = 50;

			lblNama.Left = marginKiri;
			lblNama.Top = 10;
			lblNama.Width = lebar;
			lblNama.Height = 18;

			lblDivisiPosisi.Left = marginKiri;
			lblDivisiPosisi.Top = lblNama.Bottom + 4;
			lblDivisiPosisi.Width = lebar;
			lblDivisiPosisi.Height = 32;

			lblAbsen.Left = marginKiri;
			lblAbsen.Top = lblDivisiPosisi.Bottom + 4;
			lblAbsen.Width = lebar;
			lblAbsen.Height = 20;

			lblTmBold.Left = marginKiri;
			lblTmBold.Top = lblAbsen.Bottom + 4;
			lblTmBold.Width = lebar;
			lblTmBold.Height = 18;

			lblLate.Left = marginKiri;
			lblLate.Top = lblTmBold.Bottom + 4;
			lblLate.Width = lebar;
			lblLate.Height = 18;

			this.Height = lblLate.Bottom + 10;
		}

		protected override void OnPaint(System.Windows.Forms.PaintEventArgs e)
		{
			base.OnPaint(e);

			System.Drawing.Pen pen = new System.Drawing.Pen(System.Drawing.Color.Black, 1);
			e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
			pen.Dispose();
		}

		public void IsiData(string nama, string divisi, string posisi,
			double sakit, double cuti, double ijin, double alpha,
			double terlambat, double hariKerja, int rev, string kodePegawai)
		{
			IsiData(nama, divisi, posisi, sakit, cuti, ijin, alpha, terlambat, hariKerja, rev, kodePegawai, false);
		}

		public void IsiData(string nama, string divisi, string posisi,
			double sakit, double cuti, double ijin, double alpha,
			double terlambat, double hariKerja, int rev, string kodePegawai, bool tampilkanKode)
		{
			if (tampilkanKode)
				lblNama.Text = nama + " (" + kodePegawai + ")";
			else
				lblNama.Text = nama;

			string divisiBersih = divisi;
			int stripIndex = divisi.IndexOf("-");
			if (stripIndex >= 0 && stripIndex < divisi.Length - 1)
			{
				divisiBersih = divisi.Substring(stripIndex + 1).Trim();
			}

			lblDivisiPosisi.Text = divisiBersih + " . " + posisi + " (Rev: " + rev.ToString() + ")";

			double totalHari = hariKerja + sakit + cuti + ijin + alpha;
			if (totalHari <= 0) totalHari = 1;

			double pS = (sakit / totalHari) * 100;
			double pC = (cuti / totalHari) * 100;
			double pI = (ijin / totalHari) * 100;
			double pA = (alpha / totalHari) * 100;

			double totalTM = sakit + cuti + ijin + alpha;
			double pTM = (totalTM / totalHari) * 100;
			double pLate = (terlambat / totalHari) * 100;

			lblAbsen.Text = string.Format(
				"S:{0}({1}%) C:{2}({3}%) I:{4}({5}%) A:{6}({7}%)",
				sakit, Math.Round(pS, 0),
				cuti, Math.Round(pC, 0),
				ijin, Math.Round(pI, 0),
				alpha, Math.Round(pA, 0));

			lblTmBold.Text = string.Format("TM:{0}({1}%)", totalTM, Math.Round(pTM, 0));

			lblLate.Text = string.Format("Late:{0}({1}%)", terlambat, Math.Round(pLate, 0));

			AturLayoutCard();
		}

		private void lblNama_Click(object sender, System.EventArgs e)
		{
		
		}
	}
}
