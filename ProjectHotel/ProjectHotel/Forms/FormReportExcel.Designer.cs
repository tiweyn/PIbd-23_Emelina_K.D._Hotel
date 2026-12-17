namespace ProjectHotel.Forms;

partial class FormReportExcel
{
    private System.ComponentModel.IContainer components = null!;
    private Label labelCategory = null!;
    private ComboBox comboBoxCategory = null!;
    private Label labelFrom = null!;
    private DateTimePicker dateTimePickerFrom = null!;
    private Label labelTo = null!;
    private DateTimePicker dateTimePickerTo = null!;
    private Label labelHint = null!;
    private Button buttonGenerate = null!;
    private Button buttonCancel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        labelCategory = new Label();
        comboBoxCategory = new ComboBox();
        labelFrom = new Label();
        dateTimePickerFrom = new DateTimePicker();
        labelTo = new Label();
        dateTimePickerTo = new DateTimePicker();
        labelHint = new Label();
        buttonGenerate = new Button();
        buttonCancel = new Button();
        SuspendLayout();

        labelCategory.Location = new Point(20, 26);
        labelCategory.Size = new Size(125, 23);
        labelCategory.Text = "Категория номера:";

        comboBoxCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxCategory.Location = new Point(155, 22);
        comboBoxCategory.Name = "comboBoxCategory";
        comboBoxCategory.Size = new Size(205, 28);

        labelFrom.Location = new Point(20, 68);
        labelFrom.Size = new Size(125, 23);
        labelFrom.Text = "Дата начала:";

        dateTimePickerFrom.Format = DateTimePickerFormat.Short;
        dateTimePickerFrom.Location = new Point(155, 64);
        dateTimePickerFrom.Name = "dateTimePickerFrom";
        dateTimePickerFrom.Size = new Size(205, 27);

        labelTo.Location = new Point(20, 108);
        labelTo.Size = new Size(125, 23);
        labelTo.Text = "Дата окончания:";

        dateTimePickerTo.Format = DateTimePickerFormat.Short;
        dateTimePickerTo.Location = new Point(155, 104);
        dateTimePickerTo.Name = "dateTimePickerTo";
        dateTimePickerTo.Size = new Size(205, 27);

        labelHint.ForeColor = SystemColors.GrayText;
        labelHint.Location = new Point(20, 144);
        labelHint.Size = new Size(340, 38);
        labelHint.Text = "Выводит бронирования и заказы доп. услуг только по выбранной категории номеров за указанный период.";

        buttonGenerate.Location = new Point(60, 198);
        buttonGenerate.Name = "buttonGenerate";
        buttonGenerate.Size = new Size(125, 35);
        buttonGenerate.Text = "Сформировать";
        buttonGenerate.Click += ButtonGenerate_Click;

        buttonCancel.Location = new Point(210, 198);
        buttonCancel.Name = "buttonCancel";
        buttonCancel.Size = new Size(115, 35);
        buttonCancel.Text = "Отмена";
        buttonCancel.Click += ButtonCancel_Click;

        ClientSize = new Size(385, 255);
        Controls.AddRange([labelCategory, comboBoxCategory, labelFrom, dateTimePickerFrom, labelTo, dateTimePickerTo, labelHint, buttonGenerate, buttonCancel]);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormReportExcel";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Отчёт: Операции в Excel (.xlsx)";
        ResumeLayout(false);
    }
}
