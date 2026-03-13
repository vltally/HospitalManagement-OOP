using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LR6_7.Data;
using LR6_7.Entities;
using MaterialSkin;
using MaterialSkin.Controls;

namespace LR6_7
{
    public partial class Form1 : MaterialForm
    {
        private readonly DataService _dataService;
        private MaterialComboBox _cbPatients;
        private MaterialComboBox _cbDoctors;
        private MaterialMultiLineTextBox2 _txtLog;
        private DataGridView _dgvRegistry;
        private DataGridView _dgvLinqResults;
        private DataGridView _dgvSetResults;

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
                Primary.Indigo800, Primary.Indigo900, 
                Primary.Indigo500, Accent.Pink200, 
                TextShade.WHITE);
        }

        private void SeedInitialDataIfEmpty()
        {
            if (!_dataService.GetAllDoctors().Any())
            {
                _dataService.AddDoctor(new Doctor("Dr. Gregory House", "Diagnostics", "Infectious Disease"));
                _dataService.AddDoctor(new Doctor("Dr. James Wilson", "Oncology", "Oncologist"));
                _dataService.AddDoctor(new Doctor("Dr. Lisa Cuddy", "Administration", "Endocrinology"));
                _dataService.AddDoctor(new Doctor("Dr. Eric Foreman", "Neurology", "Neurologist"));
                _dataService.AddDoctor(new Doctor("Dr. Robert Chase", "Surgery", "Intensivist"));

                // 1. Difference: Heart Condition + NOT Discharged
                _dataService.AddPatient(new Patient("John Heart-Active", "Heart Condition"));
                _dataService.AddPatient(new Patient("David Heart-Active", "Heart Condition"));
                
                // 2. Intersection: Heart Condition + IS Discharged
                _dataService.AddPatient(new Patient("Alice Heart-Done", "Heart Condition") { IsDischarged = true });
                _dataService.AddPatient(new Patient("Frank Heart-Done", "Heart Condition") { IsDischarged = true });
                
                // 3. Union only: NOT Heart + IS Discharged
                _dataService.AddPatient(new Patient("Eve Flu-Done", "Flu Symptoms") { IsDischarged = true });
                _dataService.AddPatient(new Patient("Bob Migraine-Done", "Migraine") { IsDischarged = true });
                
                // 4. Regular: NOT Heart + NOT Discharged
                _dataService.AddPatient(new Patient("Charlie Allergy", "Allergy"));
                _dataService.AddPatient(new Patient("Grace Flu", "Flu Symptoms"));

                Log("🌱 Database seeded with specialized data for Set Ops (Heart vs Discharged).");
            }
            RefreshSelectors();
            RefreshRegistry();
        }

        private void BuildInteractiveUI()
        {
            this.Text = "🏥 Hospital Pro LR6-7 (Linq & Advanced Data)";
            this.Width = 1100;
            this.Height = 850;

            var tabControl = new MaterialTabControl { Dock = DockStyle.Fill };
            var tabSelector = new MaterialTabSelector { BaseTabControl = tabControl, Dock = DockStyle.Top, Height = 48 };

            var tabOps = new TabPage { Text = "Operations", BackColor = Color.FromArgb(40, 44, 52) };
            SetupOperationsTab(tabOps);
            tabControl.Controls.Add(tabOps);

            var tabDb = new TabPage { Text = "Database Registry", BackColor = Color.FromArgb(40, 44, 52) };
            SetupDatabaseTab(tabDb);
            tabControl.Controls.Add(tabDb);

            // TAB 3: LINQ ANALYTICS
            var tabLinq = new TabPage { Text = "LINQ Analytics", BackColor = Color.FromArgb(40, 44, 52) };
            SetupLinqTab(tabLinq);
            tabControl.Controls.Add(tabLinq);

            // TAB 4: SET OPERATIONS
            var tabSet = new TabPage { Text = "Set Operations", BackColor = Color.FromArgb(40, 44, 52) };
            SetupSetOpsTab(tabSet);
            tabControl.Controls.Add(tabSet);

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
            _dgvRegistry.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
            _dgvRegistry.DefaultCellStyle.SelectionForeColor = Color.Black;
            
            tab.Controls.Add(_dgvRegistry);

            var groupCrud = new GroupBox { Text = "Database Controls", ForeColor = Color.White, Top = 530, Left = 20, Width = 1040, Height = 200 };
            CreateButton(groupCrud, "Refresh DB", 20, 40, 200, (s, e) => RefreshRegistry());
            CreateButton(groupCrud, "Delete Selected", 240, 40, 250, BtnDelete_Click);
            CreateButton(groupCrud, "Reset & Seed", 510, 40, 250, BtnResetSeed_Click);
            tab.Controls.Add(groupCrud);
        }

        private void SetupLinqTab(TabPage tab)
        {
            var groupAnalytics = new GroupBox { Text = "LINQ Queries", ForeColor = Color.White, Top = 20, Left = 20, Width = 1040, Height = 180 };
            
            // Statistics
            var lblStats = new MaterialLabel { 
                Parent = tab, 
                Text = "Click 'Hospital Stats' to calculate...", 
                Top = 200, Left = 20, Width = 1040, 
                FontType = MaterialSkinManager.fontType.Subtitle2
            };
            lblStats.ForeColor = Color.DeepSkyBlue;

            CreateButton(groupAnalytics, "Active Patients (Where/Order)", 20, 40, 300, (s, e) => {
                _dgvLinqResults.DataSource = _dataService.GetActivePatientsSorted();
                Log("🔍 LINQ: Displaying active patients sorted by name.");
            });
            CreateButton(groupAnalytics, "Group by Illness", 340, 40, 300, (s, e) => {
                _dgvLinqResults.DataSource = _dataService.GetPatientsByIllness();
                Log("📊 LINQ: Grouped patients by illness type.");
            });
            CreateButton(groupAnalytics, "Patient-Doctor Pairs (Join)", 660, 40, 300, (s, e) => {
                _dgvLinqResults.DataSource = _dataService.GetPatientDoctorPairs();
                Log("🤝 LINQ: Performing table join (Patients + Doctors).");
            });

            CreateButton(groupAnalytics, "Hospital Stats (Aggregates)", 20, 100, 300, (s, e) => {
                string stats = _dataService.GetHospitalStats();
                lblStats.Text = "📊 STATS: " + stats;
                Log("📈 STATS: " + stats);
            });

            tab.Controls.Add(groupAnalytics);

            _dgvLinqResults = new DataGridView
            {
                Top = 240, Left = 20, Width = 1040, Height = 480,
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
            
            _dgvLinqResults.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            _dgvLinqResults.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _dgvLinqResults.DefaultCellStyle.BackColor = Color.White;
            _dgvLinqResults.DefaultCellStyle.ForeColor = Color.Black;
            _dgvLinqResults.RowsDefaultCellStyle.BackColor = Color.White;
            _dgvLinqResults.RowsDefaultCellStyle.ForeColor = Color.Black;
            _dgvLinqResults.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            _dgvLinqResults.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
            _dgvLinqResults.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
            _dgvLinqResults.DefaultCellStyle.SelectionForeColor = Color.Black;

            tab.Controls.Add(_dgvLinqResults);
        }

        private void SetupSetOpsTab(TabPage tab)
        {
            var groupSets = new GroupBox { Text = "LINQ Set Operations", ForeColor = Color.White, Top = 20, Left = 20, Width = 1040, Height = 120 };
            
            CreateButton(groupSets, "Set: Union", 20, 40, 300, (s, e) => {
                var res = _dataService.GetSetOperationsDemo();
                _dgvSetResults.DataSource = ((IEnumerable<string>)res.Union).Select(n => new { Name = n }).ToList();
                Log("🧮 SETS: Displaying Union (Heart Patients + Discharged).");
            });

            CreateButton(groupSets, "Set: Intersect", 340, 40, 300, (s, e) => {
                var res = _dataService.GetSetOperationsDemo();
                _dgvSetResults.DataSource = ((IEnumerable<string>)res.Intersect).Select(n => new { Name = n }).ToList();
                Log("🧮 SETS: Displaying Intersect (Heart Patients who are Discharged).");
            });

            CreateButton(groupSets, "Set: Except", 660, 40, 300, (s, e) => {
                var res = _dataService.GetSetOperationsDemo();
                _dgvSetResults.DataSource = ((IEnumerable<string>)res.Difference).Select(n => new { Name = n }).ToList();
                Log("🧮 SETS: Displaying Difference (Heart Patients NOT Discharged).");
            });

            tab.Controls.Add(groupSets);

            _dgvSetResults = new DataGridView
            {
                Top = 150, Left = 20, Width = 1040, Height = 570,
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
            
            _dgvSetResults.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            _dgvSetResults.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _dgvSetResults.DefaultCellStyle.BackColor = Color.White;
            _dgvSetResults.DefaultCellStyle.ForeColor = Color.Black;
            _dgvSetResults.RowsDefaultCellStyle.BackColor = Color.White;
            _dgvSetResults.RowsDefaultCellStyle.ForeColor = Color.Black;
            _dgvSetResults.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            _dgvSetResults.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
            _dgvSetResults.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
            _dgvSetResults.DefaultCellStyle.SelectionForeColor = Color.Black;

            tab.Controls.Add(_dgvSetResults);
        }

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

        private void BtnAssign_Click(object sender, EventArgs e)
        {
            var p = _dataService.GetAllPatients().FirstOrDefault(x => x.Name == _cbPatients.SelectedItem?.ToString());
            var d = _dataService.GetAllDoctors().FirstOrDefault(x => x.Name == _cbDoctors.SelectedItem?.ToString());
            if (p != null && d != null)
            {
                p.AssignedDoctor = d;
                _dataService.UpdatePatient(p);
                Log($"✅ Assigned {d.Name} to {p.Name}.");
                RefreshRegistry();
            }
        }

        private void BtnDischarge_Click(object sender, EventArgs e)
        {
            var p = _dataService.GetAllPatients().FirstOrDefault(x => x.Name == _cbPatients.SelectedItem?.ToString());
            if (p != null)
            {
                p.IsDischarged = true;
                _dataService.UpdatePatient(p);
                Log($"🏠 Patient {p.Name} discharged.");
                RefreshRegistry();
            }
        }

        private void BtnResetSeed_Click(object sender, EventArgs e)
        {
            _dataService.ResetDatabase();
            SeedInitialDataIfEmpty();
            Log("🔄 Database reset and seeded.");
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_dgvRegistry.SelectedRows.Count > 0)
            {
                int id = (int)_dgvRegistry.SelectedRows[0].Cells["Id"].Value;
                _dataService.DeletePatient(id);
                RefreshRegistry();
                RefreshSelectors();
                Log($"🗑️ Deleted ID {id}.");
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 850);
            this.Name = "Form1";
            this.Text = "Hospital Management v6-7";
            this.ResumeLayout(false);
        }
    }
}