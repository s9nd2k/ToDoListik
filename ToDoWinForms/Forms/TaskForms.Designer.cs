namespace ToDoWinForms.Forms
{
    partial class TaskForms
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
            TolPanel = new Panel();
            AddButton = new Button();
            TaskListsCont = new FlowLayoutPanel();
            ReFresh = new Button();
            TolPanel.SuspendLayout();
            SuspendLayout();
            // 
            // TolPanel
            // 
            TolPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TolPanel.BackColor = Color.DarkGoldenrod;
            TolPanel.Controls.Add(ReFresh);
            TolPanel.Controls.Add(AddButton);
            TolPanel.Location = new Point(12, 337);
            TolPanel.Name = "TolPanel";
            TolPanel.Size = new Size(1018, 158);
            TolPanel.TabIndex = 0;
            // 
            // AddButton
            // 
            AddButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            AddButton.Location = new Point(341, 62);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(362, 93);
            AddButton.TabIndex = 0;
            AddButton.Text = "Добавить";
            AddButton.UseVisualStyleBackColor = true;
            // 
            // TaskListsCont
            // 
            TaskListsCont.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TaskListsCont.AutoScroll = true;
            TaskListsCont.BackColor = Color.DarkCyan;
            TaskListsCont.Location = new Point(12, 12);
            TaskListsCont.Name = "TaskListsCont";
            TaskListsCont.Size = new Size(1018, 319);
            TaskListsCont.TabIndex = 1;
            // 
            // ReFresh
            // 
            ReFresh.Location = new Point(792, 92);
            ReFresh.Name = "ReFresh";
            ReFresh.Size = new Size(192, 50);
            ReFresh.TabIndex = 1;
            ReFresh.Text = "ReFresh";
            ReFresh.UseVisualStyleBackColor = true;
            // 
            // TaskForms
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1042, 507);
            Controls.Add(TaskListsCont);
            Controls.Add(TolPanel);
            Name = "TaskForms";
            Text = "ToDo";
            TolPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel TolPanel;
        private FlowLayoutPanel TaskListsCont;
        private Button AddButton;
        private Button ReFresh;
    }
}