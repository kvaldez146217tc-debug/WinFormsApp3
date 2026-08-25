namespace WinFormsApp3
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
            label1 = new Label();
            patient_name = new Label();
            lbl_age = new Label();
            reason_visit = new Label();
            patient_type = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            add_queue = new Button();
            button1 = new Button();
            label2 = new Label();
            queue_ticket = new Label();
            queue_num = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(117, 20);
            label1.Name = "label1";
            label1.Size = new Size(304, 21);
            label1.TabIndex = 0;
            label1.Text = "CLINIC QUEUE MANAGEMENT SYSTEM";
            // 
            // patient_name
            // 
            patient_name.AutoSize = true;
            patient_name.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            patient_name.Location = new Point(51, 92);
            patient_name.Name = "patient_name";
            patient_name.Size = new Size(118, 20);
            patient_name.TabIndex = 1;
            patient_name.Text = "PATIENT NAME:";
            patient_name.Click += patient_name_Click;
            // 
            // lbl_age
            // 
            lbl_age.AutoSize = true;
            lbl_age.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_age.Location = new Point(124, 124);
            lbl_age.Name = "lbl_age";
            lbl_age.Size = new Size(45, 20);
            lbl_age.TabIndex = 2;
            lbl_age.Text = "AGE: ";
            // 
            // reason_visit
            // 
            reason_visit.AutoSize = true;
            reason_visit.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            reason_visit.Location = new Point(38, 157);
            reason_visit.Name = "reason_visit";
            reason_visit.Size = new Size(131, 20);
            reason_visit.TabIndex = 3;
            reason_visit.Text = "REASON TO VISIT:";
            // 
            // patient_type
            // 
            patient_type.AutoSize = true;
            patient_type.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            patient_type.Location = new Point(61, 188);
            patient_type.Name = "patient_type";
            patient_type.Size = new Size(108, 20);
            patient_type.TabIndex = 4;
            patient_type.Text = "PATIENT TYPE:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(175, 89);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(249, 23);
            textBox1.TabIndex = 5;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(175, 121);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(63, 23);
            textBox2.TabIndex = 6;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Appointment", "Labor", "Check-UP" });
            comboBox1.Location = new Point(175, 154);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(138, 23);
            comboBox1.TabIndex = 7;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "Regular", "Senior", "Pregnant", "Emergency " });
            comboBox2.Location = new Point(175, 185);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(138, 23);
            comboBox2.TabIndex = 8;
            // 
            // add_queue
            // 
            add_queue.Location = new Point(102, 251);
            add_queue.Name = "add_queue";
            add_queue.Size = new Size(103, 23);
            add_queue.TabIndex = 9;
            add_queue.Text = "ADD QUEUE";
            add_queue.UseVisualStyleBackColor = true;
            add_queue.Click += add_queue_Click;
            // 
            // button1
            // 
            button1.Location = new Point(307, 251);
            button1.Name = "button1";
            button1.Size = new Size(59, 21);
            button1.TabIndex = 10;
            button1.Text = "CLEAR";
            button1.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(38, 54);
            label2.Name = "label2";
            label2.Size = new Size(172, 20);
            label2.TabIndex = 11;
            label2.Text = "PATIENT INFORMATION";
            // 
            // queue_ticket
            // 
            queue_ticket.AutoSize = true;
            queue_ticket.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            queue_ticket.ForeColor = SystemColors.ButtonHighlight;
            queue_ticket.Location = new Point(38, 298);
            queue_ticket.Name = "queue_ticket";
            queue_ticket.Size = new Size(184, 20);
            queue_ticket.TabIndex = 12;
            queue_ticket.Text = "QUEUE GENERATE TICKET";
            // 
            // queue_num
            // 
            queue_num.AutoSize = true;
            queue_num.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            queue_num.Location = new Point(51, 327);
            queue_num.Name = "queue_num";
            queue_num.Size = new Size(129, 20);
            queue_num.TabIndex = 13;
            queue_num.Text = "QUEUE NUMBER:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(61, 356);
            label3.Name = "label3";
            label3.Size = new Size(108, 20);
            label3.TabIndex = 14;
            label3.Text = "PATIENT TYPE:";
            label3.Click += label3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(551, 471);
            Controls.Add(label3);
            Controls.Add(queue_num);
            Controls.Add(queue_ticket);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(add_queue);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(patient_type);
            Controls.Add(reason_visit);
            Controls.Add(lbl_age);
            Controls.Add(patient_name);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label patient_name;
        private Label lbl_age;
        private Label reason_visit;
        private Label patient_type;
        private TextBox textBox1;
        private TextBox textBox2;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private Button add_queue;
        private Button button1;
        private Label label2;
        private Label queue_ticket;
        private Label queue_num;
        private Label label3;
    }
}
