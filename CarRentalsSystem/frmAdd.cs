using CarRentalsSystem.Database;
using CarRentalsSystem.WindowsForm;
using Guna.UI2.WinForms;
using Org.BouncyCastle.Crypto.Digests;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace CarRentalsSystem
{
    public partial class frmAdd : Form
    {
        private FormMode _mode;

        public frmAdd() : this(FormMode.Customer) { }

        public frmAdd(FormMode mode)
        {
            InitializeComponent();
            _mode = mode;
            ConfigureFor(mode);
        }
        private void ConfigureFor(FormMode mode)
        {
            // Hide everything first (recursively)
            SetAllControlsVisible(this.Controls, false);

            // Always show the main title label and set its text
            if (this.Controls.Contains(label1))
            {
                label1.Visible = true;
                label1.Text = (mode == FormMode.Customer) ? "Full Name" : " Brand";

                if (mode == FormMode.Customer)
                {
                    // Show customer fields (adjust names to match your designer if needed)
                    label2.Visible = true; CustomerBox .Visible = true;   // Name
                    label5.Visible = true; dateTimePicker1.Visible = true; // DOB
                    label4.Visible = true; radioButton1.Visible = true; radioButton2.Visible = true; // Gender
                    label6.Visible = true; EmailBox.Visible = true;   // Address
                    label7.Visible = true; PhoneNoBox.Visible = true;   // License No
                    label3.Visible = true; addressBox.Visible = true;   // Contact / Phone
                    label8.Visible = true; LicenseBox.Visible = true;   // Email or additional contact
                    button1.Visible = true; // OK button

                    // attach digit-only handler for phone and license fields to avoid non-digit input
                    PhoneNoBox.KeyPress -= DigitsOnly_KeyPress; 
                     

                    // attach letter-only handler for name if desired
                    CustomerBox.KeyPress -= LetterOnly_KeyPress; CustomerBox.KeyPress += LetterOnly_KeyPress;
                }
                else // Vehicle
                {
                    label9.Visible = true; BrandBox.Visible = true;
                    label10.Visible = true; ModelBox.Visible = true;
                    label11.Visible = true; CartypeBox.Visible = true;
                    label12.Visible = true; StatusBox.Visible = true;
                    label13.Visible = true; ColorBox.Visible = true;
                    label14.Visible = true; DailyRateBox.Visible = true;
                    label15.Visible = true; MileageBox.Visible = true;
                    button1.Visible = false; // OK button

                    // leave gender/dob hidden for vehicle
                }
            }
        }

        private void SetAllControlsVisible(Control.ControlCollection controls, bool visible)
        {
            foreach (Control c in controls)
            {
                c.Visible = visible;
                if (c.HasChildren) SetAllControlsVisible(c.Controls, visible);
            }
        }

        public FormMode Mode => _mode;

        private void frmAddCustomer_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (_mode == FormMode.Customer)
                {
                    string name = CustomerBox.Text.Trim();
                    DateTime dob = dateTimePicker1.Value.Date;
                    string gender = radioButton1.Checked ? "Male" : (radioButton2.Checked) ? "Female" : "";
                    string address = addressBox.Text.Trim();
                    string licenseNo = LicenseBox.Text.Trim(); // This is now a string
                    string phone = PhoneNoBox.Text.Trim();
                    string email = EmailBox.Text.Trim();

                    // --- Basic Validations ---
                    if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(address))
                    {
                        MessageBox.Show("Please fill in all required fields (Name, Address).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(licenseNo))
                    {
                        MessageBox.Show("Please enter a license number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Accurate age calculation
                    int age = DateTime.Now.Year - dob.Year;
                    if (dob > DateTime.Now.AddYears(-age)) age--;
                    if (age < 18)
                    {
                        MessageBox.Show("Customer must be at least 18 years old.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Phone: require exactly 11 digits
                    string phoneDigits = new string(phone.Where(char.IsDigit).ToArray());
                    if (phoneDigits.Length != 11)
                    {
                        MessageBox.Show("Phone number must contain exactly 11 digits.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Basic email validation if provided
                    if (!string.IsNullOrWhiteSpace(email) && !IsValidEmail(email))
                    {
                        MessageBox.Show("Please enter a valid email address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // --- Database Operations ---

                    // Call AddCustomer, which now returns the new customer ID
                    int newCustomerId = dbConnection.Instance.AddCustomer(name, dob, gender, address, licenseNo); // Ensure Instance is used if AddCustomer is not static

                    if (newCustomerId > 0) // If customer was added successfully (an ID was returned)
                    {
                        MessageBox.Show("Customer added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Attempt to save contact using the newCustomerId
                        bool contactAdded = dbConnection.AddContact(phoneDigits, string.IsNullOrWhiteSpace(email) ? null : email, newCustomerId);
                        if (!contactAdded)
                        {
                            MessageBox.Show("Customer saved but adding contact failed.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            MessageBox.Show("Customer and contact added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CustomerBox.Clear();
                            radioButton1.Checked = false;
                            radioButton2.Checked = false;
                            addressBox.Clear();
                            LicenseBox.Clear();
                            PhoneNoBox.Clear();
                            EmailBox.Clear();
                        }
                    }
                    else 
                    {
                        MessageBox.Show("Failed to add customer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else // Vehicle
                {
                    string brand = BrandBox.Text.Trim();
                    string model = ModelBox.Text.Trim();
                    string cartype = CartypeBox.Text.Trim();
                    string status = StatusBox.Text.Trim();
                    string color = ColorBox.Text.Trim();
                    string mileageText = MileageBox.Text.Trim();
                    string dailyRateText = DailyRateBox.Text.Trim();

                    if (string.IsNullOrWhiteSpace(brand) || string.IsNullOrWhiteSpace(model))
                    {
                        MessageBox.Show("Please fill in at least brand and model.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (!double.TryParse(dailyRateText, System.Globalization.NumberStyles.AllowDecimalPoint, System.Globalization.CultureInfo.InvariantCulture, out double dailyRate))
                    {
                        MessageBox.Show("Please enter a valid daily rate (numeric).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (!int.TryParse(mileageText, out int currentMileage))
                    {
                        MessageBox.Show("Please enter a valid current mileage (integer).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    bool added = dbConnection.AddVehicle(brand, model, cartype, status, color, dailyRate, currentMileage);
                    if (added)
                    {
                        MessageBox.Show("Vehicle added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        BrandBox.Clear();
                        ModelBox.Clear();
                        CartypeBox.Clear();
                        StatusBox.Clear();
                        ColorBox.Clear();
                        DailyRateBox.Clear();
                        MileageBox.Clear();

                    }
                    else
                    {
                        MessageBox.Show("Failed to add vehicle.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

      
        private void LetterOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            char c = e.KeyChar;
            if (!(char.IsLetter(c) || c == ' ' || c == '-' || c == '\''))
            {
                e.Handled = true;
            }
        }

        // Prevent non-digit input (for phone/license fields)
        private void DigitsOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // basic email regex
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            try
            {
                return Regex.IsMatch(email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                    RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
            }
            catch
            {
                return false;
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void CustomerBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }


}
