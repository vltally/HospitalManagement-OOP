using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LR4_5.Data;
using LR4_5.Entities;
using MaterialSkin;
using MaterialSkin.Controls;

namespace LR4_5
{
    public partial class Form1 : MaterialForm
    {
        private readonly DataService _dataService;
        private MaterialComboBox _cbPatients;
        private MaterialComboBox _cbDoctors;
        private MaterialMultiLineTextBox2 _txtLog;
        private DataGridView _dgvRegistry;

        public Form1()
        {
            InitializeComponent();
            _dataService = new DataService();
            SetupMaterialSkin();
            BuildInteractiveUI();
            SeedInitialDataIfEmpty();
        }

        private void SetupMaterialSkin()
        {
            var manager = MaterialSkinManager.Instance;
            manager.AddFormToManage(this);
            manager.Theme = MaterialSkinManager.Themes.DARK;
            manager.ColorScheme = new ColorScheme(
                Primary.BlueGrey800, Primary.BlueGrey900, 
                Primary.BlueGrey500, Accent.LightBlue200, 
                TextShade.WHITE);
        }

        private void SeedInitialDataIfEmpty()
        {
            if (!_dataService.GetAllDoctors().Any())
            {
                // 5 Doctors
                _dataService.AddDoctor(new Doctor("Dr. Gregory House", "Diagnostics", "Infectious Disease"));
                _dataService.AddDoctor(new Doctor("Dr. James Wilson", "Oncology", "Oncologist"));
                _dataService.AddDoctor(new Doctor("Dr. Lisa Cuddy", "Administration", "Endocrinology"));
                _dataService.AddDoctor(new Doctor("Dr. Eric Foreman", "Neurology", "Neurologist"));
                _dataService.AddDoctor(new Doctor("Dr. Robert Chase", "Surgery", "Intensivist"));

                // 5 Patients
                _dataService.AddPatient(new Patient("John Doe", "Heart Condition"));
                _dataService.AddPatient(new Patient("Jane Smith", "Flu Symptoms"));
                _dataService.AddPatient(new Patient("Alice Johnson", "Broken Leg"));
                _dataService.AddPatient(new Patient("Bob Brown", "Migraine"));
                _dataService.AddPatient(new Patient("Charlie Davis", "Allergy"));

                Log("🌱 Database seeded with expanded medical staff and patients.");
            }
            RefreshSelectors();
            RefreshRegistry();
        }

        private void BuildInteractiveUI()
        {
            this.Text = "🏥 Hospital Pro (EF Core Edition)";
            this.Width = 1100;
            this.Height = 850;

            var tabControl = new MaterialTabControl { Dock = DockStyle.Fill };
            var tabSelector = new MaterialTabSelector { BaseTabControl = tabControl, Dock = DockStyle.Top, Height = 48 };

            // TAB 1: OPERATIONS
            var tabOps = new TabPage { Text = "Operations", BackColor = Color.FromArgb(50, 50, 50) };
            SetupOperationsTab(tabOps);
            tabControl.Controls.Add(tabOps);

            // TAB 2: DATABASE (CRUD)
            var tabDb = new TabPage { Text = "Database Registry", BackColor = Color.FromArgb(50, 50, 50) };
            SetupDatabaseTab(tabDb);
            tabControl.Controls.Add(tabDb);

            this.Controls.Add(tabControl);
            this.Controls.Add(tabSelector);
            tabSelector.Top = 64;
        }

        private void SetupOperationsTab(TabPage tab)
        {
            var groupSelection = new GroupBox { Text = "Selection", ForeColor = Color.White, Top = 20, Left = 20, Width = 1040, Height = 100 };
            _cbPatients = CreateComboBox(groupSelection, "Select Patient", 20, 30);
            _cbDoctors = CreateComboBox(groupSelection, "Select Doctor", 350, 30);
            tab.Controls.Add(groupSelection);

            var groupActions = new GroupBox { Text = "Medical Actions", ForeColor = Color.White, Top = 130, Left = 20, Width = 1040, Height = 100 };
            CreateButton(groupActions, "Assign Doctor", 20, 30, 250, BtnAssign_Click);
            CreateButton(groupActions, "Discharge Patient", 300, 30, 250, BtnDischarge_Click);
            tab.Controls.Add(groupActions);

            _txtLog = new MaterialMultiLineTextBox2 { Top = 240, Left = 20, Width = 1040, Height = 500, ReadOnly = true, Font = new Font("Cascadia Code", 10) };
            tab.Controls.Add(_txtLog);
        }

