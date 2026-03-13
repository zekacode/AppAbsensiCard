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
		private string connString = "Server=ARDLI\\SQLEXPRESS;Database=DB Pegawai;Integrated Security=True;";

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

		// Class untuk menyimpan data pegawai untuk sorting
		public class PegawaiData
		{
			public string Nama;
			public string Divisi;
			public string Posisi;
			public string KodePeg;
			public string DivisiGaji;
			public int NoUrutGaji;
			public double Sakit;
			public double Cuti;
			public double Ijin;
			public double Alpha;
			public double Terlambat;
			public double HariKerja;
			public int Rev;
			public double PersenTidakHadir;
			public double PersenTerlambat;
			public CardPegawai Card;
			public string GroupHeader; // Untuk menampilkan header grouping
		}

		// Class untuk header grouping
		public class GroupHeaderControl : System.Windows.Forms.UserControl
		{
			private System.Windows.Forms.Label lblHeader;
			
			public GroupHeaderControl(string text)
			{
				this.BackColor = System.Drawing.Color.LightSteelBlue;
				this.Height = 32;
				
				lblHeader = new System.Windows.Forms.Label();
				lblHeader.Text = text;
				lblHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((System.Byte)(0)));
				lblHeader.ForeColor = System.Drawing.Color.DarkBlue;
				lblHeader.Location = new System.Drawing.Point(10, 6);
				lblHeader.Size = new System.Drawing.Size(100, 20);
				lblHeader.AutoSize = false;
				lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
				
				this.Controls.Add(lblHeader);
				this.Resize += new System.EventHandler(this.GroupHeaderControl_Resize);
			}
			
			private void GroupHeaderControl_Resize(object sender, System.EventArgs e)
			{
				lblHeader.Left = 10;
				lblHeader.Top = 6;
				lblHeader.Width = this.Width - 20;
				lblHeader.Height = this.Height - 12;
			}
			
			public override string Text
			{
				get { return lblHeader.Text; }
				set { lblHeader.Text = value; }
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
		private System.Windows.Forms.ComboBox cmbUrut;
		private System.Windows.Forms.Label label7;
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
			this.cmbUrut = new System.Windows.Forms.ComboBox();
			this.label7 = new System.Windows.Forms.Label();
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
			this.groupBoxFilter.Controls.Add(this.cmbUrut);
			this.groupBoxFilter.Controls.Add(this.label7);
			this.groupBoxFilter.Dock = System.Windows.Forms.DockStyle.Top;
			this.groupBoxFilter.Location = new System.Drawing.Point(0, 0);
			this.groupBoxFilter.Name = "groupBoxFilter";
			this.groupBoxFilter.Size = new System.Drawing.Size(940, 187);
			this.groupBoxFilter.TabIndex = 0;
			this.groupBoxFilter.TabStop = false;
			this.groupBoxFilter.Text = "Filter Pencarian";
			this.groupBoxFilter.Enter += new System.EventHandler(this.groupBoxFilter_Enter);
			// 
			// btnTampil
			// 
			this.btnTampil.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.btnTampil.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((System.Byte)(0)));
			this.btnTampil.Location = new System.Drawing.Point(480, 132);
			this.btnTampil.Name = "btnTampil";
			this.btnTampil.Size = new System.Drawing.Size(144, 36);
			this.btnTampil.TabIndex = 12;
			this.btnTampil.Text = "TAMPILKAN";
			this.btnTampil.Click += new System.EventHandler(this.btnTampil_Click);
			// 
			// cmbDivisiGaji
			// 
			this.cmbDivisiGaji.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbDivisiGaji.Location = new System.Drawing.Point(106, 141);
			this.cmbDivisiGaji.Name = "cmbDivisiGaji";
			this.cmbDivisiGaji.Size = new System.Drawing.Size(336, 24);
			this.cmbDivisiGaji.TabIndex = 11;
			// 
			// label6
			// 
			this.label6.Location = new System.Drawing.Point(19, 141);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(87, 18);
			this.label6.TabIndex = 10;
			this.label6.Text = "Divisi Gaji :";
			// 
			// cmbUrut
			// 
			this.cmbUrut.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbUrut.Location = new System.Drawing.Point(538, 67);
			this.cmbUrut.Name = "cmbUrut";
			this.cmbUrut.Size = new System.Drawing.Size(336, 24);
			this.cmbUrut.TabIndex = 13;
			// 
			// label7
			// 
			this.label7.Location = new System.Drawing.Point(480, 70);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(58, 18);
			this.label7.TabIndex = 14;
			this.label7.Text = "Urut :";
			// 
			// cmbDivisi
			// 
			this.cmbDivisi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbDivisi.Location = new System.Drawing.Point(538, 104);
			this.cmbDivisi.Name = "cmbDivisi";
			this.cmbDivisi.Size = new System.Drawing.Size(336, 24);
			this.cmbDivisi.TabIndex = 9;
			// 
			// label5
			// 
			this.label5.Location = new System.Drawing.Point(480, 104);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(58, 18);
			this.label5.TabIndex = 8;
			this.label5.Text = "Divisi :";
			// 
			// cmbNama
			// 
			this.cmbNama.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbNama.Location = new System.Drawing.Point(106, 104);
			this.cmbNama.Name = "cmbNama";
			this.cmbNama.Size = new System.Drawing.Size(336, 24);
			this.cmbNama.TabIndex = 7;
			// 
			// label4
			// 
			this.label4.Location = new System.Drawing.Point(19, 104);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(87, 18);
			this.label4.TabIndex = 6;
			this.label4.Text = "Nama :";
			// 
			// cmbPeriode
			// 
			this.cmbPeriode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbPeriode.Location = new System.Drawing.Point(106, 67);
			this.cmbPeriode.Name = "cmbPeriode";
			this.cmbPeriode.Size = new System.Drawing.Size(336, 24);
			this.cmbPeriode.TabIndex = 1;
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(19, 67);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(87, 18);
			this.label1.TabIndex = 0;
			this.label1.Text = "Periode :";
			// 
			// pnlViewer
			// 
			this.pnlViewer.AutoScroll = true;
			this.pnlViewer.BackColor = System.Drawing.Color.Gainsboro;
			this.pnlViewer.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlViewer.Location = new System.Drawing.Point(0, 187);
			this.pnlViewer.Name = "pnlViewer";
			this.pnlViewer.Size = new System.Drawing.Size(940, 460);
			this.pnlViewer.TabIndex = 1;
			this.pnlViewer.Resize += new System.EventHandler(this.pnlViewer_Resize);
			// 
			// Form1
			// 
			this.AutoScaleBaseSize = new System.Drawing.Size(6, 15);
			this.ClientSize = new System.Drawing.Size(940, 647);
			this.Controls.Add(this.pnlViewer);
			this.Controls.Add(this.groupBoxFilter);
			this.Name = "Form1";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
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

				// 3. LOAD OPSI SORTING
				cmbUrut.Items.Add("");
				cmbUrut.Items.Add("Divisi, Kode Pegawai");
				cmbUrut.Items.Add("Divisi Gaji, No Urut Gaji");
				cmbUrut.Items.Add("% Tidak Hadir (0-25%, 26-50%, 51-75%, 76-100%)");
				cmbUrut.Items.Add("% Terlambat (0-25%, 26-50%, 51-75%, 76-100%)");
				cmbUrut.SelectedIndex = 0;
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

			// QUERY SQL: Tambahkan semua field yang diperlukan untuk sorting
			string query = @"
				SELECT p.nama, p.divisi, p.posisi, p.kode_peg, p.divisigaji, p.nourutgaji,
				       b.sakit, b.cuti, b.ijin, b.alpha, b.terlambat, b.harikerja, b.rev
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

				// Buat list untuk menyimpan data pegawai dengan perhitungan sorting
				ArrayList listPegawai = new ArrayList();

				foreach (DataRow row in dt.Rows)
				{
					PegawaiData data = new PegawaiData();
					data.Nama = row["nama"].ToString();
					data.Divisi = row["divisi"].ToString();
					data.Posisi = row["posisi"].ToString();
					data.KodePeg = row["kode_peg"].ToString();
					data.DivisiGaji = row["divisigaji"].ToString();
					data.NoUrutGaji = row["nourutgaji"] == DBNull.Value ? 0 : Convert.ToInt32(row["nourutgaji"]);
					data.Sakit = row["sakit"] == DBNull.Value ? 0 : Convert.ToDouble(row["sakit"]);
					data.Cuti = row["cuti"] == DBNull.Value ? 0 : Convert.ToDouble(row["cuti"]);
					data.Ijin = row["ijin"] == DBNull.Value ? 0 : Convert.ToDouble(row["ijin"]);
					data.Alpha = row["alpha"] == DBNull.Value ? 0 : Convert.ToDouble(row["alpha"]);
					data.Terlambat = row["terlambat"] == DBNull.Value ? 0 : Convert.ToDouble(row["terlambat"]);
					data.HariKerja = row["harikerja"] == DBNull.Value ? 0 : Convert.ToDouble(row["harikerja"]);
					data.Rev = row["rev"] == DBNull.Value ? 0 : Convert.ToInt32(row["rev"]);

					// Hitung persentase untuk sorting
					double totalHari = data.HariKerja + data.Sakit + data.Cuti + data.Ijin + data.Alpha;
					if (totalHari <= 0) totalHari = 1;

					double totalTidakHadir = data.Sakit + data.Cuti + data.Ijin + data.Alpha;
					data.PersenTidakHadir = (totalTidakHadir / totalHari) * 100;
					data.PersenTerlambat = (data.Terlambat / totalHari) * 100;

					// Buat card dan simpan reference
					CardPegawai card = new CardPegawai();
					card.IsiData(
						data.Nama, data.Divisi, data.Posisi,
						data.Sakit, data.Cuti, data.Ijin, data.Alpha,
						data.Terlambat, data.HariKerja, data.Rev
					);
					data.Card = card;

					listPegawai.Add(data);
				}

				// Sorting berdasarkan pilihan di combobox
				SortDataPegawai(listPegawai);

				bool showHeaders = cmbUrut.SelectedIndex > 0;
			string currentHeader = "";

			foreach (PegawaiData data in listPegawai)
			{
				if (showHeaders)
				{
					if (currentHeader != data.GroupHeader)
					{
						GroupHeaderControl header = new GroupHeaderControl(data.GroupHeader);
						pnlViewer.Controls.Add(header);
						currentHeader = data.GroupHeader;
					}
				}

				pnlViewer.Controls.Add(data.Card);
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

		private string GetRangePersen(double persen)
		{
			if (persen <= 25) return "0-25%";
			if (persen <= 50) return "26-50%";
			if (persen <= 75) return "51-75%";
			return "76-100%";
		}

		private void SortDataPegawai(ArrayList listPegawai)
		{
			int sortIndex = cmbUrut.SelectedIndex;
			
			if (sortIndex == 0)
			{
				foreach (PegawaiData data in listPegawai)
				{
					data.GroupHeader = "Semua Pegawai";
				}
				listPegawai.Sort(new PegawaiComparer("Nama"));
				return;
			}
			
			switch (sortIndex)
			{
				case 1: // Divisi, Kode Pegawai
					listPegawai.Sort(new PegawaiComparer("DivisiKode"));
					foreach (PegawaiData data in listPegawai)
					{
						data.GroupHeader = "Divisi : " + data.Divisi;
					}
					break;
					
				case 2: // Divisi Gaji, No Urut Gaji
					listPegawai.Sort(new PegawaiComparer("DivisiGajiNoUrut"));
					foreach (PegawaiData data in listPegawai)
					{
						data.GroupHeader = "Divisi Gaji : " + data.DivisiGaji;
					}
					break;
					
				case 3: // % Tidak Hadir
					listPegawai.Sort(new PegawaiComparer("TidakHadirAll"));
					foreach (PegawaiData data in listPegawai)
					{
						string range = GetRangePersen(data.PersenTidakHadir);
						data.GroupHeader = "Tidak Hadir : " + range;
					}
					break;
					
				case 4: // % Terlambat
					listPegawai.Sort(new PegawaiComparer("TerlambatAll"));
					foreach (PegawaiData data in listPegawai)
					{
						string range = GetRangePersen(data.PersenTerlambat);
						data.GroupHeader = "Terlambat : " + range;
					}
					break;
			}
		}

		// Class untuk membandingkan data pegawai
		private class PegawaiComparer : IComparer
		{
			private string sortType;
			
			public PegawaiComparer(string type)
			{
				sortType = type;
			}
			
			private int GetRangeIndex(double persen)
			{
				if (persen <= 25) return 0;
				if (persen <= 50) return 1;
				if (persen <= 75) return 2;
				return 3;
			}
			
			public int Compare(object x, object y)
			{
				PegawaiData px = (PegawaiData)x;
				PegawaiData py = (PegawaiData)y;
				
				switch (sortType)
				{
					case "Nama":
						return px.Nama.CompareTo(py.Nama);
						
					case "DivisiKode":
						int divisiCompare = px.Divisi.CompareTo(py.Divisi);
						if (divisiCompare != 0) return divisiCompare;
						return px.KodePeg.CompareTo(py.KodePeg);
						
					case "DivisiGajiNoUrut":
						int divisiGajiCompare = px.DivisiGaji.CompareTo(py.DivisiGaji);
						if (divisiGajiCompare != 0) return divisiGajiCompare;
						return px.NoUrutGaji.CompareTo(py.NoUrutGaji);
						
					case "TidakHadirAll":
						int rangeTH = GetRangeIndex(px.PersenTidakHadir).CompareTo(GetRangeIndex(py.PersenTidakHadir));
						if (rangeTH != 0) return rangeTH;
						int persenTH = px.PersenTidakHadir.CompareTo(py.PersenTidakHadir);
						if (persenTH != 0) return persenTH;
						return px.Nama.CompareTo(py.Nama);
						
					case "TerlambatAll":
						int rangeTL = GetRangeIndex(px.PersenTerlambat).CompareTo(GetRangeIndex(py.PersenTerlambat));
						if (rangeTL != 0) return rangeTL;
						int persenTL = px.PersenTerlambat.CompareTo(py.PersenTerlambat);
						if (persenTL != 0) return persenTL;
						return px.Nama.CompareTo(py.Nama);
						
					default:
						return 0;
				}
			}
		}

		private void pnlViewer_Resize(object sender, System.EventArgs e)
		{
			SusunUlangKartu();
		}

		private void SusunUlangKartu()
		{
			if (pnlViewer.Controls.Count == 0) return;

			int margin = 15;
			int spacing = 15;
			int headerHeight = 32;
			int cardHeight = 130;

			int availableWidth = pnlViewer.ClientSize.Width - (margin * 2);

			// target 4 card per baris
			int cardsPerRow = 4;
			int totalSpacing = spacing * (cardsPerRow - 1);
			int cardWidth = (availableWidth - totalSpacing) / cardsPerRow;

			if (cardWidth < 180) cardWidth = 180;

			int xPos = margin;
			int yPos = margin;
			int currentCardCount = 0;

			foreach (Control control in pnlViewer.Controls)
			{
				if (control is GroupHeaderControl)
				{
					// kalau sebelumnya ada card, pindah ke baris bawah dulu
					if (currentCardCount > 0)
					{
						yPos += cardHeight + (spacing * 2);
						xPos = margin;
						currentCardCount = 0;
					}

					control.Location = new Point(margin, yPos);
					control.Size = new Size(availableWidth, headerHeight);

					yPos += headerHeight + 8;
					xPos = margin;
					currentCardCount = 0;
				}
				else
				{
					if (currentCardCount >= cardsPerRow)
					{
						xPos = margin;
						yPos += cardHeight + spacing;
						currentCardCount = 0;
					}

					control.Location = new Point(xPos, yPos);
					control.Size = new Size(cardWidth, cardHeight);

					xPos += cardWidth + spacing;
					currentCardCount++;
				}
			}
		}

		private void groupBoxFilter_Enter(object sender, System.EventArgs e)
		{
		
		}
	}
}
