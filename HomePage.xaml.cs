using System.Threading.Tasks;

namespace MiniLoginMaui;


[QueryProperty(nameof(Username), "username")]
[QueryProperty(nameof(Profile), "profile")]
public partial class HomePage : ContentPage
{
	public string Username { get; set; } = string.Empty;
    public string Profile { get; set; } = string.Empty;

	public HomePage()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
        WelcomeNeymar.Text = $"Ola, {Username}!";
        ProfileNeymar.Text = $"Perfil: {Profile}.";
    }

	private async void OnLogoutClicked(object sender, EventArgs e)
	{
		await  Shell.Current.GoToAsync("//MainPage");
    }

}