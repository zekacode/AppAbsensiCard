using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Globalization;
using System.Data;

namespace AppAbsensiCard
{
	/// <summary>
	/// Summary description for Form1.
	/// </summary>
	public class Form1 : System.Windows.Forms.Form
	{
		// Ganti dengan nama server dan database kamu
		private string connString = "Server=ZAKK\\SQLEXPRESS;Database=persen_mm;Integrated Security=True;";

		// Class Helper untuk menyimpan Text dan Value (Tanggal) di ComboBox Periode
		public class PeriodeItem
		{
			public string Text;
			public DateTime Awal;
			public DateTime Akhir;

			// Override ToString agar yang tampil di ComboBox adalah Text-nya
			public override string ToString()
			{
				return Text;
			}
		}

		// --- PASTE DEKLARASI VARIABEL INI DI ATAS #region Windows Form Designer generated code ---
		private System.Windows.Forms.GroupBox groupBoxFilter;
		private System.Windows.Forms.Button btnTampil;
		private System.Windows.Forms.ComboBox cmbDivisiGaji;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.ComboBox cmbDivisi;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.ComboBox cmbNama;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.ComboBox cmbPeriode;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Panel pnlViewer;
		// ----------------------------------------------------------------------------------------

		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.Container components = null;

		public Form1()
		{
			//
			// Required for Windows Form Designer support
			//
			InitializeComponent();

			//
			// TODO: Add any constructor code after InitializeComponent call
			//
		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if (components != null) 
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		#region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.groupBoxFilter = new System.Windows.Forms.GroupBox();
			this.btnTampil = new System.Windows.Forms.Button();
			this.cmbDivisiGaji = new System.Windows.Forms.ComboBox();
			this.label6 = new System.Windows.Forms.Label();
			this.cmbDivisi = new System.Windows.Forms.ComboBox();
			this.label5 = new System.Windows.Forms.Label();
			this.cmbNama = new System.Windows.Forms.ComboBox();
			this.label4 = new System.Windows.Forms.Label();
			this.cmbPeriode = new System.Windows.Forms.ComboBox();
			this.label1 = new System.Windows.Forms.Label();
			this.pnlViewer = new System.Windows.Forms.Panel();
			this.groupBoxFilter.SuspendLayout();
			this.SuspendLayout();
			// 
			// groupBoxFilter
			// 
			this.groupBoxFilter.Controls.Add(this.btnTampil);
			this.groupBoxFilter.Controls.Add(this.cmbDivisiGaji);
			this.groupBoxFilter.Controls.Add(this.label6);
			this.groupBoxFilter.Controls.Add(this.cmbDivisi);
			this.groupBoxFilter.Controls.Add(this.label5);
			this.groupBoxFilter.Controls.Add(this.cmbNama);
			this.groupBoxFilter.Controls.Add(this.label4);
			this.groupBoxFilter.Controls.Add(this.cmbPeriode);
			this.groupBoxFilter.Controls.Add(this.label1);
			this.groupBoxFilter.Dock = System.Windows.Forms.DockStyle.Top;
			this.groupBoxFilter.Location = new System.Drawing.Point(0, 0);
			this.groupBoxFilter.Name = "groupBoxFilter";
			this.groupBoxFilter.Size = new System.Drawing.Size(784, 136);
			this.groupBoxFilter.TabIndex = 0;
			this.groupBoxFilter.TabStop = false;
			this.groupBoxFilter.Text = "Filter Pencarian";
			// 
			// btnTampil
			// 
			this.btnTampil.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.btnTampil.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((System.Byte)(0)));
			this.btnTampil.Location = new System.Drawing.Point(400, 88);
			this.btnTampil.Name = "btnTampil";
			this.btnTampil.Size = new System.Drawing.Size(120, 32);
			this.btnTampil.TabIndex = 12;
			this.btnTampil.Text = "TAMPILKAN";
			this.btnTampil.Click += new System.EventHandler(this.btnTampil_Click);
			// 
			// cmbDivisiGaji
			// 
			this.cmbDivisiGaji.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbDivisiGaji.Location = new System.Drawing.Point(88, 96);
			this.cmbDivisiGaji.Name = "cmbDivisiGaji";
			this.cmbDivisiGaji.Size = new System.Drawing.Size(280, 21);
			this.cmbDivisiGaji.TabIndex = 11;
			// 
			// label6
			// 
			this.label6.Location = new System.Drawing.Point(16, 96);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(72, 16);
			this.label6.TabIndex = 10;
			this.label6.Text = "Divisi Gaji :";
			// 
			// cmbDivisi
			// 
			this.cmbDivisi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbDivisi.Location = new System.Drawing.Point(448, 64);
			this.cmbDivisi.Name = "cmbDivisi";
			this.cmbDivisi.Size = new System.Drawing.Size(280, 21);
			this.cmbDivisi.TabIndex = 9;
			// 
			// label5
			// 
			this.label5.Location = new System.Drawing.Point(400, 64);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(48, 16);
			this.label5.TabIndex = 8;
			this.label5.Text = "Divisi :";
			// 
			// cmbNama
			// 
			this.cmbNama.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbNama.Location = new System.Drawing.Point(88, 64);
			this.cmbNama.Name = "cmbNama";
			this.cmbNama.Size = new System.Drawing.Size(280, 21);
			this.cmbNama.TabIndex = 7;
			// 
			// label4
			// 
			this.label4.Location = new System.Drawing.Point(16, 64);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(72, 16);
			this.label4.TabIndex = 6;
			this.label4.Text = "Nama :";
			// 
			// cmbPeriode
			// 
			this.cmbPeriode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbPeriode.Location = new System.Drawing.Point(88, 32);
			this.cmbPeriode.Name = "cmbPeriode";
			this.cmbPeriode.Size = new System.Drawing.Size(280, 21);
			this.cmbPeriode.TabIndex = 1;
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(16, 32);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(72, 16);
			this.label1.TabIndex = 0;
			this.label1.Text = "Periode :";
			// 
			// pnlViewer
			// 
			this.pnlViewer.AutoScroll = true;
			this.pnlViewer.BackColor = System.Drawing.Color.Gainsboro;
			this.pnlViewer.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlViewer.Location = new System.Drawing.Point(0, 136);
			this.pnlViewer.Name = "pnlViewer";
			this.pnlViewer.Size = new System.Drawing.Size(784, 425);
			this.pnlViewer.TabIndex = 1;
			this.pnlViewer.Resize += new System.EventHandler(this.pnlViewer_Resize);
			// 
			// Form1
			// 
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
			this.ClientSize = new System.Drawing.Size(784, 561);
			this.Controls.Add(this.pnlViewer);
			this.Controls.Add(this.groupBoxFilter);
			this.Name = "Form1";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Viewer Rekap Absensi Bulanan";
			this.Load += new System.EventHandler(this.Form1_Load);
			this.groupBoxFilter.ResumeLayout(false);
			this.ResumeLayout(false);

		}
		#endregion

		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main() 
		{
			Application.Run(new Form1());
		}

