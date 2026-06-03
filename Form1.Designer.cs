
namespace Poddprojekt_Grupp12
{
    partial class Form1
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
            this.Title = new System.Windows.Forms.Label();
            this.GetFlowButton = new System.Windows.Forms.Button();
            this.AddFlowButton = new System.Windows.Forms.Button();
            this.RemoveFlowButton = new System.Windows.Forms.Button();
            this.SortByCategoryButton = new System.Windows.Forms.Button();
            this.ChangeCategoryButton = new System.Windows.Forms.Button();
            this.FlowTitle = new System.Windows.Forms.Label();
            this.CategoryTitle = new System.Windows.Forms.Label();
            this.EpisodeTitle = new System.Windows.Forms.Label();
            this.AddCategoryButton = new System.Windows.Forms.Button();
            this.RemoveCategoryButton = new System.Windows.Forms.Button();
            this.ChangeFlowButton = new System.Windows.Forms.Button();
            this.UpdateButton = new System.Windows.Forms.Button();
            this.UpdateIntervalButton = new System.Windows.Forms.Button();
            this.RemoveUpdateIntervalButton = new System.Windows.Forms.Button();
            this.TimerLabel = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.FlowTable = new System.Windows.Forms.TableLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.CategoryTable = new System.Windows.Forms.TableLayoutPanel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.EpisodeTable = new System.Windows.Forms.TableLayoutPanel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // Title
            // 
            this.Title.AutoSize = true;
            this.Title.Font = new System.Drawing.Font("Rockwell", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Title.Location = new System.Drawing.Point(25, 9);
            this.Title.Name = "Title";
            this.Title.Size = new System.Drawing.Size(574, 54);
            this.Title.TabIndex = 1;
            this.Title.Text = "Podd Projektet Grupp 12";
            // 
            // GetFlowButton
            // 
            this.GetFlowButton.Location = new System.Drawing.Point(1073, 506);
            this.GetFlowButton.Name = "GetFlowButton";
            this.GetFlowButton.Size = new System.Drawing.Size(75, 23);
            this.GetFlowButton.TabIndex = 5;
            this.GetFlowButton.Text = "Hämta";
            this.GetFlowButton.UseVisualStyleBackColor = true;
            this.GetFlowButton.Click += new System.EventHandler(this.GetFlowButton_Click);
            // 
            // AddFlowButton
            // 
            this.AddFlowButton.Location = new System.Drawing.Point(115, 104);
            this.AddFlowButton.Name = "AddFlowButton";
            this.AddFlowButton.Size = new System.Drawing.Size(75, 23);
            this.AddFlowButton.TabIndex = 6;
            this.AddFlowButton.Text = "Lägg Till";
            this.AddFlowButton.UseVisualStyleBackColor = true;
            this.AddFlowButton.Click += new System.EventHandler(this.AddFlowButton_Click);
            // 
            // RemoveFlowButton
            // 
            this.RemoveFlowButton.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.RemoveFlowButton.Location = new System.Drawing.Point(196, 104);
            this.RemoveFlowButton.Name = "RemoveFlowButton";
            this.RemoveFlowButton.Size = new System.Drawing.Size(75, 23);
            this.RemoveFlowButton.TabIndex = 7;
            this.RemoveFlowButton.Text = "Ta bort";
            this.RemoveFlowButton.UseVisualStyleBackColor = false;
            this.RemoveFlowButton.Click += new System.EventHandler(this.RemoveFlowButton_Click);
            // 
            // SortByCategoryButton
            // 
            this.SortByCategoryButton.Location = new System.Drawing.Point(713, 104);
            this.SortByCategoryButton.Name = "SortByCategoryButton";
            this.SortByCategoryButton.Size = new System.Drawing.Size(75, 23);
            this.SortByCategoryButton.TabIndex = 8;
            this.SortByCategoryButton.Text = "Sortera";
            this.SortByCategoryButton.UseVisualStyleBackColor = true;
            this.SortByCategoryButton.Click += new System.EventHandler(this.SortByCategoryButton_Click);
            // 
            // ChangeCategoryButton
            // 
            this.ChangeCategoryButton.Location = new System.Drawing.Point(632, 103);
            this.ChangeCategoryButton.Name = "ChangeCategoryButton";
            this.ChangeCategoryButton.Size = new System.Drawing.Size(75, 23);
            this.ChangeCategoryButton.TabIndex = 9;
            this.ChangeCategoryButton.Text = "Ändra";
            this.ChangeCategoryButton.UseVisualStyleBackColor = true;
            this.ChangeCategoryButton.Click += new System.EventHandler(this.ChangeCategoryButton_Click);
            // 
            // FlowTitle
            // 
            this.FlowTitle.AutoSize = true;
            this.FlowTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FlowTitle.Location = new System.Drawing.Point(29, 104);
            this.FlowTitle.Name = "FlowTitle";
            this.FlowTitle.Size = new System.Drawing.Size(84, 25);
            this.FlowTitle.TabIndex = 0;
            this.FlowTitle.Text = "Flöden";
            // 
            // CategoryTitle
            // 
            this.CategoryTitle.AutoSize = true;
            this.CategoryTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CategoryTitle.Location = new System.Drawing.Point(364, 104);
            this.CategoryTitle.Name = "CategoryTitle";
            this.CategoryTitle.Size = new System.Drawing.Size(100, 25);
            this.CategoryTitle.TabIndex = 11;
            this.CategoryTitle.Text = "Kategori";
            // 
            // EpisodeTitle
            // 
            this.EpisodeTitle.AutoSize = true;
            this.EpisodeTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EpisodeTitle.Location = new System.Drawing.Point(801, 104);
            this.EpisodeTitle.Name = "EpisodeTitle";
            this.EpisodeTitle.Size = new System.Drawing.Size(84, 25);
            this.EpisodeTitle.TabIndex = 12;
            this.EpisodeTitle.Text = "Avsnitt";
            // 
            // AddCategoryButton
            // 
            this.AddCategoryButton.Location = new System.Drawing.Point(470, 103);
            this.AddCategoryButton.Name = "AddCategoryButton";
            this.AddCategoryButton.Size = new System.Drawing.Size(75, 23);
            this.AddCategoryButton.TabIndex = 14;
            this.AddCategoryButton.Text = "Lägg Till";
            this.AddCategoryButton.UseVisualStyleBackColor = true;
            this.AddCategoryButton.Click += new System.EventHandler(this.AddCategoryButton_Click);
            // 
            // RemoveCategoryButton
            // 
            this.RemoveCategoryButton.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.RemoveCategoryButton.Location = new System.Drawing.Point(551, 103);
            this.RemoveCategoryButton.Name = "RemoveCategoryButton";
            this.RemoveCategoryButton.Size = new System.Drawing.Size(75, 23);
            this.RemoveCategoryButton.TabIndex = 16;
            this.RemoveCategoryButton.Text = "Ta bort";
            this.RemoveCategoryButton.UseVisualStyleBackColor = false;
            this.RemoveCategoryButton.Click += new System.EventHandler(this.RemoveCategoryButton_Click);
            // 
            // ChangeFlowButton
            // 
            this.ChangeFlowButton.Location = new System.Drawing.Point(277, 103);
            this.ChangeFlowButton.Name = "ChangeFlowButton";
            this.ChangeFlowButton.Size = new System.Drawing.Size(75, 23);
            this.ChangeFlowButton.TabIndex = 17;
            this.ChangeFlowButton.Text = "Ändra";
            this.ChangeFlowButton.UseVisualStyleBackColor = true;
            this.ChangeFlowButton.Click += new System.EventHandler(this.ChangeFlowButton_Click);
            // 
            // UpdateButton
            // 
            this.UpdateButton.Location = new System.Drawing.Point(34, 506);
            this.UpdateButton.Name = "UpdateButton";
            this.UpdateButton.Size = new System.Drawing.Size(75, 23);
            this.UpdateButton.TabIndex = 18;
            this.UpdateButton.Text = "Updatera";
            this.UpdateButton.UseVisualStyleBackColor = true;
            this.UpdateButton.Click += new System.EventHandler(this.UpdateButton_Click);
            // 
            // UpdateIntervalButton
            // 
            this.UpdateIntervalButton.Location = new System.Drawing.Point(115, 506);
            this.UpdateIntervalButton.Name = "UpdateIntervalButton";
            this.UpdateIntervalButton.Size = new System.Drawing.Size(133, 23);
            this.UpdateIntervalButton.TabIndex = 19;
            this.UpdateIntervalButton.Text = "Sätt Updaterings Interval";
            this.UpdateIntervalButton.UseVisualStyleBackColor = true;
            this.UpdateIntervalButton.Click += new System.EventHandler(this.UpdateIntervalButton_Click);
            // 
            // RemoveUpdateIntervalButton
            // 
            this.RemoveUpdateIntervalButton.Location = new System.Drawing.Point(254, 506);
            this.RemoveUpdateIntervalButton.Name = "RemoveUpdateIntervalButton";
            this.RemoveUpdateIntervalButton.Size = new System.Drawing.Size(98, 23);
            this.RemoveUpdateIntervalButton.TabIndex = 20;
            this.RemoveUpdateIntervalButton.Text = "Ta bort Interval";
            this.RemoveUpdateIntervalButton.UseVisualStyleBackColor = true;
            this.RemoveUpdateIntervalButton.Click += new System.EventHandler(this.RemoveUpdateIntervalButton_Click);
            // 
            // TimerLabel
            // 
            this.TimerLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TimerLabel.Location = new System.Drawing.Point(369, 506);
            this.TimerLabel.Name = "TimerLabel";
            this.TimerLabel.Size = new System.Drawing.Size(698, 23);
            this.TimerLabel.TabIndex = 21;
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.FlowTable);
            this.panel1.Location = new System.Drawing.Point(34, 132);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(318, 368);
            this.panel1.TabIndex = 22;
            // 
            // FlowTable
            // 
            this.FlowTable.AutoSize = true;
            this.FlowTable.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.FlowTable.ColumnCount = 1;
            this.FlowTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.FlowTable.Location = new System.Drawing.Point(0, 3);
            this.FlowTable.Name = "FlowTable";
            this.FlowTable.RowCount = 1;
            this.FlowTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 372F));
            this.FlowTable.Size = new System.Drawing.Size(298, 374);
            this.FlowTable.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.AutoScroll = true;
            this.panel2.Controls.Add(this.CategoryTable);
            this.panel2.Location = new System.Drawing.Point(373, 131);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(415, 372);
            this.panel2.TabIndex = 23;
            // 
            // CategoryTable
            // 
            this.CategoryTable.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.CategoryTable.ColumnCount = 1;
            this.CategoryTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.CategoryTable.Location = new System.Drawing.Point(0, 3);
            this.CategoryTable.Name = "CategoryTable";
            this.CategoryTable.RowCount = 1;
            this.CategoryTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.CategoryTable.Size = new System.Drawing.Size(396, 370);
            this.CategoryTable.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.AutoScroll = true;
            this.panel3.Controls.Add(this.EpisodeTable);
            this.panel3.Location = new System.Drawing.Point(806, 131);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(366, 373);
            this.panel3.TabIndex = 24;
            // 
            // EpisodeTable
            // 
            this.EpisodeTable.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.EpisodeTable.ColumnCount = 1;
            this.EpisodeTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.EpisodeTable.Location = new System.Drawing.Point(0, 0);
            this.EpisodeTable.Name = "EpisodeTable";
            this.EpisodeTable.RowCount = 1;
            this.EpisodeTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.EpisodeTable.Size = new System.Drawing.Size(346, 373);
            this.EpisodeTable.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 561);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.TimerLabel);
            this.Controls.Add(this.RemoveUpdateIntervalButton);
            this.Controls.Add(this.UpdateIntervalButton);
            this.Controls.Add(this.UpdateButton);
            this.Controls.Add(this.ChangeFlowButton);
            this.Controls.Add(this.RemoveCategoryButton);
            this.Controls.Add(this.AddCategoryButton);
            this.Controls.Add(this.EpisodeTitle);
            this.Controls.Add(this.CategoryTitle);
            this.Controls.Add(this.FlowTitle);
            this.Controls.Add(this.ChangeCategoryButton);
            this.Controls.Add(this.SortByCategoryButton);
            this.Controls.Add(this.RemoveFlowButton);
            this.Controls.Add(this.AddFlowButton);
            this.Controls.Add(this.GetFlowButton);
            this.Controls.Add(this.Title);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Podd Projektet Grupp 12";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label Title;
        private System.Windows.Forms.Button GetFlowButton;
        private System.Windows.Forms.Button AddFlowButton;
        private System.Windows.Forms.Button RemoveFlowButton;
        private System.Windows.Forms.Button SortByCategoryButton;
        private System.Windows.Forms.Button ChangeCategoryButton;
        private System.Windows.Forms.Label FlowTitle;
        private System.Windows.Forms.Label CategoryTitle;
        private System.Windows.Forms.Label EpisodeTitle;
        private System.Windows.Forms.Button AddCategoryButton;
        private System.Windows.Forms.Button RemoveCategoryButton;
        private System.Windows.Forms.Button ChangeFlowButton;
        private System.Windows.Forms.Button UpdateButton;
        private System.Windows.Forms.Button UpdateIntervalButton;
        private System.Windows.Forms.Button RemoveUpdateIntervalButton;
        private System.Windows.Forms.Label TimerLabel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel FlowTable;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TableLayoutPanel CategoryTable;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TableLayoutPanel EpisodeTable;
    }
}

