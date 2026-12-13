using System;
using System.Windows.Forms;

namespace LAB10
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            comboBoxEvent.Items.Add("Конференция по IT");
            comboBoxEvent.Items.Add("Хакатон");
            comboBoxEvent.Items.Add("Лекция по дизайну");
        }

        private void buttonSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Пожалуйста, введите имя!");
                return;
            }

            if (!int.TryParse(textBoxAge.Text, out int age) || age < 0 || age > 120)
            {
                MessageBox.Show("Введите корректный возраст (от 0 до 120)!");
                return;
            }

            if (comboBoxEvent.SelectedItem == null)
            {
                MessageBox.Show("Выберите мероприятие из списка!");
                return;
            }

            string format = "";
            if (radioButtonInPerson.Checked) format = "Очно";
            else if (radioButtonOnline.Checked) format = "Онлайн";
            else
            {
                MessageBox.Show("Выберите формат участия!");
                return;
            }

            string notifications = checkBoxNotifications.Checked ? "Да" : "Нет";

            labelResult.Text = $"Имя: {textBoxName.Text}\n" +
                               $"Возраст: {age}\n" +
                               $"Мероприятие: {comboBoxEvent.SelectedItem}\n" +
                               $"Формат: {format}\n" +
                               $"Уведомления: {notifications}";
        }

        
        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxName.Clear(); 
            textBoxAge.Clear();  
            comboBoxEvent.SelectedIndex = -1; 
            radioButtonInPerson.Checked = false; 
            radioButtonOnline.Checked = false;
            checkBoxNotifications.Checked = false; 
            labelResult.Text = ""; 
            labelResult.Text = ""; 
        }
    }
}