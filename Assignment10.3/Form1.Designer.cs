namespace Assignment10._3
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
            carListDataGridView = new DataGridView();
            vinTextBox = new TextBox();
            makeTextBox = new TextBox();
            modelTextBox = new TextBox();
            yearTextBox = new TextBox();
            priceTextBox = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            deleteCarButton = new Button();
            updateCarButton = new Button();
            editCarButton = new Button();
            createCarButton = new Button();
            ((System.ComponentModel.ISupportInitialize)carListDataGridView).BeginInit();
            SuspendLayout();
            // 
            // carListDataGridView
            // 
            carListDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            carListDataGridView.Location = new Point(53, 23);
            carListDataGridView.Name = "carListDataGridView";
            carListDataGridView.RowHeadersWidth = 82;
            carListDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            carListDataGridView.Size = new Size(709, 1010);
            carListDataGridView.TabIndex = 0;
            // 
            // vinTextBox
            // 
            vinTextBox.Location = new Point(806, 102);
            vinTextBox.Name = "vinTextBox";
            vinTextBox.Size = new Size(308, 39);
            vinTextBox.TabIndex = 1;
            // 
            // makeTextBox
            // 
            makeTextBox.Location = new Point(806, 241);
            makeTextBox.Name = "makeTextBox";
            makeTextBox.Size = new Size(308, 39);
            makeTextBox.TabIndex = 2;
            // 
            // modelTextBox
            // 
            modelTextBox.Location = new Point(806, 389);
            modelTextBox.Name = "modelTextBox";
            modelTextBox.Size = new Size(308, 39);
            modelTextBox.TabIndex = 3;
            // 
            // yearTextBox
            // 
            yearTextBox.Location = new Point(797, 557);
            yearTextBox.Name = "yearTextBox";
            yearTextBox.Size = new Size(308, 39);
            yearTextBox.TabIndex = 4;
            // 
            // priceTextBox
            // 
            priceTextBox.Location = new Point(797, 756);
            priceTextBox.Name = "priceTextBox";
            priceTextBox.Size = new Size(308, 39);
            priceTextBox.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(928, 56);
            label1.Name = "label1";
            label1.Size = new Size(53, 32);
            label1.TabIndex = 6;
            label1.Text = "VIN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(928, 206);
            label2.Name = "label2";
            label2.Size = new Size(73, 32);
            label2.TabIndex = 7;
            label2.Text = "Make";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(928, 354);
            label3.Name = "label3";
            label3.Size = new Size(83, 32);
            label3.TabIndex = 8;
            label3.Text = "Model";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(928, 522);
            label4.Name = "label4";
            label4.Size = new Size(58, 32);
            label4.TabIndex = 9;
            label4.Text = "Year";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(928, 721);
            label5.Name = "label5";
            label5.Size = new Size(65, 32);
            label5.TabIndex = 10;
            label5.Text = "Price";
            // 
            // deleteCarButton
            // 
            deleteCarButton.Location = new Point(1275, 749);
            deleteCarButton.Name = "deleteCarButton";
            deleteCarButton.Size = new Size(150, 46);
            deleteCarButton.TabIndex = 13;
            deleteCarButton.Text = "Delete Car";
            deleteCarButton.UseVisualStyleBackColor = true;
            deleteCarButton.Click += deleteCarButton_Click;
            // 
            // updateCarButton
            // 
            updateCarButton.Location = new Point(1275, 494);
            updateCarButton.Name = "updateCarButton";
            updateCarButton.Size = new Size(150, 46);
            updateCarButton.TabIndex = 14;
            updateCarButton.Text = "Update Car";
            updateCarButton.UseVisualStyleBackColor = true;
            updateCarButton.Click += updateCarButton_Click;
            // 
            // editCarButton
            // 
            editCarButton.Location = new Point(1275, 273);
            editCarButton.Name = "editCarButton";
            editCarButton.Size = new Size(150, 46);
            editCarButton.TabIndex = 15;
            editCarButton.Text = "Edit Car";
            editCarButton.UseVisualStyleBackColor = true;
            editCarButton.Click += editCarButton_Click;
            // 
            // createCarButton
            // 
            createCarButton.Location = new Point(1275, 95);
            createCarButton.Name = "createCarButton";
            createCarButton.Size = new Size(150, 46);
            createCarButton.TabIndex = 16;
            createCarButton.Text = "Create Car";
            createCarButton.UseVisualStyleBackColor = true;
            createCarButton.Click += createCarButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1614, 1100);
            Controls.Add(createCarButton);
            Controls.Add(editCarButton);
            Controls.Add(updateCarButton);
            Controls.Add(deleteCarButton);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(priceTextBox);
            Controls.Add(yearTextBox);
            Controls.Add(modelTextBox);
            Controls.Add(makeTextBox);
            Controls.Add(vinTextBox);
            Controls.Add(carListDataGridView);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)carListDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView carListDataGridView;
        private TextBox vinTextBox;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox priceTextBox;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button button1;
        private Button button2;
        private Button deleteCarButton;
        private Button updateCarButton;
        private Button editCarButton;
        private Button createCarButton;
        private TextBox makeTextBox;
        private TextBox modelTextBox;
        private TextBox yearTextBox;
    }
}
