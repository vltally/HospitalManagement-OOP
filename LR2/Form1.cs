using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LR2.Abstractions;
using LR2.Entities;
using MaterialSkin;
using MaterialSkin.Controls;

namespace LR2
{
    public partial class Form1 : MaterialForm
    {
        private HospitalMember[] _roster;
        
        private MaterialComboBox _cbPatients;
        private MaterialComboBox _cbDoctors;
        private MaterialComboBox _cbNurses;
        private MaterialMultiLineTextBox2 _txtLog;

        public Form1()
        {
            InitializeComponent();
            SetupMaterialSkin();
            InitializeData();
            BuildInteractiveUI();
        }

        private void SetupMaterialSkin()
        {
            var manager = MaterialSkinManager.Instance;
            manager.AddFormToManage(this);
            manager.Theme = MaterialSkinManager.Themes.DARK; 
            manager.ColorScheme = new ColorScheme(
                Primary.Indigo500, Primary.Indigo700, 
                Primary.Indigo100, Accent.Pink200, 
                TextShade.WHITE);
        }

        private void InitializeData()
        {
            _roster = new HospitalMember[]
            {
                new Doctor("Dr. Gregory House", "Diagnostics", "Infectious Disease"),
                new Doctor("Dr. Robert Chase", "Surgery", "Surgeon"),
                new Nurse("Nurse Ratched", "Psychiatry", 15),
                new Nurse("Carla Espinosa", "General", 8),
                new Patient("John Doe", "Lupus"),
                new Patient("Jane Smith", "Broken Leg")
            };
        }

        private void BuildInteractiveUI()
        {
            this.Text = "🏥 Hospital Management Pro (Functional Flow)";
            this.Width = 1000;
            this.Height = 800;

            var tabControl = new MaterialTabControl { Dock = DockStyle.Fill };
            var tabSelector = new MaterialTabSelector { BaseTabControl = tabControl, Dock = DockStyle.Top, Height = 48 };

            var tabMain = new TabPage { Text = "Operations", BackColor = Color.FromArgb(50, 50, 50) };
            
            var groupSelection = new GroupBox { Text = "Entity Selection", ForeColor = Color.White, Top = 20, Left = 20, Width = 940, Height = 100 };
            _cbPatients = CreateComboBox(groupSelection, "Select Patient", 20, 30);
            _cbDoctors = CreateComboBox(groupSelection, "Select Doctor", 320, 30);
            _cbNurses = CreateComboBox(groupSelection, "Select Nurse", 620, 30);
            
            RefreshSelectors();
            tabMain.Controls.Add(groupSelection);

            var groupActions = new GroupBox { Text = "Medical Workflow (Follow Steps 1-4)", ForeColor = Color.LightBlue, Top = 130, Left = 20, Width = 940, Height = 120 };
            CreateButton(groupActions, "1. Assign Doctor", 20, 30, 210, BtnAssign_Click);
            CreateButton(groupActions, "2. Issue Prescription", 250, 30, 210, BtnPrescribe_Click);
            CreateButton(groupActions, "3. Execute Treatment", 480, 30, 210, BtnExecute_Click);
            CreateButton(groupActions, "4. Final Discharge", 710, 30, 210, BtnDischarge_Click);

            var lblWorkflowHelp = new MaterialLabel 
            { 
                Parent = groupActions, 
                Text = "Assign: Appoint a doctor to the patient. | Discharge: Close the medical case after treatment.",
                Top = 85, Left = 20, Width = 900, FontType = MaterialSkinManager.fontType.Body2
            };
            tabMain.Controls.Add(groupActions);

            // System Group
            var groupSystem = new GroupBox { Text = "System Tools", ForeColor = Color.White, Top = 255, Left = 20, Width = 940, Height = 80 };
            CreateButton(groupSystem, "Display Registry", 20, 25, 210, BtnRefresh_Click);
            CreateButton(groupSystem, "Export Registry", 250, 25, 210, BtnExport_Click);
            tabMain.Controls.Add(groupSystem);

            _txtLog = new MaterialMultiLineTextBox2
            {
                Top = 340, Left = 20, Width = 940, Height = 340, ReadOnly = true,
                Font = new Font("Cascadia Code", 10)
            };
            tabMain.Controls.Add(_txtLog);

            tabControl.Controls.Add(tabMain);
            this.Controls.Add(tabControl);
            this.Controls.Add(tabSelector);
            tabSelector.Top = 64;

            Log("🏥 System initialized. Awaiting medical actions...");
        }

        private MaterialComboBox CreateComboBox(Control parent, string hint, int left, int top)
        {
            var cb = new MaterialComboBox { Parent = parent, Hint = hint, Left = left, Top = top, Width = 280, AutoSize = true };
            return cb;
        }

        private void CreateButton(Control parent, string text, int left, int top, int width, EventHandler action)
        {
            var btn = new MaterialButton { Parent = parent, Text = text, Left = left, Top = top, Width = width, UseAccentColor = true, Type = MaterialButton.MaterialButtonType.Contained };
            btn.Click += action;
        }

