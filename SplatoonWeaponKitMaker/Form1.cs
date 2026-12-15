using System.ComponentModel;

namespace SplatoonWeaponKitMaker
{
    public partial class Form1 : Form
    {
        private readonly Dictionary<string, List<MainWeapon>> _mainWeaponsByClass;
        private readonly List<SubWeapon> _subWeapons;
        private readonly List<SpecialWeapon> _specialWeapons;
        private readonly BindingList<WeaponKit> _createdKits = new();
        private static readonly IReadOnlyDictionary<string, string> WeaponImageFiles =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Splattershot"] = "SplattershotImage.png",
                [".96 Gal"] = "96GalImage.png",
                ["H-3 Nozzlenose"] = "H3NozzlenoseImage.png",
                ["Aerospray"] = "AerosprayImage.png",
                ["Blaster"] = "BlasterImage.png",
                ["Range Blaster"] = "RangeBlasterImage.png",
                ["Clash Blaster"] = "ClashBlasterImage.png",
                ["Rapid Blaster Pro"] = "RapidBlasterProImage.png",
                ["Splat Charger"] = "SplatChargerImage.png",
                ["E-Liter 4k Scope"] = "Eliter4kScopeImage.png",
                ["Squiffer"] = "SquifferImage.png",
                ["Bamboozler 14"] = "BamboozlerImage.png",
                ["Splat Bomb"] = "SplatBombImage.png",
                ["Point Sensor"] = "PointSensorImage.png",
                ["Sprinkler"] = "SprinklerImage.png",
                ["Trizooka"] = "TrizookaImage.jpg",
                ["Kraken Royale"] = "KrakenRoyaleImage.png",
                ["Big Bubbler"] = "BigBubblerImage.jpg"
            };


        public Form1(
            Dictionary<string, List<MainWeapon>> mainWeaponsByClass,
            List<SubWeapon> subWeapons,
            List<SpecialWeapon> specialWeapons)

        {

            InitializeComponent();
            MainWeaponPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            SubWeaponPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            SpecialWeaponPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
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
            SpecialWeaponSelectionBox.DisplayMember = nameof(SpecialWeapon.Name);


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
                SetPicture(MainWeaponPictureBox, null);
                return;
            }

            MainWeaponStatBox.Text = main.PrintStats();
            SetPicture(MainWeaponPictureBox, main.weaponName);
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
                SetPicture(SubWeaponPictureBox, null);
                return;
            }

            SubWeaponStatBox.Text = sub.PrintStats();
            SetPicture(SubWeaponPictureBox, sub.Name);
        }

        private void SpecialWeaponSelectionBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateSpecialWeaponUI();
        }

        private void UpdateSpecialWeaponUI()
        {
            if (SpecialWeaponSelectionBox.SelectedItem is not SpecialWeapon special)
            {
                SpecialWeaponStatBox.Text = "-";
                SetPicture(SpecialWeaponPictureBox, null);
                return;
            }

            SpecialWeaponStatBox.Text = special.PrintStats();
            SetPicture(SpecialWeaponPictureBox, special.Name);
        }

        private static void SetPicture(PictureBox pictureBox, string? weaponName)
        {
            Image? previousImage = pictureBox.Image;
            pictureBox.Image = LoadWeaponImage(weaponName);
            previousImage?.Dispose();
        }

        private static Image? LoadWeaponImage(string? weaponName)
        {
            if (weaponName is null || !WeaponImageFiles.TryGetValue(weaponName, out string? fileName))
            {
                return null;
            }

            string imagePath = Path.Combine(AppContext.BaseDirectory, "Images", fileName);
            if (!File.Exists(imagePath))
            {
                return null;
            }

            using FileStream stream = File.OpenRead(imagePath);
            using Image sourceImage = Image.FromStream(stream);
            return new Bitmap(sourceImage);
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
