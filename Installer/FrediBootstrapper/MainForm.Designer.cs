namespace FrediBootstrapper
{
    partial class MainForm
    {
      
        private ProgressBar progressBar;
        private Label progressLabel;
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
            progressBar = new ProgressBar();
            progressLabel = new Label();
            SuspendLayout();
            // 
            // progressBar
            // 
            progressBar.Location = new Point(12, 84);
            progressBar.MarqueeAnimationSpeed = 50;
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(360, 23);
            progressBar.Step = 1;
            progressBar.TabIndex = 1;
            // 
            // progressLabel
            // 
            progressLabel.Location = new Point(12, 15);
            progressLabel.Name = "progressLabel";
            progressLabel.Size = new Size(360, 48);
            progressLabel.TabIndex = 0;
            progressLabel.Text = "Preparing installation...";
            // 
            // MainForm
            // 
            ClientSize = new Size(384, 119);
            Controls.Add(progressLabel);
            Controls.Add(progressBar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Fredi Installer";
            ResumeLayout(false);
        }

        #endregion
    }
}
