namespace ProjectHotel.Forms;

partial class FormReportWord
{
    private System.ComponentModel.IContainer components = null!;
    private GroupBox groupBoxDirectories = null!;
    private CheckBox checkBoxRoomCategories = null!;
    private CheckBox checkBoxHotelRooms = null!;
    private CheckBox checkBoxGuests = null!;
    private CheckBox checkBoxExtraServices = null!;
    private Button buttonGenerate = null!;
    private Button buttonCancel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        groupBoxDirectories = new GroupBox();
        checkBoxRoomCategories = new CheckBox();
        checkBoxHotelRooms = new CheckBox();
        checkBoxGuests = new CheckBox();
        checkBoxExtraServices = new CheckBox();
        buttonGenerate = new Button();
        buttonCancel = new Button();
        groupBoxDirectories.SuspendLayout();
        SuspendLayout();

        groupBoxDirectories.Controls.AddRange([checkBoxRoomCategories, checkBoxHotelRooms, checkBoxGuests, checkBoxExtraServices]);
        groupBoxDirectories.Location = new Point(20, 20);
        groupBoxDirectories.Name = "groupBoxDirectories";
        groupBoxDirectories.Size = new Size(340, 165);
        groupBoxDirectories.Text = "Выберите справочники для выгрузки";

        checkBoxRoomCategories.Checked = true;
        checkBoxRoomCategories.CheckState = CheckState.Checked;
        checkBoxRoomCategories.Location = new Point(20, 32);
        checkBoxRoomCategories.Name = "checkBoxRoomCategories";
        checkBoxRoomCategories.Size = new Size(290, 24);
        checkBoxRoomCategories.Text = "Категории номеров";

        checkBoxHotelRooms.Checked = true;
        checkBoxHotelRooms.CheckState = CheckState.Checked;
        checkBoxHotelRooms.Location = new Point(20, 62);
        checkBoxHotelRooms.Name = "checkBoxHotelRooms";
        checkBoxHotelRooms.Size = new Size(290, 24);
        checkBoxHotelRooms.Text = "Номера гостиницы";

        checkBoxGuests.Checked = true;
        checkBoxGuests.CheckState = CheckState.Checked;
        checkBoxGuests.Location = new Point(20, 92);
        checkBoxGuests.Name = "checkBoxGuests";
        checkBoxGuests.Size = new Size(290, 24);
        checkBoxGuests.Text = "Гости";

        checkBoxExtraServices.Checked = true;
        checkBoxExtraServices.CheckState = CheckState.Checked;
        checkBoxExtraServices.Location = new Point(20, 122);
        checkBoxExtraServices.Name = "checkBoxExtraServices";
        checkBoxExtraServices.Size = new Size(290, 24);
        checkBoxExtraServices.Text = "Дополнительные услуги";

        buttonGenerate.Location = new Point(55, 205);
        buttonGenerate.Name = "buttonGenerate";
        buttonGenerate.Size = new Size(125, 35);
        buttonGenerate.Text = "Сформировать";
        buttonGenerate.Click += ButtonGenerate_Click;

        buttonCancel.Location = new Point(205, 205);
        buttonCancel.Name = "buttonCancel";
        buttonCancel.Size = new Size(115, 35);
        buttonCancel.Text = "Отмена";
        buttonCancel.Click += ButtonCancel_Click;

        ClientSize = new Size(380, 260);
        Controls.AddRange([groupBoxDirectories, buttonGenerate, buttonCancel]);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormReportWord";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Отчёт: Справочники в Word (.docx)";
        groupBoxDirectories.ResumeLayout(false);
        ResumeLayout(false);
    }
}
