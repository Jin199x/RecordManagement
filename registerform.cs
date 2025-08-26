using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BCrypt.Net;
using System.Text.RegularExpressions;
using System.Data.SqlClient;

namespace RECOMANAGESYS
{
    public partial class registerform : Form
    {
        private const int MinimumPasswordLength = 8;
        private const int ContactNumberLength = 11;

        public registerform()
        {
            InitializeComponent();
        }
        private void label5_Click(object sender, EventArgs e)
        {


        }

        private void registerform_Load(object sender, EventArgs e)
        {
            LoadRolesIntoComboBox();
        }

        private void LoadRolesIntoComboBox()
        {
            try
            {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                    conn.Open();
                    string query = @"SELECT RoleId, RoleName FROM TBL_Roles 
                                      WHERE RoleName != 'President' OR NOT EXISTS (
                                      SELECT 1 FROM Users U 
                                      JOIN TBL_Roles R ON U.RoleId = R.RoleId 
                                      WHERE R.RoleName = 'President')  ORDER BY RoleName";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbRole.DataSource = dt;
                        cmbRole.DisplayMember = "RoleName";
                        cmbRole.ValueMember = "RoleId";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading roles: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnregister_Click(object sender, EventArgs e)
        {
            if (!ValidateRegistrationInputs())
                return;

            try
            {
                RegisterNewUser();
                MessageBox.Show("Registration Successful! You can now log in.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Registration Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateRegistrationInputs()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPass.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmpass.Text) ||
                string.IsNullOrWhiteSpace(txtFname.Text) ||
                string.IsNullOrWhiteSpace(txtLname.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtContactnum.Text))
            {
                MessageBox.Show("Please fill in all required fields.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!Regex.IsMatch(txtUsername.Text, @"^[a-zA-Z0-9]+$"))
            {
                MessageBox.Show("Username must be alphanumeric.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (txtPass.Text.Length < MinimumPasswordLength)
            {
                MessageBox.Show($"Password must be at least {MinimumPasswordLength} characters.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (txtPass.Text != txtConfirmpass.Text)
            {
                MessageBox.Show("Passwords do not match.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Invalid email address.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!Regex.IsMatch(txtContactnum.Text, @"^\d{" + ContactNumberLength + "}$"))
            {
                MessageBox.Show($"Contact number must be exactly {ContactNumberLength} digits.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void RegisterNewUser()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"INSERT INTO Users 
                                 (Username, PasswordHash, Firstname, Lastname, MiddleName, RoleId, 
                                  CompleteAddress, ContactNumber, EmailAddress) 
                                 VALUES 
                                 (@username, @password_hash, @firstName, @lastName, @middleName, 
                                  @roleId, @address, @contactNumber, @email)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@password_hash", BCrypt.Net.BCrypt.HashPassword(txtPass.Text));
                    cmd.Parameters.AddWithValue("@firstName", txtFname.Text.Trim());
                    cmd.Parameters.AddWithValue("@lastName", txtLname.Text.Trim());
                    cmd.Parameters.AddWithValue("@middleName", (object)txtMname.Text ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@roleId", cmbRole.SelectedValue);
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@contactNumber", txtContactnum.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
/*
 --CREATE TABLE TBL_Roles (
    RoleId INT PRIMARY KEY IDENTITY(1,1),
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);

-- CREATE PERMISSIONS TABLE
CREATE TABLE TBL_Permissions (
    PermissionId INT PRIMARY KEY IDENTITY(1,1),
    PermissionName NVARCHAR(100) NOT NULL UNIQUE
);

-- CREATE ROLE-PERMISSIONS JUNCTION TABLE
CREATE TABLE TBL_RolePermissions (
    RoleId INT NOT NULL FOREIGN KEY REFERENCES TBL_Roles(RoleId),
    PermissionId INT NOT NULL FOREIGN KEY REFERENCES TBL_Permissions(PermissionId),
    PRIMARY KEY (RoleId, PermissionId)
);

-- CREATE USERS TABLE 
CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Firstname NVARCHAR(50) NOT NULL,
    Lastname NVARCHAR(50) NOT NULL,
    MiddleName NVARCHAR(50) NULL,
    RoleId INT NOT NULL FOREIGN KEY REFERENCES TBL_Roles(RoleId),
    CompleteAddress NVARCHAR(255) NULL,
    ContactNumber NVARCHAR(20) NULL,
    EmailAddress NVARCHAR(100) NULL
);

-- insert to TBL_Roles
INSERT INTO TBL_Roles (RoleName) VALUES
('President'),
('Vice President'),
('Secretary'),
('Treasurer'),
('Auditor'),
('PRO'),
('Member');

-- insert to  TBL_Permissions
INSERT INTO TBL_Permissions (PermissionName) VALUES
('CanRegisterAccount'),
('CanAccessProfiles'),
('CanAccessVisitorLog'),
('CanAccessMonthlyDues'),
('CanAccessScheduling'),
('CanAccessAnnouncements'),
('CanAccessDocuments'),
('CanEditMonthlyDues'),
('CanPostAnnouncements');



--for president
INSERT INTO TBL_RolePermissions (RoleId, PermissionId)
SELECT (SELECT RoleId FROM TBL_Roles WHERE RoleName = 'President'), PermissionId 
FROM TBL_Permissions;

-- Vice President 
INSERT INTO TBL_RolePermissions (RoleId, PermissionId)
SELECT (SELECT RoleId FROM TBL_Roles WHERE RoleName = 'Vice President'), PermissionId 
FROM TBL_Permissions;

-- Secretary 
INSERT INTO TBL_RolePermissions (RoleId, PermissionId)
SELECT (SELECT RoleId FROM TBL_Roles WHERE RoleName = 'Secretary'), PermissionId 
FROM TBL_Permissions;

-- Treasurer
INSERT INTO TBL_RolePermissions (RoleId, PermissionId)
SELECT (SELECT RoleId FROM TBL_Roles WHERE RoleName = 'Treasurer'), PermissionId 
FROM TBL_Permissions 
WHERE PermissionName IN (
    'CanAccessMonthlyDues',
    'CanEditMonthlyDues',
    'CanAccessScheduling',
    'CanAccessAnnouncements'
);




-- Auditor: 
INSERT INTO TBL_RolePermissions (RoleId, PermissionId)
SELECT (SELECT RoleId FROM TBL_Roles WHERE RoleName = 'Auditor'), PermissionId 
FROM TBL_Permissions 
WHERE PermissionName IN (
    'CanAccessMonthlyDues',
    'CanEditMonthlyDues',
    'CanAccessAnnouncements'
);

-- PRO: 
INSERT INTO TBL_RolePermissions (RoleId, PermissionId)
SELECT (SELECT RoleId FROM TBL_Roles WHERE RoleName = 'PRO'), PermissionId 
FROM TBL_Permissions 
WHERE PermissionName IN (
    'CanAccessVisitorLog',
    'CanAccessScheduling',
    'CanAccessAnnouncements',
    'CanPostAnnouncements'
);

--creating homeowners table
CREATE TABLE Homeowners (
	HomeownerId INT PRIMARY KEY IDENTITY(1,1),
	FullName NVARCHAR(100) NOT NULL,
	Address NVARCHAR(255) NOT NULL,
	ContactNumber NVARCHAR(20),
	Status NVARCHAR(20) NOT NULL DEFAULT 'Active' -- Active or Inactive
);

--monthly dues table
CREATE TABLE MonthlyDues (
	DueId INT PRIMARY KEY IDENTITY(1,1),
	HomeownerId INT FOREIGN KEY REFERENCES Homeowners(HomeownerId),
	PaymentDate DATE NOT NULL,
	AmountPaid DECIMAL(10,2) NOT NULL,
	DueRate DECIMAL(10,2) NOT NULL,
	MonthCovered VARCHAR(20) NOT NULL, -- ex: 'August 2025'
	Remarks NVARCHAR(255) NULL
);


-- for announcement storage
CREATE TABLE Announcements (
    Id INT PRIMARY KEY IDENTITY(1,1),    -- Auto-increment ID
    Title NVARCHAR(200) NOT NULL,        -- Title of announcement
    Message NVARCHAR(MAX) NOT NULL,      -- Body text
    DatePosted DATETIME DEFAULT GETDATE() -- Auto date when posted
);
*/
