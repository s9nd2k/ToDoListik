namespace ToDoWinForms.Forms
{
    partial class EditForm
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
            TitleGroup = new GroupBox();
            textBox1 = new TextBox();
            DescriptionGroup = new GroupBox();
            textBox2 = new TextBox();
            DeadLineGroup = new GroupBox();
            dateTimePicker1 = new DateTimePicker();
            ButtonSave = new Button();
            BackButton = new Button();
            TitleGroup.SuspendLayout();
            DescriptionGroup.SuspendLayout();
            DeadLineGroup.SuspendLayout();
            SuspendLayout();
            // 
            // TitleGroup
            // 
            TitleGroup.Controls.Add(textBox1);
            TitleGroup.Location = new Point(9, 12);
            TitleGroup.Name = "TitleGroup";
            TitleGroup.Size = new Size(779, 60);
            TitleGroup.TabIndex = 0;
            TitleGroup.TabStop = false;
            TitleGroup.Text = "Title";
            // 
            // textBox1
            // 
            textBox1.Dock = DockStyle.Right;
            textBox1.Location = new Point(6, 19);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(770, 23);
            textBox1.TabIndex = 0;
            // 
            // DescriptionGroup
            // 
            DescriptionGroup.Controls.Add(textBox2);
            DescriptionGroup.Location = new Point(9, 78);
            DescriptionGroup.Name = "DescriptionGroup";
            DescriptionGroup.Size = new Size(776, 60);
            DescriptionGroup.TabIndex = 1;
            DescriptionGroup.TabStop = false;
            DescriptionGroup.Text = "Description";
            // 
            // textBox2
            // 
            textBox2.Dock = DockStyle.Right;
            textBox2.Location = new Point(6, 19);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(767, 23);
            textBox2.TabIndex = 0;
            // 
            // DeadLineGroup
            // 
            DeadLineGroup.Controls.Add(dateTimePicker1);
            DeadLineGroup.Location = new Point(9, 144);
            DeadLineGroup.Name = "DeadLineGroup";
            DeadLineGroup.Size = new Size(776, 60);
            DeadLineGroup.TabIndex = 2;
            DeadLineGroup.TabStop = false;
            DeadLineGroup.Text = "DeadLine";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Dock = DockStyle.Right;
            dateTimePicker1.Location = new Point(6, 19);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(767, 23);
            dateTimePicker1.TabIndex = 0;
            // 
            // ButtonSave
            // 
            ButtonSave.BackColor = Color.Crimson;
            ButtonSave.Font = new Font("Segoe UI", 72F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ButtonSave.ForeColor = Color.FloralWhite;
            ButtonSave.Location = new Point(8, 206);
            ButtonSave.Name = "ButtonSave";
            ButtonSave.Size = new Size(780, 387);
            ButtonSave.TabIndex = 3;
            ButtonSave.Text = "Save";
            ButtonSave.UseVisualStyleBackColor = false;
            // 
            // BackButton
            // 
            BackButton.BackColor = SystemColors.Control;
            BackButton.Font = new Font("Segoe UI", 2.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            BackButton.Location = new Point(313, 600);
            BackButton.Name = "BackButton";
            BackButton.Size = new Size(21, 17);
            BackButton.TabIndex = 4;
            BackButton.Text = "Назад";
            BackButton.UseVisualStyleBackColor = false;
            // 
            // EditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(792, 629);
            Controls.Add(BackButton);
            Controls.Add(ButtonSave);
            Controls.Add(DeadLineGroup);
            Controls.Add(DescriptionGroup);
            Controls.Add(TitleGroup);
            Name = "EditForm";
            Text = "EditForm";
            TitleGroup.ResumeLayout(false);
            TitleGroup.PerformLayout();
            DescriptionGroup.ResumeLayout(false);
            DescriptionGroup.PerformLayout();
            DeadLineGroup.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox TitleGroup;
        private TextBox textBox1;
        private GroupBox DescriptionGroup;
        private TextBox textBox2;
        private GroupBox DeadLineGroup;
        private DateTimePicker dateTimePicker1;
        private Button ButtonSave;
        private Button BackButton;
    }
}