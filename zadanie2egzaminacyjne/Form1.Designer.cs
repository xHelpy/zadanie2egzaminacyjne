namespace zadanie2egzaminacyjne
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            LeftBox = new GroupBox();
            Parcel = new RadioButton();
            Letter = new RadioButton();
            Postcard = new RadioButton();
            CheckPrice = new Button();
            pictureBox1 = new PictureBox();
            priceLabel = new Label();
            Confirm = new Button();
            adressData = new GroupBox();
            City = new TextBox();
            postalCode = new TextBox();
            Street = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            LeftBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            adressData.SuspendLayout();
            SuspendLayout();
            // 
            // LeftBox
            // 
            LeftBox.Controls.Add(Parcel);
            LeftBox.Controls.Add(Letter);
            LeftBox.Controls.Add(Postcard);
            LeftBox.Location = new Point(23, 21);
            LeftBox.Name = "LeftBox";
            LeftBox.Size = new Size(202, 114);
            LeftBox.TabIndex = 0;
            LeftBox.TabStop = false;
            LeftBox.Text = "Rodzaj Przesyłki";
            // 
            // Parcel
            // 
            Parcel.AutoSize = true;
            Parcel.Location = new Point(15, 77);
            Parcel.Name = "Parcel";
            Parcel.Size = new Size(61, 19);
            Parcel.TabIndex = 2;
            Parcel.TabStop = true;
            Parcel.Text = "Paczka";
            Parcel.UseVisualStyleBackColor = true;
            Parcel.CheckedChanged += Parcel_CheckedChanged;
            // 
            // Letter
            // 
            Letter.AutoSize = true;
            Letter.Location = new Point(15, 52);
            Letter.Name = "Letter";
            Letter.Size = new Size(43, 19);
            Letter.TabIndex = 1;
            Letter.TabStop = true;
            Letter.Text = "List";
            Letter.UseVisualStyleBackColor = true;
            Letter.CheckedChanged += Letter_CheckedChanged;
            // 
            // Postcard
            // 
            Postcard.AutoSize = true;
            Postcard.Location = new Point(15, 27);
            Postcard.Name = "Postcard";
            Postcard.Size = new Size(82, 19);
            Postcard.TabIndex = 0;
            Postcard.TabStop = true;
            Postcard.Text = "Pocztówka";
            Postcard.UseVisualStyleBackColor = true;
            Postcard.CheckedChanged += Postcard_CheckedChanged;
            // 
            // CheckPrice
            // 
            CheckPrice.Location = new Point(23, 148);
            CheckPrice.Name = "CheckPrice";
            CheckPrice.Size = new Size(202, 23);
            CheckPrice.TabIndex = 1;
            CheckPrice.Text = "Sprawdź Cenę";
            CheckPrice.UseVisualStyleBackColor = true;
            CheckPrice.Click += CheckPrice_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.ImageLocation = "";
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(23, 177);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(83, 79);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // priceLabel
            // 
            priceLabel.AutoSize = true;
            priceLabel.FlatStyle = FlatStyle.Flat;
            priceLabel.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            priceLabel.Location = new Point(126, 177);
            priceLabel.Name = "priceLabel";
            priceLabel.Size = new Size(126, 30);
            priceLabel.TabIndex = 3;
            priceLabel.Text = "Cena: 1,5 zł";
            // 
            // Confirm
            // 
            Confirm.Location = new Point(12, 415);
            Confirm.Name = "Confirm";
            Confirm.Size = new Size(776, 23);
            Confirm.TabIndex = 4;
            Confirm.Text = "Zatwierdź";
            Confirm.UseVisualStyleBackColor = true;
            Confirm.Click += Confirm_Click;
            // 
            // adressData
            // 
            adressData.Controls.Add(City);
            adressData.Controls.Add(postalCode);
            adressData.Controls.Add(Street);
            adressData.Controls.Add(label3);
            adressData.Controls.Add(label2);
            adressData.Controls.Add(label1);
            adressData.Location = new Point(459, 21);
            adressData.Name = "adressData";
            adressData.Size = new Size(264, 295);
            adressData.TabIndex = 5;
            adressData.TabStop = false;
            adressData.Text = "Dane Adresowa";
            // 
            // City
            // 
            City.Location = new Point(18, 149);
            City.Name = "City";
            City.Size = new Size(240, 23);
            City.TabIndex = 5;
            // 
            // postalCode
            // 
            postalCode.Location = new Point(18, 95);
            postalCode.Name = "postalCode";
            postalCode.Size = new Size(82, 23);
            postalCode.TabIndex = 4;
            postalCode.TextChanged += postalCode_TextChanged;
            // 
            // Street
            // 
            Street.Location = new Point(18, 38);
            Street.Name = "Street";
            Street.Size = new Size(240, 23);
            Street.TabIndex = 3;
            Street.TextChanged += Street_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 131);
            label3.Name = "label3";
            label3.Size = new Size(43, 15);
            label3.TabIndex = 2;
            label3.Text = "Miasto";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 77);
            label2.Name = "label2";
            label2.Size = new Size(82, 15);
            label2.TabIndex = 1;
            label2.Text = "Kod Pocztowy";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 20);
            label1.Name = "label1";
            label1.Size = new Size(96, 15);
            label1.TabIndex = 0;
            label1.Text = "Ulica z numerem";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(adressData);
            Controls.Add(Confirm);
            Controls.Add(priceLabel);
            Controls.Add(pictureBox1);
            Controls.Add(CheckPrice);
            Controls.Add(LeftBox);
            Name = "Form1";
            Text = "Nadaj Przesyłkę PESEL: 0000000000000000";
            LeftBox.ResumeLayout(false);
            LeftBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            adressData.ResumeLayout(false);
            adressData.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox LeftBox;
        private RadioButton Parcel;
        private RadioButton Letter;
        private RadioButton Postcard;
        private Button CheckPrice;
        private PictureBox pictureBox1;
        private Label priceLabel;
        private Button Confirm;
        private GroupBox adressData;
        private TextBox City;
        private TextBox postalCode;
        private TextBox Street;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}
