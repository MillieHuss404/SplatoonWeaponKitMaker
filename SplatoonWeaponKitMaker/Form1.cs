using System.ComponentModel;

namespace SplatoonWeaponKitMaker
{
    public partial class Form1 : Form
    {
        private readonly Dictionary<string, List<MainWeapon>> _mainWeaponsByClass;
        private readonly List<SubWeapon> _subWeapons;
        private readonly List<SpecialWeapon> _specialWeapons;
        private readonly BindingList<WeaponKit> _createdKits = new();


        public Form1(
            Dictionary<string, List<MainWeapon>> mainWeaponsByClass,
            List<SubWeapon> subWeapons,
            List<SpecialWeapon> specialWeapons)

        {

            InitializeComponent();
            _mainWeaponsByClass = mainWeaponsByClass;
            _subWeapons = subWeapons;
            _specialWeapons = specialWeapons;

            BindControls();
            WireEvents();
            RefreshWeaponsForSelectedClass();
            UpdateSubWeaponUI();
            UpdateSpecialWeaponUI();


        }

        private void BindControls()
        {
            WeaponClassBox.DataSource = _mainWeaponsByClass.Keys.ToList();

            SubWeaponSelectionBox.DataSource = _subWeapons;
            SubWeaponSelectionBox.DisplayMember = nameof(SubWeapon.Name);

            SpecialWeaponSelectionBox.DataSource = _specialWeapons;
            SubWeaponSelectionBox.DisplayMember = nameof(SpecialWeapon.Name);


        }

        private void WireEvents()
        {
            WeaponClassBox.SelectedIndexChanged += WeaponClassBox_SelectedIndexChanged;
            WeaponSelectBox.SelectedIndexChanged += WeaponSelectBox_SelectedIndexChanged;
            SubWeaponSelectionBox.SelectedIndexChanged += SubWeaponSelectionBox_SelectedIndexChanged;
            SpecialWeaponSelectionBox.SelectedIndexChanged += SpecialWeaponSelectionBox_SelectedIndexChanged;
            CreateButton.Click += CreateButton_Click;

        }

        private void WeaponClassBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            RefreshWeaponsForSelectedClass();
        }

        private void RefreshWeaponsForSelectedClass()
        {
            if (WeaponClassBox.SelectedItem is string selectedClass && _mainWeaponsByClass.TryGetValue(selectedClass, out var weapons))
            {
                WeaponSelectBox.DataSource = null;
                WeaponSelectBox.DataSource = weapons;
                WeaponSelectBox.DisplayMember = nameof(MainWeapon.weaponName);
            }
            else
            {
                WeaponSelectBox.DataSource = null;
            }
            UpdateMainWeaponUI();
        }
        private void WeaponSelectBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateMainWeaponUI();
        }

        private void UpdateMainWeaponUI()
        {
            if (WeaponSelectBox.SelectedItem is not MainWeapon main)
            {
                MainWeaponStatBox.Text = "-";
                MainWeaponPictureBox.Image = null;
                return;
            }

            MainWeaponStatBox.Text = main.PrintStats();
        }

        private void SubWeaponSelectionBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateSubWeaponUI();
        }

        private void UpdateSubWeaponUI()
        {
            if (SubWeaponSelectionBox.SelectedItem is not SubWeapon sub)
            {
                SubWeaponStatBox.Text = "-";
                SubWeaponPictureBox.Image = null;
                return;
            }

            SubWeaponStatBox.Text = sub.PrintStats();
        }

        private void SpecialWeaponSelectionBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateSpecialWeaponUI();
        }

        private void UpdateSpecialWeaponUI()
        {
            if (SpecialWeaponSelectionBox.SelectedItem is not SpecialWeapon special)
            {
                SubWeaponStatBox.Text = "-";
                SubWeaponPictureBox.Image = null;
                return;
            }

            SpecialWeaponStatBox.Text = special.PrintStats();
        }


        private void CreateButton_Click(object? sender, EventArgs e)
        {
            if (WeaponSelectBox.SelectedItem is not MainWeapon main || SubWeaponSelectionBox.SelectedItem is not SubWeapon sub || SpecialWeaponSelectionBox.SelectedItem is not SpecialWeapon special)
            {
                MessageBox.Show("Select a main weapon, sub weapon, and special weapon first.");
                return;
            }

            if (string.IsNullOrWhiteSpace(KitNameTextBox.Text))
            {
                MessageBox.Show("Enter a weapon kit name first.");
                return;
            }

            if (!int.TryParse(PointsPerSpecialBox.Text.Trim(), out int pointsPerSpecial) || pointsPerSpecial <= 0)
            {
                MessageBox.Show("Enter a valid positive number for Points Per Special.");
                PointsPerSpecialBox.Focus();
                return;
            }
            string kitName = KitNameTextBox.Text.Trim();
            var newKit = new WeaponKit(kitName, main, sub, special, pointsPerSpecial);
            _createdKits.Add(newKit);

            MessageBox.Show("Weapon Kit Created");
        }




        /*private void WeaponClassBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }*/

        /*private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }*/

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void MainWeaponStatBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
