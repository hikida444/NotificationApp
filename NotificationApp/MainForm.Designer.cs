namespace NotificationApp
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
            txtMessage = new TextBox();
            comboBoxServices = new ComboBox();
            btnSend = new Button();
            rtbLogs = new RichTextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // txtMessage
            // 
            txtMessage.Font = new Font("Calibri", 12F);
            txtMessage.Location = new Point(73, 114);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(338, 146);
            txtMessage.TabIndex = 0;
            // 
            // comboBoxServices
            // 
            comboBoxServices.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxServices.Font = new Font("Calibri", 12F);
            comboBoxServices.FormattingEnabled = true;
            comboBoxServices.Location = new Point(70, 319);
            comboBoxServices.Name = "comboBoxServices";
            comboBoxServices.Size = new Size(338, 32);
            comboBoxServices.TabIndex = 1;
            comboBoxServices.SelectedIndexChanged += comboBoxServices_SelectedIndexChanged;
            // 
            // btnSend
            // 
            btnSend.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnSend.Location = new Point(70, 392);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(338, 55);
            btnSend.TabIndex = 2;
            btnSend.Text = "Отправить уведомление";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // rtbLogs
            // 
            rtbLogs.Font = new Font("Calibri", 12F);
            rtbLogs.Location = new Point(446, 114);
            rtbLogs.Name = "rtbLogs";
            rtbLogs.ReadOnly = true;
            rtbLogs.Size = new Size(546, 333);
            rtbLogs.TabIndex = 3;
            rtbLogs.Text = "";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(166, 79);
            label1.Name = "label1";
            label1.Size = new Size(155, 24);
            label1.TabIndex = 4;
            label1.Text = "Текст сообщения";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(155, 295);
            label2.Name = "label2";
            label2.Size = new Size(166, 24);
            label2.TabIndex = 5;
            label2.Text = "Тип уведомления:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 12F);
            label3.Location = new Point(707, 79);
            label3.Name = "label3";
            label3.Size = new Size(56, 24);
            label3.TabIndex = 6;
            label3.Text = "Логи:";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1059, 554);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(rtbLogs);
            Controls.Add(btnSend);
            Controls.Add(comboBoxServices);
            Controls.Add(txtMessage);
            Font = new Font("Calibri", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            Text = "Система рассылки уведомлений";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMessage;
        private ComboBox comboBoxServices;
        private Button btnSend;
        private RichTextBox rtbLogs;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
