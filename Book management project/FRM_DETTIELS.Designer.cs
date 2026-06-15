namespace Book_management_project
{
    partial class FRM_DETTIELS
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FRM_DETTIELS));
            this.bunifuImageButton1 = new Bunifu.Framework.UI.BunifuImageButton();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.TXT_TATLE = new Bunifu.Framework.UI.BunifuMaterialTextbox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.TXT_AUTHER = new Bunifu.Framework.UI.BunifuMaterialTextbox();
            this.label3 = new System.Windows.Forms.Label();
            this.TXT_PRICE = new Bunifu.Framework.UI.BunifuMaterialTextbox();
            this.label4 = new System.Windows.Forms.Label();
            this.TXT_CAT = new Bunifu.Framework.UI.BunifuMaterialTextbox();
            this.VALUE_DATE = new Bunifu.Framework.UI.BunifuDatepicker();
            this.label5 = new System.Windows.Forms.Label();
            this.cover = new System.Windows.Forms.PictureBox();
            this.VALUE_RATE = new Bunifu.Framework.UI.BunifuRating();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuImageButton1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cover)).BeginInit();
            this.SuspendLayout();
            // 
            // bunifuImageButton1
            // 
            this.bunifuImageButton1.BackColor = System.Drawing.Color.White;
            this.bunifuImageButton1.Image = ((System.Drawing.Image)(resources.GetObject("bunifuImageButton1.Image")));
            this.bunifuImageButton1.ImageActive = null;
            this.bunifuImageButton1.Location = new System.Drawing.Point(12, 12);
            this.bunifuImageButton1.Name = "bunifuImageButton1";
            this.bunifuImageButton1.Size = new System.Drawing.Size(34, 32);
            this.bunifuImageButton1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.bunifuImageButton1.TabIndex = 1;
            this.bunifuImageButton1.TabStop = false;
            this.bunifuImageButton1.Zoom = 10;
            this.bunifuImageButton1.Click += new System.EventHandler(this.bunifuImageButton1_Click);
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 15;
            this.bunifuElipse1.TargetControl = this.bunifuImageButton1;
            // 
            // TXT_TATLE
            // 
            this.TXT_TATLE.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.TXT_TATLE.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TXT_TATLE.Font = new System.Drawing.Font("LBC", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXT_TATLE.ForeColor = System.Drawing.Color.White;
            this.TXT_TATLE.HintForeColor = System.Drawing.Color.Empty;
            this.TXT_TATLE.HintText = "";
            this.TXT_TATLE.isPassword = false;
            this.TXT_TATLE.LineFocusedColor = System.Drawing.Color.Blue;
            this.TXT_TATLE.LineIdleColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.TXT_TATLE.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.TXT_TATLE.LineThickness = 5;
            this.TXT_TATLE.Location = new System.Drawing.Point(369, 41);
            this.TXT_TATLE.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.TXT_TATLE.Name = "TXT_TATLE";
            this.TXT_TATLE.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.TXT_TATLE.Size = new System.Drawing.Size(267, 36);
            this.TXT_TATLE.TabIndex = 3;
            this.TXT_TATLE.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("LBC", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(636, 50);
            this.label1.Name = "label1";
            this.label1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label1.Size = new System.Drawing.Size(121, 27);
            this.label1.TabIndex = 2;
            this.label1.Text = "اسم الكتاب : ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("LBC", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(636, 144);
            this.label2.Name = "label2";
            this.label2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label2.Size = new System.Drawing.Size(122, 27);
            this.label2.TabIndex = 2;
            this.label2.Text = "اسم المؤلف: ";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // TXT_AUTHER
            // 
            this.TXT_AUTHER.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.TXT_AUTHER.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TXT_AUTHER.Font = new System.Drawing.Font("LBC", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXT_AUTHER.ForeColor = System.Drawing.Color.White;
            this.TXT_AUTHER.HintForeColor = System.Drawing.Color.Empty;
            this.TXT_AUTHER.HintText = "";
            this.TXT_AUTHER.isPassword = false;
            this.TXT_AUTHER.LineFocusedColor = System.Drawing.Color.Blue;
            this.TXT_AUTHER.LineIdleColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.TXT_AUTHER.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.TXT_AUTHER.LineThickness = 5;
            this.TXT_AUTHER.Location = new System.Drawing.Point(369, 135);
            this.TXT_AUTHER.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.TXT_AUTHER.Name = "TXT_AUTHER";
            this.TXT_AUTHER.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.TXT_AUTHER.Size = new System.Drawing.Size(267, 36);
            this.TXT_AUTHER.TabIndex = 3;
            this.TXT_AUTHER.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("LBC", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(644, 262);
            this.label3.Name = "label3";
            this.label3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label3.Size = new System.Drawing.Size(113, 27);
            this.label3.TabIndex = 2;
            this.label3.Text = "سعر الكتاب:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // TXT_PRICE
            // 
            this.TXT_PRICE.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.TXT_PRICE.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TXT_PRICE.Font = new System.Drawing.Font("LBC", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXT_PRICE.ForeColor = System.Drawing.Color.White;
            this.TXT_PRICE.HintForeColor = System.Drawing.Color.Empty;
            this.TXT_PRICE.HintText = "";
            this.TXT_PRICE.isPassword = false;
            this.TXT_PRICE.LineFocusedColor = System.Drawing.Color.Blue;
            this.TXT_PRICE.LineIdleColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.TXT_PRICE.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.TXT_PRICE.LineThickness = 5;
            this.TXT_PRICE.Location = new System.Drawing.Point(369, 253);
            this.TXT_PRICE.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.TXT_PRICE.Name = "TXT_PRICE";
            this.TXT_PRICE.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.TXT_PRICE.Size = new System.Drawing.Size(267, 36);
            this.TXT_PRICE.TabIndex = 3;
            this.TXT_PRICE.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("LBC", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(667, 384);
            this.label4.Name = "label4";
            this.label4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label4.Size = new System.Drawing.Size(90, 27);
            this.label4.TabIndex = 2;
            this.label4.Text = "التصنيف: ";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // TXT_CAT
            // 
            this.TXT_CAT.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.TXT_CAT.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TXT_CAT.Font = new System.Drawing.Font("LBC", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXT_CAT.ForeColor = System.Drawing.Color.White;
            this.TXT_CAT.HintForeColor = System.Drawing.Color.Empty;
            this.TXT_CAT.HintText = "";
            this.TXT_CAT.isPassword = false;
            this.TXT_CAT.LineFocusedColor = System.Drawing.Color.Blue;
            this.TXT_CAT.LineIdleColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.TXT_CAT.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.TXT_CAT.LineThickness = 5;
            this.TXT_CAT.Location = new System.Drawing.Point(369, 375);
            this.TXT_CAT.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.TXT_CAT.Name = "TXT_CAT";
            this.TXT_CAT.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.TXT_CAT.Size = new System.Drawing.Size(267, 36);
            this.TXT_CAT.TabIndex = 3;
            this.TXT_CAT.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // VALUE_DATE
            // 
            this.VALUE_DATE.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.VALUE_DATE.BackColor = System.Drawing.Color.Orange;
            this.VALUE_DATE.BorderRadius = 0;
            this.VALUE_DATE.ForeColor = System.Drawing.Color.White;
            this.VALUE_DATE.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.VALUE_DATE.FormatCustom = null;
            this.VALUE_DATE.Location = new System.Drawing.Point(377, 512);
            this.VALUE_DATE.Margin = new System.Windows.Forms.Padding(5);
            this.VALUE_DATE.Name = "VALUE_DATE";
            this.VALUE_DATE.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.VALUE_DATE.Size = new System.Drawing.Size(267, 36);
            this.VALUE_DATE.TabIndex = 4;
            this.VALUE_DATE.Value = new System.DateTime(2024, 3, 21, 0, 33, 18, 211);
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("LBC", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(650, 521);
            this.label5.Name = "label5";
            this.label5.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label5.Size = new System.Drawing.Size(108, 27);
            this.label5.TabIndex = 2;
            this.label5.Text = "تاريخ النشر :";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cover
            // 
            this.cover.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cover.Image = ((System.Drawing.Image)(resources.GetObject("cover.Image")));
            this.cover.Location = new System.Drawing.Point(46, 205);
            this.cover.Name = "cover";
            this.cover.Size = new System.Drawing.Size(280, 382);
            this.cover.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.cover.TabIndex = 6;
            this.cover.TabStop = false;
            // 
            // VALUE_RATE
            // 
            this.VALUE_RATE.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.VALUE_RATE.BackColor = System.Drawing.Color.Transparent;
            this.VALUE_RATE.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.VALUE_RATE.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.VALUE_RATE.Location = new System.Drawing.Point(12, 100);
            this.VALUE_RATE.Margin = new System.Windows.Forms.Padding(5);
            this.VALUE_RATE.Name = "VALUE_RATE";
            this.VALUE_RATE.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.VALUE_RATE.Size = new System.Drawing.Size(341, 50);
            this.VALUE_RATE.TabIndex = 5;
            this.VALUE_RATE.Value = 0;
            // 
            // FRM_DETTIELS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(770, 618);
            this.Controls.Add(this.cover);
            this.Controls.Add(this.VALUE_RATE);
            this.Controls.Add(this.VALUE_DATE);
            this.Controls.Add(this.TXT_CAT);
            this.Controls.Add(this.TXT_PRICE);
            this.Controls.Add(this.TXT_AUTHER);
            this.Controls.Add(this.TXT_TATLE);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.bunifuImageButton1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FRM_DETTIELS";
            this.Opacity = 0.8D;
            this.Text = "FRM_DIADD";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FRM_DIADD_Load);
            ((System.ComponentModel.ISupportInitialize)(this.bunifuImageButton1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cover)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Bunifu.Framework.UI.BunifuImageButton bunifuImageButton1;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        public Bunifu.Framework.UI.BunifuMaterialTextbox TXT_TATLE;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        public Bunifu.Framework.UI.BunifuMaterialTextbox TXT_AUTHER;
        private System.Windows.Forms.Label label3;
        public Bunifu.Framework.UI.BunifuMaterialTextbox TXT_PRICE;
        private System.Windows.Forms.Label label4;
        public Bunifu.Framework.UI.BunifuMaterialTextbox TXT_CAT;
        public Bunifu.Framework.UI.BunifuDatepicker VALUE_DATE;
        private System.Windows.Forms.Label label5;
        public System.Windows.Forms.PictureBox cover;
        public Bunifu.Framework.UI.BunifuRating VALUE_RATE;
    }
}