        private void SetupDatabaseTab(TabPage tab)
        {
            _dgvRegistry = new DataGridView
            {
                Top = 20, Left = 20, Width = 1040, Height = 500,
                BackgroundColor = Color.White,
                ForeColor = Color.Black,
                GridColor = Color.LightGray,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false
            };
            
            _dgvRegistry.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            _dgvRegistry.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            
            _dgvRegistry.DefaultCellStyle.BackColor = Color.White;
            _dgvRegistry.DefaultCellStyle.ForeColor = Color.Black;
            
            _dgvRegistry.RowsDefaultCellStyle.BackColor = Color.White;
            _dgvRegistry.RowsDefaultCellStyle.ForeColor = Color.Black; 
            
            _dgvRegistry.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            _dgvRegistry.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
            
            _dgvRegistry.DefaultCellStyle.SelectionBackColor = Color.FromArgb(Accent.LightBlue200.GetHashCode());
            _dgvRegistry.DefaultCellStyle.SelectionForeColor = Color.Black;
            
            tab.Controls.Add(_dgvRegistry);

            var groupCrud = new GroupBox { Text = "CRUD Operations", ForeColor = Color.White, Top = 530, Left = 20, Width = 1040, Height = 200 };
            CreateButton(groupCrud, "Refresh DB", 20, 40, 200, (s, e) => RefreshRegistry());
            CreateButton(groupCrud, "Delete Selected", 240, 40, 250, BtnDelete_Click);
            CreateButton(groupCrud, "Reset & Seed DB", 510, 40, 250, BtnResetSeed_Click);
            
            var lblHelp = new MaterialLabel { Parent = groupCrud, Text = "CRUD demo: Creating is managed in Operations. Deletion/Reset is managed here.", Top = 100, Left = 20, Width = 1000 };
            tab.Controls.Add(groupCrud);
        }

        // --- Helpers ---
        private void Log(string msg)
        {
            _txtLog.Text += $"[{DateTime.Now:HH:mm:ss}] {msg}\r\n";
            if (_txtLog.Controls.Count > 0 && _txtLog.Controls[0] is RichTextBox rtb) { rtb.SelectionStart = rtb.Text.Length; rtb.ScrollToCaret(); }
        }

        private MaterialComboBox CreateComboBox(Control p, string hint, int l, int t) => new MaterialComboBox { Parent = p, Hint = hint, Left = l, Top = t, Width = 300 };
        private void CreateButton(Control p, string txt, int l, int t, int w, EventHandler action) 
        { 
            var btn = new MaterialButton { Parent = p, Text = txt, Left = l, Top = t, Width = w, UseAccentColor = true }; 
            btn.Click += action; 
        }

        private void RefreshSelectors()
        {
            _cbPatients.Items.Clear();
            _cbPatients.Items.AddRange(_dataService.GetAllPatients().Select(p => p.Name).ToArray());
            _cbDoctors.Items.Clear();
            _cbDoctors.Items.AddRange(_dataService.GetAllDoctors().Select(d => d.Name).ToArray());
        }

        private void RefreshRegistry()
        {
            var data = _dataService.GetAllPatients().Select(p => new {
                p.Id, p.Name, p.Illness, 
                Doctor = p.AssignedDoctor?.Name ?? "None",
                HasMedicalCard = p.MedicalCard != null ? "Yes" : "No",
                Treatments = string.Join(", ", p.Treatments.Select(t => t.Name))
            }).ToList();
            _dgvRegistry.DataSource = data;
        }

        // --- Event Handlers ---
        private void BtnAssign_Click(object sender, EventArgs e)
        {
            var p = _dataService.GetAllPatients().FirstOrDefault(x => x.Name == _cbPatients.SelectedItem?.ToString());
            var d = _dataService.GetAllDoctors().FirstOrDefault(x => x.Name == _cbDoctors.SelectedItem?.ToString());
            if (p != null && d != null)
            {
                p.AssignedDoctor = d;
                _dataService.UpdatePatient(p);
                Log($"✅ DB UPDATE: Assigned {d.Name} to patient {p.Name}.");
                RefreshRegistry();
            }
        }

        private void BtnDischarge_Click(object sender, EventArgs e)
        {
            var pName = _cbPatients.SelectedItem?.ToString();
            var p = _dataService.GetAllPatients().FirstOrDefault(x => x.Name == pName);
            if (p != null)
            {
                p.IsDischarged = true;
                _dataService.UpdatePatient(p);
                Log($"🏠 DB UPDATE: Patient {p.Name} discharged.");
                RefreshRegistry();
            }
        }

        private void BtnResetSeed_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to WIPe the database and re-seed it?", 
                "Confirm Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            
            if (result == DialogResult.Yes)
            {
                _dataService.ResetDatabase();
                Log("⚠️ DB RESET: Database has been cleared.");
                SeedInitialDataIfEmpty();
                RefreshRegistry();
                RefreshSelectors();
                Log("✨ DB SEED: 5 Doctors and 5 Patients recreated.");
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_dgvRegistry.SelectedRows.Count > 0)
            {
                int id = (int)_dgvRegistry.SelectedRows[0].Cells["Id"].Value;
                _dataService.DeletePatient(id);
                Log($"🗑️ DB DELETE: Removed patient with ID {id}.");
                RefreshRegistry();
                RefreshSelectors();
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 850);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
        }
    }
}