		private void Form1_Load(object sender, System.EventArgs e)
		{
		
			LoadDataFilter();
		}

		private void LoadDataFilter()
		{
			SqlConnection conn = new SqlConnection(connString);
			try
			{
				conn.Open();

				// 1. LOAD PERIODE (Dari tb_bulanan)
				string queryPeriode = "SELECT DISTINCT awal, akhir FROM tb_bulanan WHERE awal IS NOT NULL AND akhir IS NOT NULL ORDER BY awal DESC";
				SqlCommand cmdPeriode = new SqlCommand(queryPeriode, conn);
				SqlDataReader drPeriode = cmdPeriode.ExecuteReader();
        
				// Format tanggal Indonesia
				CultureInfo idCulture = new CultureInfo("id-ID");

				while (drPeriode.Read())
				{
					DateTime tglAwal = Convert.ToDateTime(drPeriode["awal"]);
					DateTime tglAkhir = Convert.ToDateTime(drPeriode["akhir"]);
            
					// Format: "26 Desember 2024 - 25 Januari 2025"
					string textPeriode = tglAwal.ToString("dd MMMM yyyy", idCulture) + " - " + tglAkhir.ToString("dd MMMM yyyy", idCulture);

					PeriodeItem item = new PeriodeItem();
					item.Text = textPeriode;
					item.Awal = tglAwal;
					item.Akhir = tglAkhir;

					cmbPeriode.Items.Add(item);
				}
				drPeriode.Close();
				if (cmbPeriode.Items.Count > 0) cmbPeriode.SelectedIndex = 0; // Pilih yang paling atas (terbaru)

				// 2. LOAD NAMA, DIVISI, DIVISI GAJI (Dari tb_pegawai)
				// Tambahkan opsi kosong (Semua) di urutan pertama
				cmbNama.Items.Add("");
				cmbDivisi.Items.Add("");
				cmbDivisiGaji.Items.Add("");

				// Load Nama
				SqlCommand cmdNama = new SqlCommand("SELECT DISTINCT nama FROM tb_pegawai WHERE nama IS NOT NULL ORDER BY nama", conn);
				SqlDataReader drNama = cmdNama.ExecuteReader();
				while (drNama.Read()) cmbNama.Items.Add(drNama["nama"].ToString());
				drNama.Close();

				// Load Divisi
				SqlCommand cmdDivisi = new SqlCommand("SELECT DISTINCT divisi FROM tb_pegawai WHERE divisi IS NOT NULL ORDER BY divisi", conn);
				SqlDataReader drDivisi = cmdDivisi.ExecuteReader();
				while (drDivisi.Read()) cmbDivisi.Items.Add(drDivisi["divisi"].ToString());
				drDivisi.Close();

				// Load Divisi Gaji
				SqlCommand cmdDivisiGaji = new SqlCommand("SELECT DISTINCT divisigaji FROM tb_pegawai WHERE divisigaji IS NOT NULL ORDER BY divisigaji", conn);
				SqlDataReader drDivisiGaji = cmdDivisiGaji.ExecuteReader();
				while (drDivisiGaji.Read()) cmbDivisiGaji.Items.Add(drDivisiGaji["divisigaji"].ToString());
				drDivisiGaji.Close();

				// Set default ke index 0 (Kosong / Semua)
				cmbNama.SelectedIndex = 0;
				cmbDivisi.SelectedIndex = 0;
				cmbDivisiGaji.SelectedIndex = 0;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Gagal memuat data filter: " + ex.Message);
			}
			finally
			{
				if (conn.State == ConnectionState.Open) conn.Close();
			}
		}

