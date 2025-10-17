namespace Movie_Hotflix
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
            components = new System.ComponentModel.Container();
            txtSearch = new TextBox();
            btnSearch = new Button();
            label1 = new Label();
            cmbGenres = new ComboBox();
            lvMovies = new ListView();
            imageList1 = new ImageList(components);
            btnPrev = new Button();
            btnNext = new Button();
            lblPageInfo = new Label();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(12, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(184, 27);
            txtSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(202, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Find";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(369, 19);
            label1.Name = "label1";
            label1.Size = new Size(65, 20);
            label1.TabIndex = 2;
            label1.Text = "lblGenre";
            // 
            // cmbGenres
            // 
            cmbGenres.FormattingEnabled = true;
            cmbGenres.Location = new Point(432, 16);
            cmbGenres.Name = "cmbGenres";
            cmbGenres.Size = new Size(151, 28);
            cmbGenres.TabIndex = 3;
            cmbGenres.SelectedIndexChanged += cmbGenres_SelectedIndexChanged;
            // 
            // lvMovies
            // 
            lvMovies.BorderStyle = BorderStyle.None;
            lvMovies.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lvMovies.LargeImageList = imageList1;
            lvMovies.Location = new Point(12, 50);
            lvMovies.MultiSelect = false;
            lvMovies.Name = "lvMovies";
            lvMovies.Size = new Size(571, 334);
            lvMovies.TabIndex = 4;
            lvMovies.UseCompatibleStateImageBehavior = false;
            lvMovies.SelectedIndexChanged += lvMovies_SelectedIndexChanged;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(150, 220);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // btnPrev
            // 
            btnPrev.Location = new Point(102, 409);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(94, 29);
            btnPrev.TabIndex = 5;
            btnPrev.Text = "<<";
            btnPrev.UseVisualStyleBackColor = true;
            btnPrev.Click += btnPrev_Click;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(403, 409);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(94, 29);
            btnNext.TabIndex = 6;
            btnNext.Text = ">>";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // lblPageInfo
            // 
            lblPageInfo.AutoSize = true;
            lblPageInfo.Location = new Point(265, 413);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(56, 20);
            lblPageInfo.TabIndex = 7;
            lblPageInfo.Text = "Page: 1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(594, 450);
            Controls.Add(lblPageInfo);
            Controls.Add(btnNext);
            Controls.Add(btnPrev);
            Controls.Add(lvMovies);
            Controls.Add(cmbGenres);
            Controls.Add(label1);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSearch;
        private Button btnSearch;
        private Label label1;
        private ComboBox cmbGenres;
        private ListView lvMovies;
        private Button btnPrev;
        private Button btnNext;
        private Label lblPageInfo;
        private ImageList imageList1;
    }
}
