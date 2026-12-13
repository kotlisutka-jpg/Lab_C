using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BusinessObjects;
using Services;

namespace HospitalApp
{
    public class Form1 : Form
    {
        private readonly HospitalService _hospitalService;

        private TextBox txtPatientName;
        private NumericUpDown numPatientAge;
        private TextBox txtPatientPhone;
        private ComboBox cmbDepartment;
        private TextBox txtDiagnosis;
        private ComboBox cmbDutyDoctor;
        private Button btnAdmit;

        private ListBox lstRecords;
        private Label lblRecordInfo;
        private ListBox lstPrescriptions;

        private ComboBox cmbPrescType;
        private TextBox txtPrescTitle;
        private CheckBox chkIsInjection;
        private TextBox txtDosage;
        private NumericUpDown numCountOrDays;
        private Button btnAddPrescription;

        private ComboBox cmbExecutor;
        private Button btnExecutePrescription;
        private Button btnDischarge;

        public Form1()
        {
            _hospitalService = new HospitalService();
            InitializeUI();
            LoadInitialData();
        }

        private void InitializeUI()
        {
            this.Text = "Информационная система «Больница» (Лабораторная работа №6)";
            this.Size = new Size(920, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5f);

            var tabs = new TabControl { Dock = DockStyle.Fill };

            var tabAdmission = new TabPage("1. Приёмное отделение (Госпитализация)");
            var grpAdmission = new GroupBox
            {
                Text = "Первичный осмотр и оформление ЭМК",
                Location = new Point(20, 20),
                Size = new Size(850, 420)
            };

            int y = 35;
            grpAdmission.Controls.Add(new Label { Text = "ФИО пациента:", Location = new Point(20, y), AutoSize = true });
            txtPatientName = new TextBox { Location = new Point(200, y - 3), Width = 350 };
            grpAdmission.Controls.Add(txtPatientName);

            y += 45;
            grpAdmission.Controls.Add(new Label { Text = "Возраст:", Location = new Point(20, y), AutoSize = true });
            numPatientAge = new NumericUpDown { Location = new Point(200, y - 3), Width = 100, Minimum = 0, Maximum = 130, Value = 30 };
            grpAdmission.Controls.Add(numPatientAge);

            y += 45;
            grpAdmission.Controls.Add(new Label { Text = "Телефон:", Location = new Point(20, y), AutoSize = true });
            txtPatientPhone = new TextBox { Location = new Point(200, y - 3), Width = 200 };
            grpAdmission.Controls.Add(txtPatientPhone);

            y += 45;
            grpAdmission.Controls.Add(new Label { Text = "Отделение:", Location = new Point(20, y), AutoSize = true });
            cmbDepartment = new ComboBox { Location = new Point(200, y - 3), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            grpAdmission.Controls.Add(cmbDepartment);

            y += 45;
            grpAdmission.Controls.Add(new Label { Text = "Первичный диагноз:", Location = new Point(20, y), AutoSize = true });
            txtDiagnosis = new TextBox { Location = new Point(200, y - 3), Width = 450 };
            grpAdmission.Controls.Add(txtDiagnosis);

            y += 45;
            grpAdmission.Controls.Add(new Label { Text = "Дежурный врач:", Location = new Point(20, y), AutoSize = true });
            cmbDutyDoctor = new ComboBox { Location = new Point(200, y - 3), Width = 350, DropDownStyle = ComboBoxStyle.DropDownList };
            grpAdmission.Controls.Add(cmbDutyDoctor);

            y += 60;
            btnAdmit = new Button
            {
                Text = "Госпитализировать пациента и создать ЭМК",
                Location = new Point(200, y),
                Size = new Size(350, 40),
                BackColor = Color.LightSteelBlue
            };
            btnAdmit.Click += BtnAdmit_Click;
            grpAdmission.Controls.Add(btnAdmit);

            tabAdmission.Controls.Add(grpAdmission);

            var tabWard = new TabPage("2. Стационар, Назначения и Выписка");

            tabWard.Controls.Add(new Label { Text = "Пациенты (ЭМК):", Location = new Point(15, 15), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) });
            lstRecords = new ListBox { Location = new Point(15, 40), Size = new Size(260, 440) };
            lstRecords.SelectedIndexChanged += LstRecords_SelectedIndexChanged;
            tabWard.Controls.Add(lstRecords);

            btnDischarge = new Button
            {
                Text = "Выписать пациента (Эпикриз)",
                Location = new Point(15, 490),
                Size = new Size(260, 38),
                BackColor = Color.LightCoral
            };
            btnDischarge.Click += BtnDischarge_Click;
            tabWard.Controls.Add(btnDischarge);

            lblRecordInfo = new Label
            {
                Text = "Выберите пациента из списка слева...",
                Location = new Point(295, 15),
                Size = new Size(580, 65),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(5)
            };
            tabWard.Controls.Add(lblRecordInfo);

            tabWard.Controls.Add(new Label { Text = "Назначения в ЭМК:", Location = new Point(295, 90), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) });
            lstPrescriptions = new ListBox { Location = new Point(295, 115), Size = new Size(580, 160) };
            tabWard.Controls.Add(lstPrescriptions);

