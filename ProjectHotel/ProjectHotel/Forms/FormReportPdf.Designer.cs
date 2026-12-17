namespace ProjectHotel.Forms;

partial class FormReportPdf
{
    private System.ComponentModel.IContainer components = null!;
    private Label labelDate = null!;
    private DateTimePicker dateTimePickerDate = null!;
    private Label labelMetric = null!;
    private ComboBox comboBoxMetric = null!;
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
        labelDate = new Label();
        dateTimePickerDate = new DateTimePicker();
        labelMetric = new Label();
        comboBoxMetric = new ComboBox();
        labelHint = new Label();
        buttonGenerate = new Button();
        buttonCancel = new Button();
        SuspendLayout();

        labelDate.Location = new Point(20, 28);
        labelDate.Size = new Size(125, 23);
        labelDate.Text = "Дата отчёта:";

        dateTimePickerDate.Format = DateTimePickerFormat.Short;
        dateTimePickerDate.Location = new Point(155, 24);
        dateTimePickerDate.Name = "dateTimePickerDate";
        dateTimePickerDate.Size = new Size(205, 27);

        labelMetric.Location = new Point(20, 68);
        labelMetric.Size = new Size(125, 23);
        labelMetric.Text = "Показатель:";

        comboBoxMetric.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxMetric.Location = new Point(155, 64);
        comboBoxMetric.Name = "comboBoxMetric";
        comboBoxMetric.Size = new Size(205, 28);

        labelHint.ForeColor = SystemColors.GrayText;
        labelHint.Location = new Point(20, 105);
        labelHint.Size = new Size(340, 36);
        labelHint.Text = "Строит круговую диаграмму по активным на выбранную дату бронированиям по категориям номеров.";

        buttonGenerate.Location = new Point(60, 160);
        buttonGenerate.Name = "buttonGenerate";
        buttonGenerate.Size = new Size(125, 35);
        buttonGenerate.Text = "Сформировать";
        buttonGenerate.Click += ButtonGenerate_Click;

        buttonCancel.Location = new Point(210, 160);
        buttonCancel.Name = "buttonCancel";
        buttonCancel.Size = new Size(115, 35);
        buttonCancel.Text = "Отмена";
        buttonCancel.Click += ButtonCancel_Click;

        ClientSize = new Size(385, 215);
        Controls.AddRange([labelDate, dateTimePickerDate, labelMetric, comboBoxMetric, labelHint, buttonGenerate, buttonCancel]);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormReportPdf";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Отчёт: Диаграмма в PDF (.pdf)";
        ResumeLayout(false);
    }
}
