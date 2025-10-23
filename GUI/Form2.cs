using BUS;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class frmMajorRegister : Form
    {
        private readonly StudentService studentService = new StudentService();
        private readonly FacultyService facultyService = new FacultyService();
        private readonly MajorService majorService = new MajorService();
        public frmMajorRegister()
        {
            InitializeComponent();

            this.Load += frmMajorRegister_Load;
            btnDK.Click += btnDK_Click;     
        }

        private void frmMajorRegister_Load(object sender, EventArgs e)
        {
            try
            {
                // Load danh sách khoa
                var listFac = facultyService.GetAll();
                cmbKhoa.DataSource = listFac;
                cmbKhoa.DisplayMember = "FacultyName";
                cmbKhoa.ValueMember = "FacultyID";

                // Load chuyên ngành tương ứng với khoa đầu tiên
                int selectedFacId = (int)cmbKhoa.SelectedValue;
                LoadMajorList(selectedFacId);

                // Load sinh viên chưa đăng ký chuyên ngành
                var listStudent = studentService.GetAllHasNoMajor();
                BindGrid(listStudent);

                // Khi chọn khoa -> load lại danh sách chuyên ngành
                cmbKhoa.SelectedIndexChanged += (s, ev) =>
                {
                    if (cmbKhoa.SelectedValue != null)
                    {
                        LoadMajorList((int)cmbKhoa.SelectedValue);
                    }
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        private void LoadMajorList(int facultyId)
        {
            var listMajors = majorService.GetAllBYFaculty(facultyId);
            cmbChuyenNganh.DataSource = listMajors;
            cmbChuyenNganh.DisplayMember = "Name";
            cmbChuyenNganh.ValueMember = "MajorID";
        }

        private void BindGrid(List<Student> list)
        {
            dgvRegister.Rows.Clear();
            foreach (var s in list)
            {
                int index = dgvRegister.Rows.Add();
                dgvRegister.Rows[index].Cells["colCheck"].Value = false; // cột checkbox “Chọn”
                dgvRegister.Rows[index].Cells["colMSSV"].Value = s.StudentID;
                dgvRegister.Rows[index].Cells["colHoTen"].Value = s.FullName;
                dgvRegister.Rows[index].Cells["colKhoa"].Value = s.Faculty?.FacultyName;
                dgvRegister.Rows[index].Cells["colDTB"].Value = s.AverageScore;
            }
        }

        private void btnDK_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbChuyenNganh.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn chuyên ngành!");
                    return;
                }

                int majorId = (int)cmbChuyenNganh.SelectedValue;
                int count = 0;

                foreach (DataGridViewRow row in dgvRegister.Rows)
                {
                    bool selected = row.Cells["colCheck"].Value != null && (bool)row.Cells["colCheck"].Value;
                    if (selected)
                    {
                        string studentId = row.Cells["colMSSV"].Value.ToString();
                        studentService.RegisterMajor(studentId, majorId);
                        count++;
                    }
                }

                MessageBox.Show($"Đã đăng ký chuyên ngành cho {count} sinh viên!", "Thông báo");
                var list = studentService.GetAllHasNoMajor();
                BindGrid(list);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng ký: " + ex.Message);
            }
        }
    }
}
