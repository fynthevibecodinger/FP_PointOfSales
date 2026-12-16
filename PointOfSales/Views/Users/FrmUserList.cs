using System;
using System.Collections.Generic;
using System.Windows.Forms;
using PointOfSales.Controllers;
using PointOfSales.Models.Entity;
using PointOfSales.UI;
using PointOfSales.Views.Common;

namespace PointOfSales.Views.Users
{
    public partial class FrmUserList : Form
    {
        private readonly UserController _userController = new UserController();
        private readonly User _currentUser;

        public FrmUserList() : this(null)
        {
        }

        public FrmUserList(User currentUser)
        {
            InitializeComponent();
            ApplyTheme();
            _currentUser = currentUser;
            txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    LoadUsers();
                }
            };
            LoadUsers();
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelHeader.BackColor = Theme.Surface;
            panelToolbar.BackColor = Theme.Surface;
            panelGridCard.BackColor = Theme.Surface;
            panelStatusBar.BackColor = Theme.SurfaceMuted;

            lblHeaderTitle.ForeColor = Theme.TextPrimary;
            lblHeaderSub.ForeColor = Theme.TextSecondary;
            lblTotalUsers.ForeColor = Theme.TextSecondary;
            lblHint.ForeColor = Theme.TextMuted;

            Theme.StylePrimaryButton(btnAdd);
            Theme.StyleSecondaryButton(btnEdit);
            Theme.StyleDangerButton(btnDeactivateDelete);
            Theme.StyleSecondaryButton(btnRefresh);
            Theme.StyleSecondaryButton(btnSearch);
            Theme.StyleGrid(dgvUsers);
        }

        private void LoadUsers()
        {
            string roleFilter = cmbRole.SelectedItem != null ? cmbRole.SelectedItem.ToString() : "Semua";
            List<User> users = _userController.GetAll(txtSearch.Text, roleFilter);
            dgvUsers.Rows.Clear();

            foreach (User u in users)
            {
                int idx = dgvUsers.Rows.Add(
                    u.Id,
                    u.Username,
                    u.FullName,
                    u.Role,
                    u.IsActive ? "Aktif" : "Nonaktif");
                dgvUsers.Rows[idx].Tag = u;
            }

            lblTotalUsers.Text = string.Format("Total: {0} pengguna", users.Count);
        }

        private User GetSelectedUser()
        {
            if (dgvUsers.CurrentRow == null) return null;
            return dgvUsers.CurrentRow.Tag as User;
        }

        private void EditSelectedUser()
        {
            User selected = GetSelectedUser();
            if (selected == null)
            {
                FrmNotification.ShowWarning(this, "Pilih Pengguna", "Silakan pilih pengguna yang ingin diubah.");
                return;
            }

            using (FrmUserEntry form = new FrmUserEntry(selected))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawCardBorder(sender, e);
        }

        private void Header_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawBottomBorder(sender, e);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (FrmUserEntry form = new FrmUserEntry())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditSelectedUser();
        }

        private void btnDeactivateDelete_Click(object sender, EventArgs e)
        {
            User selected = GetSelectedUser();
            if (selected == null)
            {
                FrmNotification.ShowWarning(this, "Pilih Pengguna", "Silakan pilih pengguna terlebih dahulu.");
                return;
            }

            if (_currentUser != null && selected.Id == _currentUser.Id)
            {
                FrmNotification.ShowWarning(this, "Aksi Ditolak", "Anda tidak dapat menonaktifkan akun yang sedang digunakan.");
                return;
            }

            bool targetActive = !selected.IsActive;
            string title = targetActive ? "Aktifkan Pengguna" : "Nonaktifkan Pengguna";
            string msg = targetActive
                ? string.Format("Aktifkan kembali akun \"{0}\"?", selected.Username)
                : string.Format("Nonaktifkan akun \"{0}\"? Pengguna tidak dapat login saat nonaktif.", selected.Username);

            if (!FrmConfirmDialog.ShowConfirm(this, title, msg, targetActive ? "Aktifkan" : "Nonaktifkan"))
            {
                return;
            }

            if (!_userController.SetActiveStatus(selected.Id, targetActive, out string error))
            {
                FrmNotification.ShowError(this, "Gagal", error);
                return;
            }

            LoadUsers();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbRole.SelectedIndex = 0;
            LoadUsers();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void dgvUsers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditSelectedUser();
            }
        }
    }
}