		private void btnTampil_Click(object sender, System.EventArgs e)
		{
			if (cmbPeriode.SelectedIndex == -1)
			{
				MessageBox.Show("Pilih Periode terlebih dahulu!");
				return;
			}

			pnlViewer.Controls.Clear();

			// Ambil Tanggal Awal & Akhir dari Object PeriodeItem yang dipilih
			PeriodeItem selectedPeriode = (PeriodeItem)cmbPeriode.SelectedItem;
			DateTime tglAwal = selectedPeriode.Awal;
			DateTime tglAkhir = selectedPeriode.Akhir;

			// QUERY SQL: Tambahkan b.rev di baris SELECT pertama
			string query = @"
				SELECT p.nama, p.divisi, p.posisi, b.sakit, b.cuti, b.ijin, b.alpha, b.terlambat, b.harikerja, b.rev
				FROM tb_bulanan b
				INNER JOIN tb_pegawai p ON b.kode = p.kode_peg
				INNER JOIN (
					-- Subquery ini secara eksplisit mencari nilai revisi (rev) paling besar (MAX)
					-- untuk setiap pegawai pada periode tanggal tersebut
					SELECT kode, awal, akhir, MAX(rev) as max_rev
					FROM tb_bulanan
					WHERE awal = @TglAwal AND akhir = @TglAkhir
					GROUP BY kode, awal, akhir
				) max_b ON b.kode = max_b.kode 
					   AND b.awal = max_b.awal 
					   AND b.akhir = max_b.akhir 
					   AND b.rev = max_b.max_rev
				WHERE (@Nama = '' OR p.nama = @Nama)
				  AND (@Divisi = '' OR p.divisi = @Divisi)
				  AND (@DivisiGaji = '' OR p.divisigaji = @DivisiGaji)
				ORDER BY p.nama";

			SqlConnection conn = new SqlConnection(connString);
			SqlCommand cmd = new SqlCommand(query, conn);
    
			// Parameter
			cmd.Parameters.Add("@TglAwal", SqlDbType.DateTime).Value = tglAwal;
			cmd.Parameters.Add("@TglAkhir", SqlDbType.DateTime).Value = tglAkhir;
			cmd.Parameters.Add("@Nama", SqlDbType.VarChar).Value = cmbNama.Text;
			cmd.Parameters.Add("@Divisi", SqlDbType.VarChar).Value = cmbDivisi.Text;
			cmd.Parameters.Add("@DivisiGaji", SqlDbType.VarChar).Value = cmbDivisiGaji.Text;

			SqlDataAdapter da = new SqlDataAdapter(cmd);
			DataTable dt = new DataTable();
    
			try
			{
				da.Fill(dt);

				if (dt.Rows.Count == 0)
				{
					MessageBox.Show("Data tidak ditemukan.");
					return;
				}

				// Render Card
				pnlViewer.SuspendLayout(); // Tahan render UI agar tidak kedip (flicker)

				foreach (DataRow row in dt.Rows)
				{
					CardPegawai card = new CardPegawai();
            
					// Memanggil fungsi IsiData dengan 10 Parameter (termasuk rev)
					card.IsiData(
						row["nama"].ToString(),
						row["divisi"].ToString(),
						row["posisi"].ToString(),
						row["sakit"] == DBNull.Value ? 0 : Convert.ToDouble(row["sakit"]),
						row["cuti"] == DBNull.Value ? 0 : Convert.ToDouble(row["cuti"]),
						row["ijin"] == DBNull.Value ? 0 : Convert.ToDouble(row["ijin"]),
						row["alpha"] == DBNull.Value ? 0 : Convert.ToDouble(row["alpha"]),
						row["terlambat"] == DBNull.Value ? 0 : Convert.ToDouble(row["terlambat"]),
						row["harikerja"] == DBNull.Value ? 0 : Convert.ToDouble(row["harikerja"]),
						row["rev"] == DBNull.Value ? 0 : Convert.ToInt32(row["rev"]) // < -- Parameter ke-10
					);

					// Masukkan ke panel (posisi X,Y biarkan 0 dulu)
					pnlViewer.Controls.Add(card);
				}

				// Panggil fungsi susun ulang untuk mengatur koordinat X dan Y nya
				SusunUlangKartu();
				
				pnlViewer.ResumeLayout(); // Lepas tahanan render UI
			}
			catch (Exception ex)
			{
				MessageBox.Show("Terjadi kesalahan: " + ex.Message);
			}
			finally
			{
				if (conn.State == ConnectionState.Open) conn.Close();
			}
		}

		private void pnlViewer_Resize(object sender, System.EventArgs e)
		{
			SusunUlangKartu();
		}

		private void SusunUlangKartu()
		{
			if (pnlViewer.Controls.Count == 0) return;

			int xPos = 15; 
			int yPos = 15; 
			int cardWidth = 380; // Sesuai dengan Size Width CardPegawai
			int cardHeight = 130; // Sesuai dengan Size Height CardPegawai
			int spacing = 15; 

			foreach (System.Windows.Forms.Control card in pnlViewer.Controls)
			{
				card.Location = new System.Drawing.Point(xPos, yPos);
        
				xPos += cardWidth + spacing;

				// Jika melebihi lebar panel (dikurangi 25 untuk scrollbar), turun ke bawah
				if (xPos + cardWidth > pnlViewer.Width - 25)
				{
					xPos = 15; 
					yPos += cardHeight + spacing; 
				}
			}
		}
	}
}
