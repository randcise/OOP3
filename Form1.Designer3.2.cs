namespace OOP3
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.rb1Bed = new System.Windows.Forms.RadioButton();
            this.rb2Bed = new System.Windows.Forms.RadioButton();
            this.rb3Bed = new System.Windows.Forms.RadioButton();
            this.nudRoomQty = new System.Windows.Forms.NumericUpDown();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudRoomQty)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(74, 92);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(154, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Тип номеру:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(74, 147);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(220, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "Кількість номерів:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // rb1Bed
            // 
            this.rb1Bed.AutoSize = true;
            this.rb1Bed.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.rb1Bed.Location = new System.Drawing.Point(253, 93);
            this.rb1Bed.Name = "rb1Bed";
            this.rb1Bed.Size = new System.Drawing.Size(124, 29);
            this.rb1Bed.TabIndex = 2;
            this.rb1Bed.TabStop = true;
            this.rb1Bed.Text = "1 місткий";
            this.rb1Bed.UseVisualStyleBackColor = true;
            // 
            // rb2Bed
            // 
            this.rb2Bed.AutoSize = true;
            this.rb2Bed.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.rb2Bed.Location = new System.Drawing.Point(400, 93);
            this.rb2Bed.Name = "rb2Bed";
            this.rb2Bed.Size = new System.Drawing.Size(124, 29);
            this.rb2Bed.TabIndex = 3;
            this.rb2Bed.TabStop = true;
            this.rb2Bed.Text = "2 місткий";
            this.rb2Bed.UseVisualStyleBackColor = true;
            // 
            // rb3Bed
            // 
            this.rb3Bed.AutoSize = true;
            this.rb3Bed.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.rb3Bed.Location = new System.Drawing.Point(549, 93);
            this.rb3Bed.Name = "rb3Bed";
            this.rb3Bed.Size = new System.Drawing.Size(124, 29);
            this.rb3Bed.TabIndex = 4;
            this.rb3Bed.TabStop = true;
            this.rb3Bed.Text = "3 місткий";
            this.rb3Bed.UseVisualStyleBackColor = true;
            // 
            // nudRoomQty
            // 
            this.nudRoomQty.Location = new System.Drawing.Point(318, 154);
            this.nudRoomQty.Name = "nudRoomQty";
            this.nudRoomQty.Size = new System.Drawing.Size(120, 22);
            this.nudRoomQty.TabIndex = 5;
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(481, 147);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.Size = new System.Drawing.Size(282, 225);
            this.txtResult.TabIndex = 6;
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(79, 247);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(173, 55);
            this.btnOK.TabIndex = 7;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(265, 247);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(173, 55);
            this.btnClear.TabIndex = 8;
            this.btnClear.Text = "Очистити";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.nudRoomQty);
            this.Controls.Add(this.rb3Bed);
            this.Controls.Add(this.rb2Bed);
            this.Controls.Add(this.rb1Bed);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.nudRoomQty)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton rb1Bed;
        private System.Windows.Forms.RadioButton rb2Bed;
        private System.Windows.Forms.RadioButton rb3Bed;
        private System.Windows.Forms.NumericUpDown nudRoomQty;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnClear;
    }
}

