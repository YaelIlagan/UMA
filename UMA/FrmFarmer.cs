using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using UMA.Core;

namespace UMA
{
    // Add or edit a farmer (same rules as the website)
    internal partial class FrmFarmer : Form
    {
        private readonly int? _id;
        private readonly TextBox _name = new(), _contact = new(), _location = new() { MaxLength = 150 }, _schedule = new() { MaxLength = 100 };
        private readonly NumericUpDown _rating = new() { Maximum = 100 };

        public FrmFarmer(int? id = null)
        {
            _id = id;
            Text = id == null ? "Add Farmer" : "Edit Farmer";
            AutoSize = true; AutoSizeMode = AutoSizeMode.GrowAndShrink;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;

            var table = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, Padding = new Padding(12) };
            void Row(string label, Control input)
            {
                input.Width = 250;
                table.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left });
                table.Controls.Add(input);
            }
            Row("Name", _name);
            Row("Contact number", _contact);
            Row("Farm location", _location);
            Row("Harvest schedule", _schedule);
            Row("Reliability (0-100)", _rating);

            var save = new Button { Text = "Save", AutoSize = true, Anchor = AnchorStyles.Right };
            save.Click += async (_, _) => await Save();
            table.Controls.Add(save, 1, 5);
            Controls.Add(table);
            AcceptButton = save;
            Load += async (_, _) => await Fill();
        }

        private async Task Fill()
        {
            if (_id == null) return;
            try
            {
                using var db = Db.Open();
                var f = await db.Farmers.FindAsync(_id.Value);
                if (f == null) { Close(); return; }
                _name.Text = f.Name;
                _contact.Text = f.ContactNumber;
                _location.Text = f.FarmLocation;
                _schedule.Text = f.HarvestSchedule;
                _rating.Value = f.ReliabilityRating;
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); Close(); }
        }

        private async Task Save()
        {
            string name = _name.Text.Trim(), contact = _contact.Text.Trim(),
                   location = _location.Text.Trim(), schedule = _schedule.Text.Trim();

            if (name.Length == 0) { Ui.Error("Name is required."); return; }
            if (contact.Length == 0) { Ui.Error("Contact number is required."); return; }

            if (name.Length < 2 || name.Length > 100 || !Regex.IsMatch(name, @"^\p{L}[\p{L}\p{M}.' \-]*$"))
            { Ui.Error("Name must be 2-100 characters: letters, spaces and . ' - only."); return; }

            var digits = new string(contact.Where(char.IsDigit).ToArray());
            if (digits.StartsWith("63") && digits.Length == 12) digits = "0" + digits[2..];
            if (!Regex.IsMatch(contact, @"^[0-9+()\- ]+$") || digits.Length != 11 || !digits.StartsWith("09"))
            { Ui.Error("Contact number must be 11 digits starting with 09."); return; }

            if (location.Length == 0 || schedule.Length == 0)
            { Ui.Error("Farm location and harvest schedule are required."); return; }

            try
            {
                using var db = Db.Open();
                if (await db.Farmers.AnyAsync(f => f.Name == name && f.FarmerId != _id && f.DeletedAt == null))
                { Ui.Error("A farmer with that name already exists."); return; }

                var farmer = _id == null ? new Farmer() : await db.Farmers.FirstOrDefaultAsync(f => f.FarmerId == _id && f.DeletedAt == null);
                if (farmer == null) { Ui.Error("That farmer no longer exists."); return; }

                farmer.Name = name;
                farmer.ContactNumber = $"{digits[..4]}-{digits[4..7]}-{digits[7..]}";
                farmer.FarmLocation = location;
                farmer.HarvestSchedule = schedule;
                farmer.ReliabilityRating = (byte)_rating.Value;
                if (_id == null) db.Farmers.Add(farmer);
                await db.SaveChangesAsync();
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { Ui.Error(ex.GetBaseException().Message); }
        }
    }
}