using CustomCheckedListBoxFramework;

namespace Demo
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
            Label label_custom;
            Label label_regular;
            panel_custom = new Panel();
            button_switchParent = new Button();
            checkBox_custom_CheckOnClick = new CheckBox();
            customCheckedListBox1 = new CustomCheckedListBox();
            panel_regular = new Panel();
            checkedListBox1 = new CheckedListBox();
            checkBox_regular_CheckOnClick = new CheckBox();
            label_custom = new Label();
            label_regular = new Label();
            panel_custom.SuspendLayout();
            panel_regular.SuspendLayout();
            SuspendLayout();
            // 
            // label_custom
            // 
            label_custom.AutoSize = true;
            label_custom.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_custom.Location = new Point(28, 22);
            label_custom.Name = "label_custom";
            label_custom.Size = new Size(192, 21);
            label_custom.TabIndex = 0;
            label_custom.Text = "Custom CheckedListBox";
            // 
            // label_regular
            // 
            label_regular.AutoSize = true;
            label_regular.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_regular.Location = new Point(29, 22);
            label_regular.Name = "label_regular";
            label_regular.Size = new Size(193, 21);
            label_regular.TabIndex = 0;
            label_regular.Text = "Regular CheckedListBox";
            // 
            // panel_custom
            // 
            panel_custom.Controls.Add(button_switchParent);
            panel_custom.Controls.Add(checkBox_custom_CheckOnClick);
            panel_custom.Controls.Add(customCheckedListBox1);
            panel_custom.Controls.Add(label_custom);
            panel_custom.Dock = DockStyle.Left;
            panel_custom.Location = new Point(250, 0);
            panel_custom.Name = "panel_custom";
            panel_custom.Size = new Size(250, 497);
            panel_custom.TabIndex = 0;
            // 
            // button_switchParent
            // 
            button_switchParent.Location = new Point(25, 438);
            button_switchParent.Name = "button_switchParent";
            button_switchParent.Size = new Size(125, 35);
            button_switchParent.TabIndex = 3;
            button_switchParent.Text = "Switch parent";
            button_switchParent.UseVisualStyleBackColor = true;
            button_switchParent.Click += button_switchParent_Click;
            // 
            // checkBox_custom_CheckOnClick
            // 
            checkBox_custom_CheckOnClick.AutoSize = true;
            checkBox_custom_CheckOnClick.Location = new Point(25, 363);
            checkBox_custom_CheckOnClick.Name = "checkBox_custom_CheckOnClick";
            checkBox_custom_CheckOnClick.Size = new Size(125, 25);
            checkBox_custom_CheckOnClick.TabIndex = 2;
            checkBox_custom_CheckOnClick.TabStop = false;
            checkBox_custom_CheckOnClick.Text = "CheckOnClick";
            checkBox_custom_CheckOnClick.UseVisualStyleBackColor = true;
            checkBox_custom_CheckOnClick.CheckedChanged += checkBox_custom_CheckOnClick_CheckedChanged;
            // 
            // customCheckedListBox1
            // 
            customCheckedListBox1.FormattingEnabled = true;
            customCheckedListBox1.ItemColorProvider = null;
            customCheckedListBox1.Location = new Point(25, 100);
            customCheckedListBox1.Name = "customCheckedListBox1";
            customCheckedListBox1.Size = new Size(200, 244);
            customCheckedListBox1.TabIndex = 1;
            // 
            // panel_regular
            // 
            panel_regular.Controls.Add(checkedListBox1);
            panel_regular.Controls.Add(checkBox_regular_CheckOnClick);
            panel_regular.Controls.Add(label_regular);
            panel_regular.Dock = DockStyle.Left;
            panel_regular.Location = new Point(0, 0);
            panel_regular.Name = "panel_regular";
            panel_regular.Size = new Size(250, 497);
            panel_regular.TabIndex = 0;
            // 
            // checkedListBox1
            // 
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Location = new Point(25, 100);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(200, 244);
            checkedListBox1.TabIndex = 1;
            // 
            // checkBox_regular_CheckOnClick
            // 
            checkBox_regular_CheckOnClick.AutoSize = true;
            checkBox_regular_CheckOnClick.Location = new Point(25, 363);
            checkBox_regular_CheckOnClick.Name = "checkBox_regular_CheckOnClick";
            checkBox_regular_CheckOnClick.Size = new Size(125, 25);
            checkBox_regular_CheckOnClick.TabIndex = 2;
            checkBox_regular_CheckOnClick.TabStop = false;
            checkBox_regular_CheckOnClick.Text = "CheckOnClick";
            checkBox_regular_CheckOnClick.UseVisualStyleBackColor = true;
            checkBox_regular_CheckOnClick.CheckedChanged += checkBox_regular_CheckOnClick_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 497);
            Controls.Add(panel_custom);
            Controls.Add(panel_regular);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Demo";
            Resize += Form1_Resize;
            panel_custom.ResumeLayout(false);
            panel_custom.PerformLayout();
            panel_regular.ResumeLayout(false);
            panel_regular.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel_custom;
        private CheckBox checkBox_custom_CheckOnClick;
        private CustomCheckedListBox customCheckedListBox1;
        private Panel panel_regular;
        private CheckedListBox checkedListBox1;
        private CheckBox checkBox_regular_CheckOnClick;
        private Button button_switchParent;
    }
}
