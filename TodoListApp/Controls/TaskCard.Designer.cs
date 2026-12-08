namespace TodoListApp.Controls
{
    partial class TaskCard
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            chkCompleted = new CheckBox();
            lblTitle = new Label();
            lblDescription = new Label();
            lblDueDate = new Label();
            btnEdit = new Button();
            btnDelete = new Button();
            SuspendLayout();
            // 
            // chkCompleted
            // 
            chkCompleted.AutoSize = true;
            chkCompleted.Location = new Point(24, 8);
            chkCompleted.Name = "chkCompleted";
            chkCompleted.Size = new Size(22, 21);
            chkCompleted.TabIndex = 0;
            chkCompleted.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 11F);
            lblTitle.Location = new Point(52, 1);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(71, 30);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "label1";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.BackColor = Color.White;
            lblDescription.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblDescription.ForeColor = SystemColors.GrayText;
            lblDescription.Location = new Point(79, 31);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(59, 25);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "label1";
            // 
            // lblDueDate
            // 
            lblDueDate.AutoSize = true;
            lblDueDate.BackColor = Color.White;
            lblDueDate.Font = new Font("Segoe UI", 8.5F);
            lblDueDate.ForeColor = Color.MidnightBlue;
            lblDueDate.Location = new Point(144, 57);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(55, 23);
            lblDueDate.TabIndex = 3;
            lblDueDate.Text = "label1";
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(419, 3);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(112, 34);
            btnEdit.TabIndex = 4;
            btnEdit.Text = "Изменить";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(571, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // TaskCard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(lblDueDate);
            Controls.Add(lblDescription);
            Controls.Add(lblTitle);
            Controls.Add(chkCompleted);
            Name = "TaskCard";
            Size = new Size(700, 83);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkCompleted;
        private Label lblTitle;
        private Label lblDescription;
        private Label lblDueDate;
        private Button btnEdit;
        private Button btnDelete;
    }
}
