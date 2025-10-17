namespace Movie_Hotflix
{
    partial class Form2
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
            components = new System.ComponentModel.Container();
            lblTitle = new Label();
            pbPoster = new PictureBox();
            lblGenres = new Label();
            lblYear = new Label();
            lblRating = new Label();
            txtDescription = new TextBox();
            lblSimilar = new Label();
            flpSimilarMovies = new ListView();
            imageList2 = new ImageList(components);
            ((System.ComponentModel.ISupportInitialize)pbPoster).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblTitle.Location = new Point(258, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(147, 81);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Title";
            // 
            // pbPoster
            // 
            pbPoster.Location = new Point(12, 100);
            pbPoster.Name = "pbPoster";
            pbPoster.Size = new Size(300, 450);
            pbPoster.TabIndex = 1;
            pbPoster.TabStop = false;
            // 
            // lblGenres
            // 
            lblGenres.AutoSize = true;
            lblGenres.Location = new Point(333, 100);
            lblGenres.Name = "lblGenres";
            lblGenres.Size = new Size(53, 20);
            lblGenres.TabIndex = 2;
            lblGenres.Text = "genres";
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Location = new Point(333, 137);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(37, 20);
            lblYear.TabIndex = 3;
            lblYear.Text = "Year";
            // 
            // lblRating
            // 
            lblRating.AutoSize = true;
            lblRating.Location = new Point(333, 173);
            lblRating.Name = "lblRating";
            lblRating.Size = new Size(52, 20);
            lblRating.TabIndex = 4;
            lblRating.Text = "Rating";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(12, 556);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ReadOnly = true;
            txtDescription.Size = new Size(300, 256);
            txtDescription.TabIndex = 5;
            // 
            // lblSimilar
            // 
            lblSimilar.AutoSize = true;
            lblSimilar.Location = new Point(333, 530);
            lblSimilar.Name = "lblSimilar";
            lblSimilar.Size = new Size(88, 20);
            lblSimilar.TabIndex = 6;
            lblSimilar.Text = "Similar film:";
            // 
            // flpSimilarMovies
            // 
            flpSimilarMovies.BorderStyle = BorderStyle.None;
            flpSimilarMovies.LargeImageList = imageList2;
            flpSimilarMovies.Location = new Point(333, 556);
            flpSimilarMovies.MultiSelect = false;
            flpSimilarMovies.Name = "flpSimilarMovies";
            flpSimilarMovies.Size = new Size(322, 256);
            flpSimilarMovies.SmallImageList = imageList2;
            flpSimilarMovies.TabIndex = 7;
            flpSimilarMovies.UseCompatibleStateImageBehavior = false;
            // 
            // imageList2
            // 
            imageList2.ColorDepth = ColorDepth.Depth32Bit;
            imageList2.ImageSize = new Size(150, 200);
            imageList2.TransparentColor = Color.Transparent;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(681, 818);
            Controls.Add(flpSimilarMovies);
            Controls.Add(lblSimilar);
            Controls.Add(txtDescription);
            Controls.Add(lblRating);
            Controls.Add(lblYear);
            Controls.Add(lblGenres);
            Controls.Add(pbPoster);
            Controls.Add(lblTitle);
            Name = "Form2";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)pbPoster).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private PictureBox pbPoster;
        private Label lblGenres;
        private Label lblYear;
        private Label lblRating;
        private TextBox txtDescription;
        private Label lblSimilar;
        private ListView flpSimilarMovies;
        private ImageList imageList2;
    }
}