namespace SimpleTodoList
{
    partial class TodoApplication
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
            todoInputBox = new TextBox();
            addBtn = new Button();
            removeBtn = new Button();
            completeBtn = new Button();
            todoListBox = new ListBox();
            SuspendLayout();
            // 
            // todoInputBox
            // 
            todoInputBox.Location = new Point(12, 12);
            todoInputBox.Name = "todoInputBox";
            todoInputBox.Size = new Size(398, 23);
            todoInputBox.TabIndex = 0;
            // 
            // addBtn
            // 
            addBtn.Location = new Point(12, 41);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(123, 23);
            addBtn.TabIndex = 1;
            addBtn.Text = "Add";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += AddTodoEvent;
            // 
            // removeBtn
            // 
            removeBtn.Location = new Point(141, 41);
            removeBtn.Name = "removeBtn";
            removeBtn.Size = new Size(129, 23);
            removeBtn.TabIndex = 2;
            removeBtn.Text = "Remove";
            removeBtn.UseVisualStyleBackColor = true;
            removeBtn.Click += RemoveTodoEvent;
            // 
            // completeBtn
            // 
            completeBtn.Location = new Point(276, 41);
            completeBtn.Name = "completeBtn";
            completeBtn.Size = new Size(134, 23);
            completeBtn.TabIndex = 3;
            completeBtn.Text = "Completed";
            completeBtn.UseVisualStyleBackColor = true;
            completeBtn.Click += CompletedTodoEvent;
            // 
            // todoListBox
            // 
            todoListBox.FormattingEnabled = true;
            todoListBox.ItemHeight = 15;
            todoListBox.Location = new Point(12, 74);
            todoListBox.Name = "todoListBox";
            todoListBox.Size = new Size(398, 364);
            todoListBox.TabIndex = 4;
            // 
            // TodoApplication
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(423, 450);
            Controls.Add(todoListBox);
            Controls.Add(completeBtn);
            Controls.Add(removeBtn);
            Controls.Add(addBtn);
            Controls.Add(todoInputBox);
            Name = "TodoApplication";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Simple Todo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox todoInputBox;
        private Button addBtn;
        private Button removeBtn;
        private Button completeBtn;
        private ListBox todoListBox;
    }
}
