namespace NosakiTimer
{
    partial class MainForm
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
            labelRemainTimeSpan = new TransparentLabel();
            buttonAction = new Button();
            timerCountDown = new System.Windows.Forms.Timer(components);
            timerBlink = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // labelRemainTimeSpan
            // 
            labelRemainTimeSpan.AutoSize = true;
            labelRemainTimeSpan.Font = new Font("Yu Gothic UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 128);
            labelRemainTimeSpan.Location = new Point(12, 4);
            labelRemainTimeSpan.Name = "labelRemainTimeSpan";
            labelRemainTimeSpan.Size = new Size(66, 30);
            labelRemainTimeSpan.TabIndex = 0;
            labelRemainTimeSpan.Text = "00:00";
            labelRemainTimeSpan.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // buttonAction
            // 
            buttonAction.Location = new Point(94, 4);
            buttonAction.Name = "buttonAction";
            buttonAction.Size = new Size(36, 34);
            buttonAction.TabIndex = 1;
            buttonAction.Text = "▶";
            buttonAction.UseVisualStyleBackColor = true;
            buttonAction.Click += ButtonAction_Click;
            // 
            // timerCountDown
            // 
            timerCountDown.Interval = 1000;
            timerCountDown.Tick += TimerCountDown_Tick;
            // 
            // timerBlink
            // 
            timerBlink.Tick += TimerBlink_Tick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(133, 42);
            Controls.Add(buttonAction);
            Controls.Add(labelRemainTimeSpan);
            FormBorderStyle = FormBorderStyle.None;
            Name = "MainForm";
            Text = "Form1";
            TopMost = true;
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button buttonAction;
        private System.Windows.Forms.Timer timerCountDown;
        private TransparentLabel labelRemainTimeSpan;
        private System.Windows.Forms.Timer timerBlink;
    }
}
