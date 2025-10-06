using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BTB6_01.Model;

namespace BTB6_01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadFaculties();
            LoadStudents();
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
        }

        private void LoadFaculties()
        {
            using (var db = new model1())
            {
                var faculties = db.Faculty.ToList();
                comboBoxKhoa.DataSource = faculties;
                comboBoxKhoa.DisplayMember = "FacultyName";
                comboBoxKhoa.ValueMember = "FacultyID";
                comboBoxKhoa.SelectedIndex = -1;
            }
        }

        private void LoadStudents()
        {
            using (var db = new model1())
            {
                var students = db.Student
                    .Select(s => new
                    {
                        s.StudentID,
                        s.FullName,
                        s.AverageScore,
                        FacultyName = s.Faculty.FacultyName 
                    })
                    .ToList();
                dataGridView1.DataSource = students;
            }
        }

        private void ResetInput()
        {
            txtStudentID.Clear();
            txtFullName.Clear();
            txtAverageScore.Clear();
            comboBoxKhoa.SelectedIndex = -1;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtStudentID.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtAverageScore.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return false;
            }
            if (txtStudentID.Text.Length != 10)
            {
                MessageBox.Show("Mã số sinh viên phải có 10 ký tự!");
                return false;
            }
            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                using (var db = new model1())
                {
                    string studentId = txtStudentID.Text.Trim();
                    if (db.Student.Any(s => s.StudentID.ToString() == studentId))
                    {
                        MessageBox.Show("Mã số sinh viên đã tồn tại!");
                        return;
                    }

                    var student = new Student
                    {
                        StudentID = int.Parse(studentId),
                        FullName = txtFullName.Text.Trim(),
                        AverageScore = double.Parse(
                            txtAverageScore.Text.Trim().Replace(',', '.'),
                            CultureInfo.InvariantCulture
                        ),
                        FacultyID = (int)comboBoxKhoa.SelectedValue
                    };
                    db.Student.Add(student);
                    db.SaveChanges();
                    MessageBox.Show("Thêm mới dữ liệu thành công!");
                    LoadStudents();
                    ResetInput();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                using (var db = new model1())
                {
                    string studentId = txtStudentID.Text.Trim();
                    var student = db.Student.FirstOrDefault(s => s.StudentID.ToString() == studentId);
                    if (student == null)
                    {
                        MessageBox.Show("Không tìm thấy MSSV cần sửa!");
                        return;
                    }

                    student.FullName = txtFullName.Text.Trim();
                    student.AverageScore = double.Parse(
                        txtAverageScore.Text.Trim().Replace(',', '.'),
                        CultureInfo.InvariantCulture
                    );
                    student.FacultyID = (int)comboBoxKhoa.SelectedValue;
                    db.SaveChanges();
                    MessageBox.Show("Cập nhật dữ liệu thành công!");
                    LoadStudents();
                    ResetInput();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string studentId = txtStudentID.Text.Trim();
            try
            {
                using (var db = new model1())
                {
                    var student = db.Student.FirstOrDefault(s => s.StudentID.ToString() == studentId);
                    if (student == null)
                    {
                        MessageBox.Show("Không tìm thấy MSSV cần xóa!");
                        return;
                    }

                    var result = MessageBox.Show("Bạn có chắc muốn xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        db.Student.Remove(student);
                        db.SaveChanges();
                        MessageBox.Show("Xóa sinh viên thành công!");
                        LoadStudents();
                        ResetInput();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.DataBoundItem != null)
            {
                dynamic student = dataGridView1.CurrentRow.DataBoundItem;
                txtStudentID.Text = student.StudentID.ToString();
                txtFullName.Text = student.FullName;
                txtAverageScore.Text = Convert.ToDouble(student.AverageScore).ToString(CultureInfo.InvariantCulture);

                using (var db = new model1())
                {
                    int studentId = int.Parse(student.StudentID.ToString());
                    var stu = db.Student.FirstOrDefault(s => s.StudentID == studentId);
                    if (stu != null && stu.FacultyID.HasValue)
                        comboBoxKhoa.SelectedValue = stu.FacultyID.Value;
                    else
                        comboBoxKhoa.SelectedIndex = -1;
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                this.Close();
        }
    }
}
