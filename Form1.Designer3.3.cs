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
            this.nudQty1 = new System.Windows.Forms.NumericUpDown();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.cb1Bed = new System.Windows.Forms.CheckBox();
            this.cb2Bed = new System.Windows.Forms.CheckBox();
            this.cb3Bed = new System.Windows.Forms.CheckBox();
            this.nudQty2 = new System.Windows.Forms.NumericUpDown();
            this.nudQty3 = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty3)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(95, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(150, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Тип номеру";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(272, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(219, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "Кількість номерів";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // nudQty1
            // 
            this.nudQty1.Location = new System.Drawing.Point(318, 94);
            this.nudQty1.Name = "nudQty1";
            this.nudQty1.Size = new System.Drawing.Size(120, 22);
            this.nudQty1.TabIndex = 5;
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(477, 87);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.Size = new System.Drawing.Size(282, 215);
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
            // cb1Bed
            // 
            this.cb1Bed.AutoSize = true;
            this.cb1Bed.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cb1Bed.Location = new System.Drawing.Point(124, 87);
            this.cb1Bed.Name = "cb1Bed";
            this.cb1Bed.Size = new System.Drawing.Size(125, 29);
            this.cb1Bed.TabIndex = 9;
            this.cb1Bed.Text = "1 місткий";
            this.cb1Bed.UseVisualStyleBackColor = true;
            // 
            // cb2Bed
            // 
            this.cb2Bed.AutoSize = true;
            this.cb2Bed.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cb2Bed.Location = new System.Drawing.Point(124, 122);
            this.cb2Bed.Name = "cb2Bed";
            this.cb2Bed.Size = new System.Drawing.Size(125, 29);
            this.cb2Bed.TabIndex = 10;
            this.cb2Bed.Text = "2 місткий";
            this.cb2Bed.UseVisualStyleBackColor = true;
            // 
            // cb3Bed
            // 
            this.cb3Bed.AutoSize = true;
            this.cb3Bed.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cb3Bed.Location = new System.Drawing.Point(124, 157);
            this.cb3Bed.Name = "cb3Bed";
            this.cb3Bed.Size = new System.Drawing.Size(125, 29);
            this.cb3Bed.TabIndex = 11;
            this.cb3Bed.Text = "3 місткий";
            this.cb3Bed.UseVisualStyleBackColor = true;
            // 
            // nudQty2
            // 
            this.nudQty2.Location = new System.Drawing.Point(318, 129);
            this.nudQty2.Name = "nudQty2";
            this.nudQty2.Size = new System.Drawing.Size(120, 22);
            this.nudQty2.TabIndex = 12;
            // 
            // nudQty3
            // 
            this.nudQty3.Location = new System.Drawing.Point(318, 164);
            this.nudQty3.Name = "nudQty3";
            this.nudQty3.Size = new System.Drawing.Size(120, 22);
            this.nudQty3.TabIndex = 13;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 365);
            this.Controls.Add(this.nudQty3);
            this.Controls.Add(this.nudQty2);
            this.Controls.Add(this.cb3Bed);
            this.Controls.Add(this.cb2Bed);
            this.Controls.Add(this.cb1Bed);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.nudQty1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.nudQty1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudQty1;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.CheckBox cb1Bed;
        private System.Windows.Forms.CheckBox cb2Bed;
        private System.Windows.Forms.CheckBox cb3Bed;
        private System.Windows.Forms.NumericUpDown nudQty2;
        private System.Windows.Forms.NumericUpDown nudQty3;
    }
}