            var grpExecute = new GroupBox { Text = "Выполнение выбранного назначения", Location = new Point(295, 285), Size = new Size(580, 75) };
            grpExecute.Controls.Add(new Label { Text = "Исполнитель:", Location = new Point(15, 32), AutoSize = true });
            cmbExecutor = new ComboBox { Location = new Point(110, 29), Width = 270, DropDownStyle = ComboBoxStyle.DropDownList };
            grpExecute.Controls.Add(cmbExecutor);

            btnExecutePrescription = new Button { Text = "Выполнить", Location = new Point(395, 27), Size = new Size(165, 30), BackColor = Color.LightGreen };
            btnExecutePrescription.Click += BtnExecutePrescription_Click;
            grpExecute.Controls.Add(btnExecutePrescription);
            tabWard.Controls.Add(grpExecute);

            var grpAdd = new GroupBox { Text = "Новое назначение лечащего врача", Location = new Point(295, 370), Size = new Size(580, 160) };

            grpAdd.Controls.Add(new Label { Text = "Тип:", Location = new Point(15, 30), AutoSize = true });
            cmbPrescType = new ComboBox { Location = new Point(60, 27), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPrescType.Items.AddRange(new object[] { "Медикаментозное", "Диагностическое", "Профилактическое" });
            cmbPrescType.SelectedIndex = 0;
            cmbPrescType.SelectedIndexChanged += CmbPrescType_SelectedIndexChanged;
            grpAdd.Controls.Add(cmbPrescType);

            grpAdd.Controls.Add(new Label { Text = "Название:", Location = new Point(255, 30), AutoSize = true });
            txtPrescTitle = new TextBox { Location = new Point(330, 27), Width = 230 };
            grpAdd.Controls.Add(txtPrescTitle);

            chkIsInjection = new CheckBox { Text = "Это инъекция (укол)", Location = new Point(15, 68), AutoSize = true };
            chkIsInjection.CheckedChanged += (s, e) => txtDosage.Enabled = !chkIsInjection.Checked;
            grpAdd.Controls.Add(chkIsInjection);

            grpAdd.Controls.Add(new Label { Text = "Дозировка:", Location = new Point(190, 70), AutoSize = true });
            txtDosage = new TextBox { Location = new Point(270, 67), Width = 110, Text = "500 мг" };
            grpAdd.Controls.Add(txtDosage);

            grpAdd.Controls.Add(new Label { Text = "Кол-во / Дней:", Location = new Point(395, 70), AutoSize = true });
            numCountOrDays = new NumericUpDown { Location = new Point(495, 67), Width = 65, Minimum = 1, Maximum = 60, Value = 5 };
            grpAdd.Controls.Add(numCountOrDays);

            btnAddPrescription = new Button { Text = "Добавить назначение в карту", Location = new Point(15, 110), Size = new Size(545, 35), BackColor = Color.LightSteelBlue };
            btnAddPrescription.Click += BtnAddPrescription_Click;
            grpAdd.Controls.Add(btnAddPrescription);

            tabWard.Controls.Add(grpAdd);

            tabs.TabPages.Add(tabAdmission);
            tabs.TabPages.Add(tabWard);
            this.Controls.Add(tabs);
        }
                private void LoadInitialData()
        {
            cmbDepartment.DataSource = Enum.GetValues(typeof(DepartmentType));
            cmbDutyDoctor.DataSource = _hospitalService.Doctors.Where(d => d.IsDutyDoctor).ToList();

            var allStaff = new List<MedicalStaff>();
            allStaff.AddRange(_hospitalService.Doctors);
            allStaff.AddRange(_hospitalService.Nurses);
            cmbExecutor.DataSource = allStaff;

            RefreshRecordsList();
        }

        private void RefreshRecordsList()
        {
            int selectedIndex = lstRecords.SelectedIndex;
            lstRecords.Items.Clear();

            foreach (var rec in _hospitalService.GetAllRecords())
            {
                string status = rec.IsDischarged ? "[ВЫПИСАН]" : "[В СТАЦИОНАРЕ]";
                lstRecords.Items.Add(new RecordListItem(rec, $"{status} {rec.Patient.FullName} ({rec.Department})"));
            }

            if (lstRecords.Items.Count > 0)
            {
                lstRecords.SelectedIndex = Math.Min(Math.Max(0, selectedIndex), lstRecords.Items.Count - 1);
            }
        }

