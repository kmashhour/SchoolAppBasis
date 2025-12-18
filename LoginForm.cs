using System;
using System.Windows.Forms;
using SchoolAppBasis.Services;

namespace SchoolAppBasis
{
    public partial class LoginForm : Form
    {
        // AuthService bevat nu nog testgebruikers (later vervangen door LocalDB)
        private readonly AuthService _authService = new AuthService();

        public LoginForm()
        {
            InitializeComponent();

            // Handige standaardinstellingen
            this.AcceptButton = btnInloggen; // Enter = inloggen

            // Wachtwoord verbergen (als dit niet al in de designer staat)
            txtWachtwoord.UseSystemPasswordChar = true;

            // Eventueel melding leeg maken
            if (lblMelding != null)
                lblMelding.Text = string.Empty;
        }

        private void btnInloggen_Click(object sender, EventArgs e)
        {
            // 1) Invoer ophalen
            string gebruikersnaam = txtGebruikersnaam.Text.Trim();
            string wachtwoord = txtWachtwoord.Text;

            // 2) Basisvalidatie (leeg?)
            if (string.IsNullOrWhiteSpace(gebruikersnaam) || string.IsNullOrWhiteSpace(wachtwoord))
            {
                ToonMelding("Vul gebruikersnaam en wachtwoord in.");
                return;
            }

            // 3) Probeer in te loggen via de AuthService
            var ingelogdeUser = _authService.Login(gebruikersnaam, wachtwoord);

            if (ingelogdeUser == null)
            {
                ToonMelding("Onjuiste gebruikersnaam of wachtwoord.");
                return;
            }

            // 4) Login succesvol -> open het juiste scherm op basis van rol
            OpenSchermOpBasisVanRol(ingelogdeUser.Rol);
        }

        /// <summary>
        /// Toont een melding op het scherm (bijv. foutmelding bij login).
        /// </summary>
        private void ToonMelding(string tekst)
        {
            if (lblMelding != null)
                lblMelding.Text = tekst;
            else
                MessageBox.Show(tekst, "Melding", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Opent een nieuw scherm op basis van de rol en sluit de app als dat scherm sluit.
        /// </summary>
        private void OpenSchermOpBasisVanRol(string rol)
        {
            // Verberg het login scherm
            this.Hide();

            Form volgendeForm;

            // Rollen: leerling, docent, admin
            switch (rol?.ToLower())
            {
                case "leerling":
                    volgendeForm = new LeerlingForm();
                    break;

                case "docent":
                    volgendeForm = new DocentForm();
                    break;

                case "admin":
                    volgendeForm = new AdminForm();
                    break;

                default:
                    // Als rol onbekend is, stuur door naar een algemeen hoofdscherm
                    volgendeForm = new MainForm();
                    break;
            }

            // Als het volgende scherm sluit, sluiten we ook het login scherm (dus de hele app)
            volgendeForm.FormClosed += (s, args) => this.Close();

            // Toon het nieuwe scherm
            volgendeForm.Show();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }

}