        private void RefreshSelectors()
        {
            _cbPatients.Items.Clear();
            _cbPatients.Items.AddRange(_roster.OfType<Patient>().Select(p => p.Name).ToArray());
            if (_cbPatients.Items.Count > 0) _cbPatients.SelectedIndex = 0;

            _cbDoctors.Items.Clear();
            _cbDoctors.Items.AddRange(_roster.OfType<Doctor>().Select(d => d.Name).ToArray());
            if (_cbDoctors.Items.Count > 0) _cbDoctors.SelectedIndex = 0;

            _cbNurses.Items.Clear();
            _cbNurses.Items.AddRange(_roster.OfType<Nurse>().Select(n => n.Name).ToArray());
            if (_cbNurses.Items.Count > 0) _cbNurses.SelectedIndex = 0;
        }

        private Patient GetSelectedPatient() => _roster.OfType<Patient>().FirstOrDefault(p => p.Name == _cbPatients.SelectedItem?.ToString());
        private Doctor GetSelectedDoctor() => _roster.OfType<Doctor>().FirstOrDefault(d => d.Name == _cbDoctors.SelectedItem?.ToString());
        private Nurse GetSelectedNurse() => _roster.OfType<Nurse>().FirstOrDefault(n => n.Name == _cbNurses.SelectedItem?.ToString());

        private void AppendToLog(string text)
        {
            if (_txtLog.Controls.Count > 0 && _txtLog.Controls[0] is RichTextBox innerRtb)
            {
                // Scroll to end first to ensure consistent behavior
                innerRtb.SelectionStart = innerRtb.Text.Length;
                innerRtb.AppendText(text);
                innerRtb.ScrollToCaret();  
            }
            else
            {
                _txtLog.Text += text;
            }
        }

        private void Log(string msg)
        {
            AppendToLog($"[{DateTime.Now:HH:mm:ss}] {msg}\r\n");
        }

        private void RefreshLogDisplay()
        {
            AppendToLog("\r\n--- SNAPSHOT: LINKED LIST STATE ---\r\n" + HospitalMember.ViewLinkedList() + "\r\n");
        }

        private void BtnAssign_Click(object sender, EventArgs e)
        {
            var p = GetSelectedPatient();
            var d = GetSelectedDoctor();
            if (p == null || d == null) return;
            
            bool wasDischarged = p.IsDischarged;
            p.AssignDoctor(d);
            
            if (wasDischarged)
                Log($"🏥 RE-ADMISSION: {p.Name} returned to hospital and was assigned to {d.Name}.");
            else
                Log($"✅ ASSIGNMENT: {d.Name} is now the primary doctor for {p.Name}.");
        }

        private void BtnPrescribe_Click(object sender, EventArgs e)
        {
            var p = GetSelectedPatient();
            if (p == null) return;
            if (p.AssignedDoctor == null) { Log($"❌ ERROR: {p.Name} has no assigned doctor."); return; }
            
            p.AssignedDoctor.Prescribe(p, "Standard Treatment Cycle #101");
            Log($"💊 ACTION: {p.AssignedDoctor.Name} prescribed treatment for {p.Name}.");
        }

        private void BtnExecute_Click(object sender, EventArgs e)
        {
            var p = GetSelectedPatient();
            var n = GetSelectedNurse();
            if (p == null || n == null) return;
            if (string.IsNullOrEmpty(p.PendingTreatment)) { Log($"ℹ️ INFO: {p.Name} has no pending treatments."); return; }

            n.ExecuteTreatment(p);
            Log($"💉 EXECUTION: Nurse {n.Name} executed treatment for {p.Name}.");
        }

        private void BtnDischarge_Click(object sender, EventArgs e)
        {
            var p = GetSelectedPatient();
            if (p == null || p.IsDischarged) return;

            p.Discharge("Treatment Cycle Completed");
            Log($"🏠 DISCHARGE: {p.Name} has been cleared and discharged.");
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            Log("--- SYSTEM REFRESH: CURRENT STATUS DUMP ---");
            RefreshLogDisplay();
        }

        private void ScrollLogToBottom()
        {
            if (_txtLog.Controls.Count > 0 && _txtLog.Controls[0] is RichTextBox innerRtb)
            {
                innerRtb.SelectionStart = innerRtb.Text.Length;
                innerRtb.ScrollToCaret();
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            string file = "hospital_registry_functional.txt";
            if (System.IO.File.Exists(file)) System.IO.File.Delete(file);

            foreach (var member in _roster) member.WriteToFile(file);
            System.IO.File.AppendAllText(file, "\n--- FULL STATIC LINKED LIST DUMP ---\n" + HospitalMember.ViewLinkedList());

            Log($"💾 EXPORT: Registry saved to {file}");
            MessageBox.Show($"Data exported successfully to {file}", "Registry Synced");
        }
    }
}