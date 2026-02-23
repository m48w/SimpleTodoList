namespace SimpleTodoList
{
    public partial class TodoApplication : Form
    {
        public TodoApplication()
        {
            InitializeComponent();
        }

        private void AddTodoEvent(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(todoInputBox.Text))
            {
                todoListBox.Items.Add(todoInputBox.Text);
                todoInputBox.Clear();
                todoInputBox.Focus();
            }
            else
            {
                MessageBox.Show("Please Enter a Todo Item", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RemoveTodoEvent(object sender, EventArgs e)
        {
            while (todoListBox.SelectedItems.Count > 0)
            {
                todoListBox.Items.Remove(todoListBox.SelectedItems[0]);
            }
        }

        private void CompletedTodoEvent(object sender, EventArgs e)
        {
            //for(int i = 0; i < todoListBox.Items.Count; i++)
            //{
            //    int index = todoListBox.Items.IndexOf(todoListBox.SelectedItems[i]);
            //    todoListBox.Items[index] = $"✓ {todoListBox.Items[index]} [completed]";
            //}

            //foreach(var item in todoListBox.SelectedItems)
            //{
            //    int index = todoListBox.Items.IndexOf(item);
            //    todoListBox.Items[index] = $"✓ {item} [completed]";
            //}
            for (int i = todoListBox.SelectedItems.Count - 1; i >= 0; i--)
            {
                int index = todoListBox.Items.IndexOf(todoListBox.SelectedItems[i]);
                //todoListBox.Items[index] = $"✓ {todoListBox.Items[index]} [completed]";
                string text = todoListBox.Items[index].ToString();
                if (text != null && !text.StartsWith("✓"))
                {
                    todoListBox.Items[index] = $"✓ {text} [completed]";
                }
            }
        }
    }
}
