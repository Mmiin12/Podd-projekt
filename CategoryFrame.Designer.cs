
namespace Poddprojekt_Grupp12
{
    partial class CategoryFrame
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CategoryFrame));
            this.Title = new System.Windows.Forms.Label();
            this.NameLabel = new System.Windows.Forms.Label();
            this.NameInput = new System.Windows.Forms.TextBox();
            this.DoneButton = new System.Windows.Forms.Button();
            this.categorizingButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Title
            // 
            resources.ApplyResources(this.Title, "Title");
            this.Title.Name = "Title";
            // 
            // NameLabel
            // 
            resources.ApplyResources(this.NameLabel, "NameLabel");
            this.NameLabel.Name = "NameLabel";
            // 
            // NameInput
            // 
            resources.ApplyResources(this.NameInput, "NameInput");
            this.NameInput.Name = "NameInput";
            // 
            // DoneButton
            // 
            resources.ApplyResources(this.DoneButton, "DoneButton");
            this.DoneButton.Name = "DoneButton";
            this.DoneButton.UseVisualStyleBackColor = true;
            this.DoneButton.Click += new System.EventHandler(this.DoneButton_Click);
            // 
            // categorizingButton
            // 
            resources.ApplyResources(this.categorizingButton, "categorizingButton");
            this.categorizingButton.Name = "categorizingButton";
            this.categorizingButton.UseVisualStyleBackColor = true;
            this.categorizingButton.Click += new System.EventHandler(this.categorizingButton_Click);
            // 
            // CategoryFrame
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.categorizingButton);
            this.Controls.Add(this.DoneButton);
            this.Controls.Add(this.Title);
            this.Controls.Add(this.NameLabel);
            this.Controls.Add(this.NameInput);
            this.Name = "CategoryFrame";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Title;
        private System.Windows.Forms.Label NameLabel;
        private System.Windows.Forms.TextBox NameInput;
        private System.Windows.Forms.Button DoneButton;
        private System.Windows.Forms.Button categorizingButton;
    }
}