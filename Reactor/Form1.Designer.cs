namespace Reactor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.Title = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.reactor1StateLabel = new System.Windows.Forms.Button();
            this.reactor2StateLabel = new System.Windows.Forms.Button();
            this.startButton = new System.Windows.Forms.Button();
            this.reactorStateButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Title
            // 
            this.Title.Font = new System.Drawing.Font("Courier New", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Title.Location = new System.Drawing.Point(236, 50);
            this.Title.Name = "Title";
            this.Title.Size = new System.Drawing.Size(620, 56);
            this.Title.TabIndex = 0;
            this.Title.Text = "Nuclear Reactor Control";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(102, 207);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 16);
            this.label1.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Courier New", 20.8F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(156, 152);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(269, 40);
            this.label2.TabIndex = 2;
            this.label2.Text = "Reactor Juan";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Courier New", 20.8F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(650, 152);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(290, 40);
            this.label3.TabIndex = 3;
            this.label3.Text = "Reactor Julio";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // reactor1StateLabel
            // 
            this.reactor1StateLabel.BackColor = System.Drawing.Color.Green;
            this.reactor1StateLabel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.reactor1StateLabel.Location = new System.Drawing.Point(175, 211);
            this.reactor1StateLabel.Name = "reactor1StateLabel";
            this.reactor1StateLabel.Size = new System.Drawing.Size(207, 175);
            this.reactor1StateLabel.TabIndex = 4;
            this.reactor1StateLabel.UseVisualStyleBackColor = false;
            this.reactor1StateLabel.Click += new System.EventHandler(this.button1_Click);
            // 
            // reactor2StateLabel
            // 
            this.reactor2StateLabel.BackColor = System.Drawing.Color.Green;
            this.reactor2StateLabel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.reactor2StateLabel.Location = new System.Drawing.Point(686, 211);
            this.reactor2StateLabel.Name = "reactor2StateLabel";
            this.reactor2StateLabel.Size = new System.Drawing.Size(207, 175);
            this.reactor2StateLabel.TabIndex = 5;
            this.reactor2StateLabel.UseVisualStyleBackColor = false;
            this.reactor2StateLabel.Click += new System.EventHandler(this.button2_Click);
            // 
            // startButton
            // 
            this.startButton.AutoSize = true;
            this.startButton.Font = new System.Drawing.Font("Courier New", 20.8F, System.Drawing.FontStyle.Bold);
            this.startButton.Location = new System.Drawing.Point(285, 417);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(510, 84);
            this.startButton.TabIndex = 6;
            this.startButton.Text = "Start Reactors";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += new System.EventHandler(this.button3_Click);
            // 
            // reactorStateButton
            // 
            this.reactorStateButton.Font = new System.Drawing.Font("Courier New", 20.8F, System.Drawing.FontStyle.Bold);
            this.reactorStateButton.Location = new System.Drawing.Point(245, 538);
            this.reactorStateButton.Name = "reactorStateButton";
            this.reactorStateButton.Size = new System.Drawing.Size(611, 77);
            this.reactorStateButton.TabIndex = 7;
            this.reactorStateButton.Text = "Reactors Stable";
            this.reactorStateButton.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gold;
            this.ClientSize = new System.Drawing.Size(1093, 738);
            this.Controls.Add(this.reactorStateButton);
            this.Controls.Add(this.startButton);
            this.Controls.Add(this.reactor2StateLabel);
            this.Controls.Add(this.reactor1StateLabel);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Title);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Title;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button reactor1StateLabel;
        private System.Windows.Forms.Button reactor2StateLabel;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Button reactorStateButton;
    }
}

