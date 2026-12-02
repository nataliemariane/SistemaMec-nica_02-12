namespace MecanicaSistema_NMO
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnlogar_Click(object sender, EventArgs e)
        {
            //Verificacao para ver se os campos combinam para autenticacao
            if (txtlogin.Text == "jailson" && txtsenha.Text == "mendes")
            {
                Telainicial menu = new Telainicial();

                //Ocultar a tela login
                this.Hide();

                //Abrir a tela principal
                menu.ShowDialog();

            }
        }

        private void btnlogar_Click_1(object sender, EventArgs e)
        {

        }
    }
}
