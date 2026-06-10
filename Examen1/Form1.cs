namespace Examen1;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        bool carExist = false;

        Label lblTitulo = new Label();
        lblTitulo.Text = "AutoRent HN";
        lblTitulo.Font = new Font(lblTitulo.Font.FontFamily, 24,FontStyle.Bold);
        lblTitulo.AutoSize = true;
        lblTitulo.Location = new Point((ClientSize.Width/2)-(lblTitulo.PreferredWidth/2),50);
        Controls.Add(lblTitulo);


        Label lblNombre = new Label();
        lblNombre.Text = "Nombre";
        lblNombre.AutoSize = true;
        lblNombre.Location = new Point(ClientSize.Width/6,230);
        Controls.Add(lblNombre);
        TextBox txtNombre = new TextBox();
        txtNombre.PlaceholderText = "Ej. Juan Ramirez";
        txtNombre.Location = new Point(ClientSize.Width/6,250);
        txtNombre.Width = ClientSize.Width-(txtNombre.Location.X*2);
        Controls.Add(txtNombre);

        Label lblDni = new Label();
        lblDni.Text = "DNI";
        lblDni.AutoSize = true;
        lblDni.Location = new Point(ClientSize.Width/6,280);
        Controls.Add(lblDni);
        TextBox txtDni = new TextBox();
        txtDni.PlaceholderText = "0101200512345";
        txtDni.Location = new Point(ClientSize.Width/6,300);
        txtDni.Width = ClientSize.Width-(txtDni.Location.X*2);
        Controls.Add(txtDni);

        Label lblTelefono = new Label();
        lblTelefono.Text = "Telefono";
        lblTelefono.AutoSize = true;
        lblTelefono.Location = new Point(ClientSize.Width/6,330);
        Controls.Add(lblTelefono);
        TextBox txtTelefono = new TextBox();
        txtTelefono.PlaceholderText = "+504 3344-5586";
        txtTelefono.Location = new Point(ClientSize.Width/6,350);
        txtTelefono.Width = ClientSize.Width-(txtTelefono.Location.X*2);
        Controls.Add(txtTelefono);
        
        Label lblVehiculo = new Label();
        lblVehiculo.Text = "Vehiculo";
        lblVehiculo.AutoSize = true;
        lblVehiculo.Location = new Point(ClientSize.Width/6,380);
        Controls.Add(lblVehiculo);
        ComboBox cmbVehiculo = new ComboBox();
        cmbVehiculo.Location = new Point(ClientSize.Width/6,400);
        cmbVehiculo.Width = ClientSize.Width-(cmbVehiculo.Location.X*2);
        cmbVehiculo.Items.AddRange(new string[]
		{
		"Turismo",
		"SUV",
		"Pickup",
		});
        Controls.Add(cmbVehiculo);

        PictureBox picVehiculo = new PictureBox();
        picVehiculo.Size = new Size(150,150);
        picVehiculo.Location = new Point((ClientSize.Width/2)-(picVehiculo.Size.Width/2),90);
        picVehiculo.SizeMode = PictureBoxSizeMode.Zoom;
        Controls.Add(picVehiculo);

        Label lblOutput = new Label();
        lblOutput.Location = new Point(ClientSize.Width/6,430);
        lblOutput.AutoSize = true;
        lblOutput.ForeColor = Color.Red;
        Controls.Add(lblOutput);

        Button btnVerResumen = new Button();
        btnVerResumen.Location = new Point(ClientSize.Width/6,450);
        btnVerResumen.Size = new Size(100,50);
        btnVerResumen.Text = "Ver resumen";
        btnVerResumen.Click += (s,e) =>
        {
            if (cmbVehiculo.Text == string.Empty)
            {
                lblOutput.Text = "Seleccione un vehiculo";
                return;
            }
            if (!carExist)
            {
                lblOutput.Text = "El vehiculo no se encuentra disponible";
                return;
            }
            if (txtNombre.Text == string.Empty)
            {
                lblOutput.Text = "El nombre no puede estar vacio";
                return;
            }
            if (txtNombre.Text.Count() < 3)
            {
                lblOutput.Text = "El nombre debe contener 3 caracteres o mas";
                return;
            }
            if (txtDni.Text == string.Empty)
            {
                lblOutput.Text = "El DNI no puede estar vacio";
                return;
            }
            if (txtDni.Text.Count() != 13)
            {
                lblOutput.Text = "Formato de DNI incorrecto, debe contener 13 caracteres";
                return;
            }
            if (txtTelefono.Text == string.Empty)
            {
                lblOutput.Text = "Ingrese un numero de telefono";
                return;
            }
            lblOutput.Text = string.Empty;
            MessageBox.Show($"Cliente: {txtNombre.Text}\n"+
                            $"DNI: {txtDni.Text}\n"+
                            $"Contacto: {txtTelefono.Text}\n"+
                            $"Vehiculo seleccionado: {cmbVehiculo.Text}",
            "Revision de vehiculo"
            );
        };
        Controls.Add(btnVerResumen);

        Button btnLimpiar = new Button();
        btnLimpiar.Size = new Size(100,50);
        btnLimpiar.Location = new Point(ClientSize.Width-(ClientSize.Width/6)-btnLimpiar.Width,450);
        btnLimpiar.Text = "Limpiar";
        btnLimpiar.Click += (s,e) =>
        {
            txtNombre.Text = string.Empty;
            txtDni.Text = string.Empty;
            txtTelefono.Text = string.Empty;
            cmbVehiculo.Text = string.Empty;
            lblOutput.Text = string.Empty;
        };
        Controls.Add(btnLimpiar);
        
        cmbVehiculo.TextChanged += (s,e) =>
        {
            try
            {
                Controls.Add(picVehiculo);
                picVehiculo.Image = Image.FromFile($"{cmbVehiculo.Text}.jpg");
                carExist = true;
            }
            catch
            {
                Controls.Remove(picVehiculo);
                carExist = false;
            }
        };
    }
}
