namespace LAB10
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.textBoxAge = new System.Windows.Forms.TextBox();
            this.comboBoxEvent = new System.Windows.Forms.ComboBox();
            this.radioButtonInPerson = new System.Windows.Forms.RadioButton();
            this.radioButtonOnline = new System.Windows.Forms.RadioButton();
            this.checkBoxNotifications = new System.Windows.Forms.CheckBox();
            this.buttonSubmit = new System.Windows.Forms.Button();
            this.buttonClear = new System.Windows.Forms.Button(); // Новая кнопка
            this.labelResult = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // textBoxName
            this.textBoxName.Location = new System.Drawing.Point(20, 20);
            this.textBoxName.Size = new System.Drawing.Size(200, 23);
            this.textBoxName.PlaceholderText = "Введите имя";

            // textBoxAge
            this.textBoxAge.Location = new System.Drawing.Point(20, 60);
            this.textBoxAge.Size = new System.Drawing.Size(200, 23);
            this.textBoxAge.PlaceholderText = "Введите возраст";

            // comboBoxEvent
            this.comboBoxEvent.Location = new System.Drawing.Point(20, 100);
            this.comboBoxEvent.Size = new System.Drawing.Size(200, 25);

            // radioButtonInPerson
            this.radioButtonInPerson.AutoSize = true;
            this.radioButtonInPerson.Location = new System.Drawing.Point(20, 140);
            this.radioButtonInPerson.Text = "Очно";

            // radioButtonOnline
            this.radioButtonOnline.AutoSize = true;
            this.radioButtonOnline.Location = new System.Drawing.Point(100, 140);
            this.radioButtonOnline.Text = "Онлайн";

            // checkBoxNotifications
            this.checkBoxNotifications.AutoSize = true;
            this.checkBoxNotifications.Location = new System.Drawing.Point(20, 180);
            this.checkBoxNotifications.Text = "Согласен получать уведомления";

            // buttonSubmit
            this.buttonSubmit.Location = new System.Drawing.Point(20, 220);
            this.buttonSubmit.Size = new System.Drawing.Size(95, 30);
            this.buttonSubmit.Text = "Отправить";
            this.buttonSubmit.Click += new System.EventHandler(this.buttonSubmit_Click);

            // buttonClear
            this.buttonClear.Location = new System.Drawing.Point(125, 220);
            this.buttonClear.Size = new System.Drawing.Size(95, 30);
            this.buttonClear.Text = "Очистить";
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click); // Привязка

            // labelResult
            this.labelResult.AutoSize = true;
            this.labelResult.Location = new System.Drawing.Point(20, 270);
            this.labelResult.Text = "";

            // MainForm
            this.ClientSize = new System.Drawing.Size(450, 400);
            this.Controls.Add(this.labelResult);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.buttonSubmit);
            this.Controls.Add(this.checkBoxNotifications);
            this.Controls.Add(this.radioButtonOnline);
            this.Controls.Add(this.radioButtonInPerson);
            this.Controls.Add(this.comboBoxEvent);
            this.Controls.Add(this.textBoxAge);
            this.Controls.Add(this.textBoxName);
            this.Name = "MainForm";
            this.Text = "Анкета участника";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.TextBox textBoxAge;
        private System.Windows.Forms.ComboBox comboBoxEvent;
        private System.Windows.Forms.RadioButton radioButtonInPerson;
        private System.Windows.Forms.
RadioButton radioButtonOnline;
        private System.Windows.Forms.CheckBox checkBoxNotifications;
        private System.Windows.Forms.Button buttonSubmit;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.Label labelResult;
    }
}