        private void BtnAdmit_Click(object sender, EventArgs e)
        {
            try
            {
                var patient = new Patient
                {
                    FullName = txtPatientName.Text.Trim(),
                    Age = (int)numPatientAge.Value,
                    Phone = txtPatientPhone.Text.Trim()
                };

                var dept = (DepartmentType)cmbDepartment.SelectedItem;
                var dutyDoc = (Doctor)cmbDutyDoctor.SelectedItem;

                string message = _hospitalService.AdmitPatient(patient, dept, txtDiagnosis.Text.Trim(), dutyDoc);

                MessageBox.Show(message, "Успешная госпитализация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPatientName.Clear();
                txtPatientPhone.Clear();
                txtDiagnosis.Clear();
                RefreshRecordsList();
            }
            catch (HospitalException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LstRecords_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstRecords.SelectedItem is not RecordListItem item) return;
            var rec = item.Record;

            lblRecordInfo.Text = $"Пациент: {rec.Patient.FullName} ({rec.Patient.Age} лет) | Отделение: {rec.Department}\n" +
                                 $"Диагноз: {rec.PrimaryDiagnosis} | Лечащий врач: {rec.AttendingDoctor?.FullName}\n" +
                                 $"Поступил: {rec.AdmissionDate:dd.MM.yyyy HH:mm}" +
                                 (rec.IsDischarged ? $" | Выписан: {rec.DischargeDate:dd.MM.yyyy HH:mm}" : "");

            lstPrescriptions.Items.Clear();
            foreach (var p in rec.Prescriptions)
            {
                string execInfo = string.IsNullOrEmpty(p.PerformedBy) ? "" : $" -> {p.PerformedBy}";
                lstPrescriptions.Items.Add(new PrescriptionListItem(p, p.GetDetails() + execInfo));
            }
        }

        private void CmbPrescType_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idx = cmbPrescType.SelectedIndex;
            chkIsInjection.Enabled = (idx == 0);
            txtDosage.Enabled = (idx == 0 && !chkIsInjection.Checked);
            numCountOrDays.Enabled = (idx == 0 || idx == 2);
        }

        private void BtnAddPrescription_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstRecords.SelectedItem is not RecordListItem item)
                    throw new HospitalException("Сначала выберите пациента из списка слева!");

                Prescription presc = cmbPrescType.SelectedIndex switch
                {
                    0 => new MedicationPrescription
                    {
                        Title = txtPrescTitle.Text.Trim(),
                        IsInjection = chkIsInjection.Checked,
                        Dosage = txtDosage.Text.Trim(),
                        QuantityOrDays = (int)numCountOrDays.Value
                    },
                    1 => new DiagnosticPrescription
                    {
                        Title = txtPrescTitle.Text.Trim()
                    },
                    _ => new PreventivePrescription
                    {
                        Title = txtPrescTitle.Text.Trim(),
                        SessionsCount = (int)numCountOrDays.Value
                    }
                };

                _hospitalService.AddPrescription(item.Record.Id, presc);

                txtPrescTitle.Clear();
                LstRecords_SelectedIndexChanged(null, null);
            }
            catch (HospitalException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnExecutePrescription_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstRecords.SelectedItem is not RecordListItem recItem ||
                    lstPrescriptions.SelectedItem is not PrescriptionListItem prescItem)
                {
                    throw new HospitalException("Выберите пациента и конкретное назначение из списка!");
                }

                var executor = (MedicalStaff)cmbExecutor.SelectedItem;
                string message = _hospitalService.ExecutePrescription(recItem.Record.Id, prescItem.Prescription.Id, executor);

                MessageBox.Show(message, "Выполнено", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LstRecords_SelectedIndexChanged(null, null);
            }
            catch (HospitalException ex)
            {
                MessageBox.Show(ex.Message, "Нарушение правил больницы", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDischarge_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstRecords.SelectedItem is not RecordListItem recItem) return;

                string summary = _hospitalService.DischargePatient(recItem.Record.Id);

                RefreshRecordsList();
                MessageBox.Show(summary, "Выписной эпикриз сформирован", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (HospitalException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private class RecordListItem
        {
            public MedicalRecord Record { get; }
            private readonly string _text;
            public RecordListItem(MedicalRecord record, string text) { Record = record; _text = text; }
            public override string ToString() => _text;
        }

        private class PrescriptionListItem
        {
            public Prescription Prescription { get; }
            private readonly string _text;
            public PrescriptionListItem(Prescription prescription, string text) { Prescription = prescription; _text = text; }
            public override string ToString() => _text;
        }
    }
}
