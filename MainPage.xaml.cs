using System.Threading.Tasks;
using System.Xml.Serialization;

namespace MiniLoginMaui
{
    public partial class MainPage : ContentPage
    {
        private string _currentProfile = "Adminstrador"; 

        public MainPage()
        {
            InitializeComponent();

            Feedback.Text = $"Preencha seus dados para entra:";
        }

        private void OnUsernameTextChanged(object sender, TextChangedEventArgs e) //É chamado quando o texto do campo de nome de usuário é alterado
        {


            if (string.IsNullOrWhiteSpace(e.NewTextValue))
            {   
                Feedback.Text = "O nome de usuário não pode estar vazio.";
                Feedback.TextColor = Colors.Red;
            }
            else
            {
                Feedback.Text = $"Olá, {e.NewTextValue}! Escolha seu perfil e clique em Entrar.";
                Feedback.TextColor = Colors.Black;
            }
        }
        
        private void OnProfileChanged(object sender, EventArgs e) //É chamado quando o perfil selecionado no Picker é alterado
        {
            if (PerfilPicker.SelectedIndex == -1)
            {
                _currentProfile = "Adminstrador";
                return;
            }
            _currentProfile = PerfilPicker.Items[PerfilPicker.SelectedIndex]; // Atualiza o perfil atual com a seleção do usuário

            Feedback.Text = $"Perfil selecionado: {_currentProfile}. Clique em Entrar para continuar.";
            Feedback.TextColor = Colors.Black;
        }

        private async void OnLoginClicked(object sender, EventArgs e) //É chamado quando o botão de login é clicado
        {
            var username = UserNameEntry.Text;
            var password = SenhaEntry.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                Feedback.Text = "Usuario e Senha sao obrigatorios.";
                Feedback.TextColor = Colors.Red;
                return;
            }

            Feedback.Text = $"Bem-vindo, {username}! Você entrou como {_currentProfile}.";
            Feedback.TextColor = Colors.Green;

            var route = $"{nameof(HomePage)}?username = {Uri.EscapeDataString(username)}&profile = {Uri.EscapeDataString(_currentProfile)}";

            await Shell.Current.GoToAsync(route);
        }
    }
 }

